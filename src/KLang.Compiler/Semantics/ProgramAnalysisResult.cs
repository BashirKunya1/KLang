
namespace KLang.Compiler.Semantics;

/// <summary>
/// Contains the result of semantic analysis for an entire program.
/// </summary>
public sealed record ProgramAnalysisResult(
    IReadOnlyList<SemanticDiagnostic> Diagnostics)
{
    public bool IsValid => Diagnostics.Count == 0;
}
