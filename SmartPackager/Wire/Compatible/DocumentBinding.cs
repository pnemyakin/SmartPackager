using System.ComponentModel;

namespace SmartPackager.Compatible;

[EditorBrowsable(EditorBrowsableState.Never)]
public readonly record struct FieldRoute(int Target, int SourceType, int Converter);

internal sealed class DocumentBinding(DocType[] source, DocType[] target)
{
    internal readonly FieldRoute[][] Routes = new FieldRoute[source.Length][];
    private readonly Dictionary<int, int> identities = [];
    private readonly HashSet<(int, int)> visited = [];
    private readonly Dictionary<int, Lookup> lookups = [];
    private readonly CompatibilityReport report = new(source.Select(t => new SavedType(t.Name, t.Version,
        t.Kind.ToString(), t.Fields.Select(f => new SavedField(f.Id, f.Name, f.Type, f.Critical)).ToArray(), t.Critical)).ToArray());

    internal CompatibilityReport Bind()
    {
        Visit(0, 0, "$", 0);
        return report;
    }

    private void Issue(bool error, WarningReason reason, string path, string message)
    {
        var list = error ? report.Problems : report.Notices;
        if (list.Count < 512) list.Add(new(reason, path, message));
    }

    private static string Path(string path, string member) =>
        path.Length > 512 ? path : path + "." + (member.Length > 128 ? member[..128] + "…" : member);

    private sealed class Lookup
    {
        internal readonly Dictionary<string, int> Names = new(StringComparer.Ordinal);
        internal readonly Dictionary<int, int> Ids = [];
        internal Lookup(DocType t)
        {
            for (int i = 0; i < t.Fields.Length; ++i)
            {
                var f = t.Fields[i];
                if (f.Id != 0) Ids.Add(f.Id, i);
                Names.Add(f.Name, i);
                foreach (string alias in f.Aliases ?? []) Names.Add(alias, i);
            }
        }
    }

    private static bool AcceptsAlias(DocType target, string source)
    {
        if (target.Aliases == null) return false;
        if (target.Aliases.Contains(source)) return true;
        // A 3.1 TypeAlias often spells a CLR type as Namespace:Name.
        int dot = source.LastIndexOf('.');
        return dot > 0 && target.Aliases.Contains(source[..dot] + ":" + source[(dot + 1)..]);
    }

    private void Visit(int oldIndex, int newIndex, string path, int depth)
    {
        if (!visited.Add((oldIndex, newIndex))) return;
        if (depth > MeasureContext.MaxDepth || visited.Count > 65536)
            throw new InvalidDataException("Excessive schema nesting or binding count.");
        DocType old = source[oldIndex], current = target[newIndex];
        if (old.Kind is DocKind.Atom && current.Kind == DocKind.Atom &&
            ScalarMigration.Widens(old, current))
        {
            Issue(false, WarningReason.TypeConverted, path, $"Widened {old.Name} to {current.Name}.");
            return;
        }
        if (old.Kind != current.Kind || old.Width != current.Width ||
            old.Name != current.Name && !AcceptsAlias(current, old.Name))
        {
            Issue(true, WarningReason.TypeMismatch, path, $"Expected {current.Name} ({current.Kind}), found {Short(old.Name)} ({old.Kind}).");
            return;
        }
        if (old.Name != current.Name)
            Issue(false, WarningReason.TypeRenamed, path, $"Type renamed from {Short(old.Name)} to {current.Name}.");
        if (old.Version != current.Version)
            Issue(false, WarningReason.VersionChanged, path, $"Revision {old.Version} to {current.Version}.");
        if (old.Kind is DocKind.Atom or DocKind.ReferenceAtom) return;

        if (identities.TryGetValue(oldIndex, out int other) && other != newIndex)
        {
            Issue(true, WarningReason.ConflictingReference, path, "One source type maps to distinct target shapes.");
            return;
        }
        identities[oldIndex] = newIndex;
        if (old.Kind is DocKind.Class or DocKind.Struct)
        {
            BindFields(oldIndex, newIndex, path, depth);
            return;
        }
        if (old.Kind == DocKind.Union)
        {
            var cases = current.Fields.ToDictionary(f => f.Id);
            foreach (var arm in old.Fields)
            {
                if (!cases.TryGetValue(arm.Id, out var item))
                    Issue(true, WarningReason.UnknownUnionCase, path, $"Unknown case {arm.Id}.");
                else Visit(arm.Type, item.Type, Path(path, item.Name), depth + 1);
            }
            return;
        }
        for (int i = 0; i < old.Fields.Length; ++i)
            Visit(old.Fields[i].Type, current.Fields[i].Type, Path(path, current.Fields[i].Name), depth + 1);
    }

    private static string Short(string text) => text.Length > 256 ? text[..256] + "…" : text;

    private void BindFields(int oldIndex, int newIndex, string path, int depth)
    {
        var prior = source[oldIndex].Fields;
        var current = target[newIndex];
        if (!lookups.TryGetValue(newIndex, out var lookup)) lookups.Add(newIndex, lookup = new Lookup(current));
        var used = new HashSet<int>();
        var routes = Routes[oldIndex] = new FieldRoute[prior.Length];
        for (int i = 0; i < prior.Length; i++)
        {
            var field = prior[i];
            routes[i] = new(-1, field.Type, 0);
            int index = -1;
            bool byId = field.Id != 0 && lookup.Ids.TryGetValue(field.Id, out index);
            bool byName = lookup.Names.TryGetValue(field.Name, out int named);
            if (!byId && !byName)
            {
                bool critical = field.Critical || source[field.Type].Critical;
                Issue(critical, critical ? WarningReason.CriticalFieldUnavailable : WarningReason.FieldRemoved,
                    Path(path, field.Name), critical ? "Cannot discard a required saved field." : "Field no longer present.");
                continue;
            }
            if (!byId) index = named;
            var member = current.Fields[index];
            string child = Path(path, member.Name);
            if (byId && byName && index != named || !used.Add(index) ||
                !byId && member.Id != 0 && field.Id != 0)
            {
                Issue(true, WarningReason.AmbiguousField, child, "Conflicting field identifiers or aliases.");
                continue;
            }
            if (field.Name != member.Name)
                Issue(false, WarningReason.FieldRenamed, child, $"Former name {Short(field.Name)}.");
            var from = source[field.Type];
            int converter = from.Kind == DocKind.Atom && member.Conversions != null
                ? Array.IndexOf(member.Conversions, from.Name) + 1 : 0;
            routes[i] = new(index, field.Type, converter);
            if (converter != 0)
                Issue(false, WarningReason.TypeConverted, child, $"Using declared converter for {Short(from.Name)}.");
            else Visit(field.Type, member.Type, child, depth + 1);
        }
        for (int i = 0; i < current.Fields.Length; ++i)
        {
            if (used.Contains(i)) continue;
            var member = current.Fields[i];
            var fieldType = target[member.Type];
            bool required = member.Critical || fieldType.Critical;
            string message = required
                ? member.CriticalMessage ?? fieldType.CriticalMessage ?? "Required field missing."
                : "Using default value.";
            Issue(required, required ? WarningReason.CriticalFieldUnavailable : WarningReason.FieldAdded,
                Path(path, member.Name), message);
        }
    }
}
