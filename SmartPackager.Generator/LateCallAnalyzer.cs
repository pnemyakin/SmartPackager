using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SmartPackager.Schema;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

// Source generators cannot see each other's outputs. An analyzer runs against
// the completed compilation, where a generated proxy's return type is known.
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LateCallAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Invalid);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationAction(PackGenerator.CheckLateCalls);
    }
}

public sealed partial class PackGenerator
{
    private const string LateMarker = "__CheckLatePackCalls";

    private static void EmitLateCheck(StringBuilder code, ICollection<Call> selected)
    {
        // Unimplemented partial methods keep the exact type symbols available
        // to Roslyn and disappear from the assembly. No runtime registry.
        code.AppendLine($"        static partial void {LateMarker}();");
        foreach (var call in selected.OrderBy(x => Cs(x.Type), StringComparer.Ordinal))
            code.AppendLine($"        static partial void {LateMarker}(WireCodec<{Cs(call.Type)}> value);");
    }

    internal static void CheckLateCalls(CompilationAnalysisContext context)
    {
        var compilation = context.Compilation;
        var facade = compilation.Assembly.GetTypeByMetadataName("SmartPackager.Packager");
        if (facade == null || facade.GetMembers(LateMarker).IsEmpty) return;
        var known = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        foreach (var method in facade.GetMembers(LateMarker).OfType<IMethodSymbol>())
            if (method.Parameters.Length == 1 && method.Parameters[0].Type is INamedTypeSymbol { Arity: 1 } codec)
                known.Add(codec.TypeArguments[0]);

        var ct = context.CancellationToken;
        var sites = compilation.SyntaxTrees.SelectMany(t => t.GetRoot(ct).DescendantNodes())
            .OfType<SimpleNameSyntax>().Where(Candidate).ToImmutableArray();
        var model = new SchemaModel(compilation, context.ReportDiagnostic);
        foreach (var call in new CallGraph(compilation, model, ct).Resolve(sites))
        {
            if (known.Contains(call.Type) || call.Type.TypeKind == TypeKind.Error) continue;
            model.Error(call.Location, "Packager",
                $"The type {Cs(call.Type)} was only resolved after source generation. Specify the variable type, " +
                $"use Packager.Pack<{Cs(call.Type)}>(value) or request Packager.Create<{Cs(call.Type)}>() in this assembly");
        }
    }
}
