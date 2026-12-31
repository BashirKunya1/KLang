namespace KLang.Compiler.Semantics;

/// <summary>
/// Contains the result of semantic analysis for an entire program.
/// </summary>
public sealed record ProgramAnalysisResult(
    IReadOnlyList<SemanticDiagnostic> Diagnostics)
{
    /// <summary>
    /// Indicates whether the program passed semantic analysis.
    /// </summary>
    public bool IsValid => Diagnostics.Count == 0;
}