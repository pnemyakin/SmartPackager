using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SmartPackager.Schema;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

public sealed partial class PackGenerator
{
    // One request represents the type expression at a particular generic
    // declaration. Keep the whole expression together: the two calls Pair<int,
    // byte> and Pair<long, bool> do not request Pair<int, bool>.
    private sealed class Request(ISymbol owner, Call call, int depth)
    {
        internal readonly ISymbol Owner = owner;
        internal readonly Call Call = call;
        internal readonly int Depth = depth;
        internal readonly List<Request> Consumers = new();
        internal bool Resolved;
    }

    private sealed class CallGraph(Compilation compilation, SchemaModel model, CancellationToken ct)
    {
        private readonly Dictionary<ITypeSymbol, Call> closed = new(SymbolEqualityComparer.Default);
        private readonly List<Request> requests = new();
        private readonly Queue<Request> resolved = new();
        private readonly Dictionary<ISymbol, Dictionary<ITypeSymbol, Request>> known = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, List<(ISymbol Target, Location Site)>> edges = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<SyntaxTree, SemanticModel> semantics = new();
        private ILookup<string, SyntaxNode>? names;
        private List<(Location, SymbolInfo)>? constructors;

        internal Location? Deferred;

        internal ICollection<Call> Resolve(ImmutableArray<SimpleNameSyntax> calls, IEnumerable<ITypeSymbol>? declared = null)
        {
            // Local function type parameters belong to the semantic model
            // that bound the body. Bind the request and its callers together.
            foreach (var syntax in calls)
                if (ResolveCall(syntax, Semantic(syntax.SyntaxTree), ct, ref Deferred) is { } call) Add(call, null);
            // Follow only helpers that actually feed a Packager operation.
            // New open requests are appended to the work list by Add.
            for (int i = 0; i < requests.Count && !model.Failed; ++i)
            {
                ct.ThrowIfCancellationRequested();
                var request = requests[i];
                foreach (var (target, site) in References(request.Owner))
                {
                    var type = Substitute(request.Call.Type, request.Owner, target);
                    Add(new Call(type, site), request);
                    if (model.Failed) break;
                }
            }

            // If another generator supplies the expression type, its result
            // can still target an explicitly declared local root or adapter.
            // The final compilation checks that the actual type is covered.
            if (Deferred != null && declared != null && !model.Failed)
            {
                foreach (var type in declared) Add(new Call(type, Deferred), null);
                return closed.Values;
            }

            // Work back from concrete call sites. Recursion is valid when the
            // cycle has a concrete entry. Every branch needs such an entry,
            // even if another branch already supplied a codec for this helper.
            while (resolved.Count != 0)
                foreach (var consumer in resolved.Dequeue().Consumers) MarkResolved(consumer);
            if (!model.Failed)
                foreach (var request in requests.Where(r => !r.Resolved))
                    model.Error(request.Call.Location, "Packager", $"No closed call to {((request.Owner as IFieldSymbol)?.AssociatedSymbol ?? request.Owner).Name} in this assembly for {Cs(request.Call.Type)}. Pass WireCodec<T> from a concrete caller");
            return closed.Values;
        }

        private void MarkResolved(Request request)
        {
            if (request.Resolved) return;
            request.Resolved = true;
            resolved.Enqueue(request);
        }

        private void Add(Call call, Request? consumer)
        {
            ct.ThrowIfCancellationRequested();
            int budget = 512;
            if (!Bounded(call.Type, ref budget) || consumer?.Depth >= 96 || requests.Count >= 8192)
            {
                model.Error(call.Location, "Packager", "Expanding generic call chain or too many specializations. Pass WireCodec<T> explicitly");
                return;
            }
            if (call.Type.TypeKind == TypeKind.Dynamic)
            {
                model.Error(call.Location, "Packager", "Use a concrete static type or an explicit codec before dynamic dispatch");
                return;
            }
            if (!Open(call.Type))
            {
                // Tuple element labels are local source names. Cache<T> cannot
                // distinguish (int X, int Y) from (int Left, int Right).
                var type = Rewrite(call.Type, null);
                if (!closed.ContainsKey(type)) closed.Add(type, new Call(type, call.Location));
                if (consumer != null) MarkResolved(consumer);
                return;
            }

            var symbol = Semantic(call.Location.SourceTree!).GetEnclosingSymbol(call.Location.SourceSpan.Start, ct);
            while (symbol is IMethodSymbol { MethodKind: MethodKind.AnonymousFunction } lambda)
                symbol = lambda.ContainingSymbol;
            if (symbol is IMethodSymbol { AssociatedSymbol: IPropertySymbol property }) symbol = property;
            if (symbol is not (IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.LocalFunction or MethodKind.Constructor or MethodKind.StaticConstructor } or
                IFieldSymbol or IPropertySymbol { IsIndexer: false }) || symbol.IsVirtual || symbol.IsOverride ||
                symbol.ContainingType?.TypeKind == TypeKind.Interface || ImplementsInterface(symbol))
            {
                model.Error(call.Location, "Packager", "Cannot statically resolve this generic caller. Pass WireCodec<T> explicitly");
                return;
            }
            var owner = symbol.OriginalDefinition;
            if (!known.TryGetValue(owner, out var types))
                known.Add(owner, types = new Dictionary<ITypeSymbol, Request>(SymbolEqualityComparer.Default));
            if (!types.TryGetValue(call.Type, out var request))
            {
                types.Add(call.Type, request = new Request(owner, call, (consumer?.Depth ?? 0) + 1));
                requests.Add(request);
            }
            if (consumer != null) request.Consumers.Add(consumer);
        }

        private static bool ImplementsInterface(ISymbol symbol) =>
            symbol is IMethodSymbol { MethodKind: MethodKind.Ordinary } or IPropertySymbol &&
            symbol.ContainingType.AllInterfaces.Any(i => i.GetMembers(symbol.Name).Any(member =>
                SymbolEqualityComparer.Default.Equals(symbol.ContainingType.FindImplementationForInterfaceMember(member), symbol)));

        private SemanticModel Semantic(SyntaxTree tree)
        {
            if (!semantics.TryGetValue(tree, out var semantic))
                semantics.Add(tree, semantic = compilation.GetSemanticModel(tree));
            return semantic;
        }

        // Build the syntax index only when an open type was actually requested.
        // Names are a filter. Only the exact bound symbol adds an edge.
        private List<(ISymbol Target, Location Site)> References(ISymbol owner)
        {
            if (edges.TryGetValue(owner, out var cached)) return cached;
            names ??= compilation.SyntaxTrees.SelectMany(t => t.GetRoot(ct).DescendantNodes())
                .Where(n => n is SimpleNameSyntax or BaseObjectCreationExpressionSyntax or ConstructorInitializerSyntax or PrimaryConstructorBaseTypeSyntax)
                .ToLookup(n => n is SimpleNameSyntax name ? name.Identifier.ValueText : WellKnownMemberNames.InstanceConstructorName);
            // Calls bind to the declaration of a partial method. Type parameters
            // in the body belong to its implementation, which supplies the map.
            var declaration = (owner as IMethodSymbol)?.PartialDefinitionPart ?? owner;
            var result = new List<(ISymbol, Location)>();
            bool initializer = owner is IFieldSymbol or IMethodSymbol { MethodKind: MethodKind.StaticConstructor };
            if (initializer && !owner.ContainingType.IsStatic || owner is IMethodSymbol { MethodKind: MethodKind.Constructor })
            {
                // Initializers run even when the field is never read. Roslyn also
                // associates auto-property initializers with the backing field.
                // The enclosing symbol at the base type name is the namespace.
                // Its argument list belongs to the primary constructor body.
                constructors ??= names[WellKnownMemberNames.InstanceConstructorName]
                    .Select(n => (n is PrimaryConstructorBaseTypeSyntax b ? b.ArgumentList.GetLocation() : n.GetLocation(),
                        Semantic(n.SyntaxTree).GetSymbolInfo(n, ct))).ToList();
                foreach (var (site, info) in constructors)
                {
                    if (info.CandidateReason == CandidateReason.LateBound &&
                        info.CandidateSymbols.Any(c => MatchesConstruction(c, owner, initializer) != null))
                        model.Error(site, "Packager", "Cannot infer a codec through dynamic construction");
                    else if (MatchesConstruction(info.Symbol, owner, initializer) is { } target) result.Add((target, site));
                    else if (info.CandidateReason == CandidateReason.OverloadResolutionFailure &&
                        info.CandidateSymbols.Any(c => MatchesConstruction(c, owner, initializer) != null))
                        Deferred ??= site;
                }
                if (!owner.IsStatic) return edges[owner] = result;
            }

            // A static initializer may also run on access to another static
            // field, property or method of the same closed type.
            bool Matches(ISymbol symbol) => initializer
                ? symbol.IsStatic && symbol is IMethodSymbol or IPropertySymbol or IFieldSymbol { IsConst: false } &&
                  SymbolEqualityComparer.Default.Equals(symbol.ContainingType?.OriginalDefinition, owner.ContainingType)
                : SymbolEqualityComparer.Default.Equals(symbol.OriginalDefinition, declaration);
            var candidates = initializer ? owner.ContainingType.GetMembers().Where(Matches)
                .Where(m => !m.IsImplicitlyDeclared).Select(m => m.Name).Distinct().SelectMany(n => names[n]) : names[owner.Name];
            foreach (var syntax in candidates)
            {
                ct.ThrowIfCancellationRequested();
                var semantic = Semantic(syntax.SyntaxTree);
                var info = semantic.GetSymbolInfo(syntax, ct);
                if (info.CandidateReason == CandidateReason.LateBound && info.CandidateSymbols.Any(Matches))
                {
                    model.Error(syntax.GetLocation(), "Packager", "Cannot infer a codec through dynamic dispatch");
                    continue;
                }
                var symbol = info.Symbol;
                if (info.CandidateReason == CandidateReason.OverloadResolutionFailure &&
                    info.CandidateSymbols.FirstOrDefault(Matches) is IMethodSymbol candidate)
                {
                    if (syntax is GenericNameSyntax && candidate.Arity != 0) symbol = candidate;
                    else Deferred ??= syntax.GetLocation();
                }
                if (symbol is IMethodSymbol { ReducedFrom: not null } extension)
                    symbol = extension.GetConstructedReducedFrom();
                if (symbol == null || !Matches(symbol) || NameOnly(syntax, semantic, ct)) continue;
                if (syntax is SimpleNameSyntax name && DynamicInvocation(name, semantic, ct))
                    model.Error(syntax.GetLocation(), "Packager", "Cannot infer a codec through dynamic dispatch");
                else result.Add((symbol, syntax.GetLocation()));
            }
            return edges[owner] = result;
        }

        // An implicit base() has no call syntax. Carry the actual type
        // arguments through a chain of parameterless base constructors.
        private IMethodSymbol? MatchesConstruction(ISymbol? symbol, ISymbol owner, bool initializer)
        {
            if (symbol is not IMethodSymbol { MethodKind: MethodKind.Constructor } ctor) return null;
            for (int depth = 0; depth < 96; depth++)
            {
                ct.ThrowIfCancellationRequested();
                if (SymbolEqualityComparer.Default.Equals(ctor.ContainingType.OriginalDefinition, owner.ContainingType))
                    return initializer || SymbolEqualityComparer.Default.Equals(ctor.OriginalDefinition, owner) ? ctor : null;
                if (ctor.ContainingType.BaseType is not { SpecialType: SpecialType.None } parent ||
                    !SymbolEqualityComparer.Default.Equals(ctor.ContainingAssembly, compilation.Assembly) ||
                    ctor.DeclaringSyntaxReferences.Any(r => r.GetSyntax(ct) switch
                    {
                        ConstructorDeclarationSyntax c => c.Initializer != null,
                        TypeDeclarationSyntax t => t.BaseList?.Types.Any(b => b is PrimaryConstructorBaseTypeSyntax) == true,
                        _ => false
                    }))
                    return null;
                var next = parent.InstanceConstructors.FirstOrDefault(c => c.Parameters.Length == 0) ??
                    parent.InstanceConstructors.Where(c => c.Parameters.All(p => p.IsOptional || p.IsParams) &&
                        compilation.IsSymbolAccessibleWithin(c, ctor.ContainingType))
                    .OrderBy(c => c.Parameters.Any(p => p.IsParams)).FirstOrDefault();
                if (next == null) return null;
                ctor = next;
            }
            return null;
        }

        private ITypeSymbol Substitute(ITypeSymbol type, ISymbol owner, ISymbol target)
        {
            var map = new Dictionary<ITypeParameterSymbol, ITypeSymbol>(SymbolEqualityComparer.Default);
            if (owner is IMethodSymbol method && target is IMethodSymbol use)
                for (int i = 0; i < method.Arity; i++)
                    map[method.TypeParameters[i]] = use.TypeArguments[i];
            for (var parent = target.ContainingType; parent != null; parent = parent.ContainingType)
                for (int i = 0; i < parent.Arity; i++)
                    map[parent.OriginalDefinition.TypeParameters[i]] = parent.TypeArguments[i];

            return Rewrite(type, map);
        }

        private ITypeSymbol Rewrite(ITypeSymbol type, Dictionary<ITypeParameterSymbol, ITypeSymbol>? map)
        {
            if (type is ITypeParameterSymbol p && map != null && map.TryGetValue(p, out var resolved)) return resolved;
            if (type is IArrayTypeSymbol array)
            {
                var element = Rewrite(array.ElementType, map);
                return ReferenceEquals(element, array.ElementType) ? array : compilation.CreateArrayTypeSymbol(element, array.Rank);
            }
            if (type is not INamedTypeSymbol named) return type;
            var n = named.TupleUnderlyingType ?? named;
            if (!n.IsGenericType) return n;
            var definition = n.ConstructedFrom;
            if (n.ContainingType is { IsGenericType: true } parent)
            {
                var outer = (INamedTypeSymbol)Rewrite(parent, map);
                if (!ReferenceEquals(parent, outer))
                    definition = outer.GetTypeMembers(n.Name, n.Arity).Single(child =>
                        SymbolEqualityComparer.Default.Equals(child.OriginalDefinition, n.OriginalDefinition));
            }
            if (n.Arity == 0) return definition;
            ITypeSymbol[]? arguments = null;
            for (int i = 0; i < n.Arity; i++)
            {
                var arg = Rewrite(n.TypeArguments[i], map);
                if (!ReferenceEquals(arg, n.TypeArguments[i]))
                    (arguments ??= n.TypeArguments.ToArray())[i] = arg;
            }
            if (arguments == null && ReferenceEquals(definition, n.ConstructedFrom)) return n;
            return definition.Construct(arguments ?? n.TypeArguments.ToArray());
        }
    }
}
