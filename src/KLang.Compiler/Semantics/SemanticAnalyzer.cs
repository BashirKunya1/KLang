
using KLang.Compiler.Ast;

namespace KLang.Compiler.Semantics;

/// <summary>
/// Performs semantic analysis on KLang expressions.
/// </summary>
public static class SemanticAnalyzer
{
    /// <summary>
    /// Infers the type of an expression without returning diagnostics.
    /// </summary>
    public static SemanticType InferType(ExpressionNode expression)
    {
        return Analyze(expression).Type;
    }

    /// <summary>
    /// Analyzes an expression and returns its inferred type and diagnostics.
    /// </summary>
    public static ExpressionAnalysisResult Analyze(ExpressionNode expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var diagnostics = new List<SemanticDiagnostic>();
        var type = AnalyzeExpression(expression, diagnostics);

        return new ExpressionAnalysisResult(type, diagnostics);
    }


    /// <summary>
    /// Analyzes every statement in a program and collects semantic diagnostics.
    /// </summary>
    public static ProgramAnalysisResult Analyze(ProgramNode program)
    {
        ArgumentNullException.ThrowIfNull(program);
    
        var diagnostics = new List<SemanticDiagnostic>();
    
        foreach (var statement in program.Statements)
        {
            AnalyzeStatement(statement, diagnostics);
        }
    
        return new ProgramAnalysisResult(diagnostics);
    }
    
    private static void AnalyzeStatement(
        StatementNode statement,
        List<SemanticDiagnostic> diagnostics)
    {
        switch (statement)
        {
            case PrintStatementNode print:
                AnalyzeExpression(print.Expression, diagnostics);
                break;
    
            case ExpressionStatementNode expressionStatement:
                AnalyzeExpression(expressionStatement.Expression, diagnostics);
                break;
    
            default:
                diagnostics.Add(new SemanticDiagnostic(
                    "SEM003",
                    $"Semantic analysis does not support statement type '{statement.GetType().Name}'."));
                break;
        }
    }


    private static SemanticType AnalyzeExpression(
        ExpressionNode expression,
        List<SemanticDiagnostic> diagnostics)
    {
        return expression switch
        {
            IntegerLiteralExpressionNode =>
                SemanticType.Integer,

            StringLiteralExpressionNode =>
                SemanticType.String,

            BooleanLiteralExpressionNode =>
                SemanticType.Boolean,

            IdentifierExpressionNode =>
                SemanticType.Unknown,

            UnaryExpressionNode unary =>
                AnalyzeUnary(unary, diagnostics),

            BinaryExpressionNode binary =>
                AnalyzeBinary(binary, diagnostics),

            _ =>
                SemanticType.Unknown
        };
    }

    private static SemanticType AnalyzeUnary(
        UnaryExpressionNode expression,
        List<SemanticDiagnostic> diagnostics)
    {
        var operandType = AnalyzeExpression(
            expression.Operand,
            diagnostics);

        var result = (expression.Operator, operandType) switch
        {
            ("+" or "-", SemanticType.Integer) =>
                SemanticType.Integer,

            ("!", SemanticType.Boolean) =>
                SemanticType.Boolean,

            _ => SemanticType.Unknown
        };

        if (result == SemanticType.Unknown &&
            operandType != SemanticType.Unknown)
        {
            diagnostics.Add(new SemanticDiagnostic(
                "SEM002",
                $"Unary operator '{expression.Operator}' cannot be applied to operand of type {operandType}."));
        }

        return result;
    }

    private static SemanticType AnalyzeBinary(
        BinaryExpressionNode expression,
        List<SemanticDiagnostic> diagnostics)
    {
        var leftType = AnalyzeExpression(
            expression.Left,
            diagnostics);

        var rightType = AnalyzeExpression(
            expression.Right,
            diagnostics);

        var result = InferBinaryResult(
            expression.Operator,
            leftType,
            rightType);

        if (result == SemanticType.Unknown &&
            leftType != SemanticType.Unknown &&
            rightType != SemanticType.Unknown)
        {
            diagnostics.Add(new SemanticDiagnostic(
                "SEM001",
                $"Binary operator '{expression.Operator}' cannot be applied to operands of type {leftType} and {rightType}."));
        }

        return result;
    }

    private static SemanticType InferBinaryResult(
        string op,
        SemanticType leftType,
        SemanticType rightType)
    {
        if (leftType == SemanticType.Integer &&
            rightType == SemanticType.Integer)
        {
            return op switch
            {
                "+" or "-" or "*" or "/" or "%" =>
                    SemanticType.Integer,

                "<" or "<=" or ">" or ">=" or "==" or "!=" =>
                    SemanticType.Boolean,

                _ => SemanticType.Unknown
            };
        }

        if (op is "==" or "!=" &&
            leftType == rightType &&
            leftType is SemanticType.String or SemanticType.Boolean)
        {
            return SemanticType.Boolean;
        }

        if (leftType == SemanticType.Boolean &&
            rightType == SemanticType.Boolean &&
            op is "&&" or "||")
        {
            return SemanticType.Boolean;
        }

        return SemanticType.Unknown;
    }
}
