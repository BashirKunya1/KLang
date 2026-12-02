
namespace KLang.Compiler.Semantics;

public sealed record SemanticDiagnostic(
    string Code,
    string Message);
