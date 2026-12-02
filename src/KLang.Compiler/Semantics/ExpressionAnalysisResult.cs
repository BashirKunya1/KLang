
namespace KLang.Compiler.Semantics;

public sealed record ExpressionAnalysisResult(
    SemanticType Type,
    IReadOnlyList<SemanticDiagnostic> Diagnostics)
{
    public bool IsValid => Diagnostics.Count == 0;
}
