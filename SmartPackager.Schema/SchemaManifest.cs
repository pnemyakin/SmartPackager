using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using static System.Globalization.CultureInfo;

namespace SmartPackager.Schema;

// A generated comment-only file is both human-readable and a valid AdditionalFile.
// It adds no field, static initializer or literal to the application's IL.
internal sealed class SchemaManifest
{
    private static readonly DiagnosticDescriptor Change = new("SP4002", "Wire contract differs from baseline",
        "{0}", "SmartPackager", DiagnosticSeverity.Error, true);
    private readonly SortedDictionary<string, SortedSet<string>> records = new(StringComparer.Ordinal);

    internal static IncrementalValueProvider<ImmutableArray<AdditionalText>> Baselines(
        IncrementalGeneratorInitializationContext context, string suffix) =>
        context.AdditionalTextsProvider.Where(file => file.Path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)).Collect();

    private static string Escape(string value) => value.Replace("\\", "\\\\").Replace("\r", "\\r")
        .Replace("\n", "\\n").Replace("\t", "\\t").Replace("\u0085", "\\u0085")
        .Replace("\u2028", "\\u2028").Replace("\u2029", "\\u2029");

    internal void Add(string path, string value)
    {
        path = Escape(path);
        if (!records.TryGetValue(path, out var values))
            records.Add(path, values = new SortedSet<string>(StringComparer.Ordinal));
        values.Add(Escape(value));
    }

    internal void Root(string path, Node n)
    {
        string[] lines = SchemaModel.Describe(n).Split('\n');
        Add(path, lines[0]);
        for (int i = 1; i < lines.Length; ++i)
        {
            int split = lines[i].IndexOf('=');
            if (split < 0) Add(path + "/opaque", lines[i]);
            else Add(path + "/" + lines[i].Substring(0, split), lines[i].Substring(split + 1));
        }
    }

    internal void Emit(SourceProductionContext output, string name, ImmutableArray<AdditionalText> files)
    {
        string header = "// " + name + " contract baseline v1";
        var text = new StringBuilder(header).Append('\n');
        var actual = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var record in records)
        {
            string value = string.Join(" || ", record.Value);
            actual.Add(record.Key, value);
            text.Append("// ").Append(record.Key).Append('\t').Append(value).Append('\n');
        }
        output.AddSource(name + ".schema.g.cs", text.ToString());
        if (files.Length == 0) return;
        void Error(string message) => output.ReportDiagnostic(Diagnostic.Create(Change, Location.None, message));
        if (files.Length != 1)
        {
            Error($"Expected one {name} baseline for this compilation.");
            return;
        }
        string[]? lines = files[0].GetText(output.CancellationToken)?.ToString().Replace("\r\n", "\n").Split('\n');
        if (lines == null || lines.Length == 0 || lines[0] != header)
        {
            Error("Invalid " + name + " baseline: " + files[0].Path);
            return;
        }
        var previous = new SortedDictionary<string, string>(StringComparer.Ordinal);
        for (int i = 1; i < lines.Length; ++i)
        {
            string line = lines[i];
            if (line.Length == 0) continue;
            int tab = line.IndexOf('\t');
            if (tab < 4 || !line.StartsWith("// ", StringComparison.Ordinal) ||
                previous.ContainsKey(line.Substring(3, tab - 3)))
            {
                Error("Malformed baseline " + files[0].Path + " line " + (i + 1).ToString(InvariantCulture));
                return;
            }
            previous.Add(line.Substring(3, tab - 3), line.Substring(tab + 1));
        }
        int count = 0;
        foreach (string key in previous.Keys.Union(actual.Keys, StringComparer.Ordinal))
        {
            bool before = previous.TryGetValue(key, out string? old);
            bool after = actual.TryGetValue(key, out string? current);
            if (before && after && old == current) continue;
            if (++count > 32) continue;
            if (!before) Error($"Added {key}: {Excerpt(current!, 0)}");
            else if (!after) Error($"Removed {key}: {Excerpt(old!, 0)}");
            else
            {
                int index = 0;
                while (index < old!.Length && index < current!.Length && old[index] == current[index]) ++index;
                Error($"Changed {key}: {Excerpt(old!, index)} -> {Excerpt(current!, index)}");
            }
        }
        if (count > 32) Error($"Another {count - 32} differences. Compare the full {name}.schema.g.cs files.");
    }

    private static string Excerpt(string value, int index)
    {
        int start = Math.Max(0, index - 48);
        int length = Math.Min(160, value.Length - start);
        return (start > 0 ? "…" : "") + value.Substring(start, length) + (start + length < value.Length ? "…" : "");
    }
}
