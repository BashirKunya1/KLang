
using KLang.Compiler.Ast;
using KLang.Compiler.Lexing;
using KLang.Compiler.Parsing;
using KLang.Compiler.Semantics;
using Xunit;

namespace KLang.Compiler.Tests;

public sealed class SemanticAnalyzerTests
{
    [Fact]
    public void InferType_IntegerLiteral_ReturnsInteger()
    {
        var expression = new IntegerLiteralExpressionNode(42);

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Integer, actual);
    }

    [Fact]
    public void InferType_StringLiteral_ReturnsString()
    {
        var expression = new StringLiteralExpressionNode("hello");

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.String, actual);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void InferType_BooleanLiteral_ReturnsBoolean(bool value)
    {
        var expression = new BooleanLiteralExpressionNode(value);

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Boolean, actual);
    }

    [Fact]
    public void InferType_Identifier_ReturnsUnknown()
    {
        var expression = new IdentifierExpressionNode("counter");

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Unknown, actual);
    }


    [Theory]
    [InlineData("+")]
    [InlineData("-")]
    [InlineData("*")]
    [InlineData("/")]
    [InlineData("%")]
    public void InferType_IntegerArithmetic_ReturnsInteger(
        string op)
    {
        var expression = new BinaryExpressionNode(
            new IntegerLiteralExpressionNode(10),
            op,
            new IntegerLiteralExpressionNode(2));

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Integer, actual);
    }

    [Theory]
    [InlineData("<")]
    [InlineData("<=")]
    [InlineData(">")]
    [InlineData(">=")]
    [InlineData("==")]
    [InlineData("!=")]
    public void InferType_IntegerComparison_ReturnsBoolean(
        string op)
    {
        var expression = new BinaryExpressionNode(
            new IntegerLiteralExpressionNode(10),
            op,
            new IntegerLiteralExpressionNode(20));

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Boolean, actual);
    }

    [Theory]
    [InlineData("&&")]
    [InlineData("||")]
    public void InferType_LogicalOperator_ReturnsBoolean(
        string op)
    {
        var expression = new BinaryExpressionNode(
            new BooleanLiteralExpressionNode(true),
            op,
            new BooleanLiteralExpressionNode(false));

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Boolean, actual);
    }

    [Theory]
    [InlineData("-")]
    [InlineData("+")]
    public void InferType_NumericUnaryOperator_ReturnsInteger(
        string op)
    {
        var expression = new UnaryExpressionNode(
            op,
            new IntegerLiteralExpressionNode(42));

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Integer, actual);
    }

    [Fact]
    public void InferType_LogicalNot_ReturnsBoolean()
    {
        var expression = new UnaryExpressionNode(
            "!",
            new BooleanLiteralExpressionNode(true));

        var actual = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Boolean, actual);
    }



    [Theory]
    [InlineData("\"hello\" + 10;")]
    [InlineData("true - false;")]
    [InlineData("10 && 20;")]
    [InlineData("!42;")]
    [InlineData("\"hello\" < \"world\";")]
    public void InferType_WithInvalidOperands_ReturnsUnknown(string source)
    {
        var expression = ParseExpression(source);

        var result = SemanticAnalyzer.InferType(expression);

        Assert.Equal(SemanticType.Unknown, result);
    }


    [Fact]
    public void ExpressionAnalysisResult_WithNoDiagnostics_IsValid()
    {
        var result = new ExpressionAnalysisResult(
            SemanticType.Integer,
            []);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void ExpressionAnalysisResult_WithDiagnostics_IsInvalid()
    {
        var result = new ExpressionAnalysisResult(
            SemanticType.Unknown,
            [
                new SemanticDiagnostic(
                    "SEM001",
                    "Invalid operands.")
            ]);

        Assert.False(result.IsValid);
    }


    [Fact]
    public void Analyze_InvalidArithmeticOperands_ReturnsDiagnostic()
    {
        var expression = new BinaryExpressionNode(
            new IntegerLiteralExpressionNode(10),
            "+",
            new BooleanLiteralExpressionNode(true));

        var result = SemanticAnalyzer.Analyze(expression);

        Assert.Equal(SemanticType.Unknown, result.Type);
        Assert.False(result.IsValid);

        var diagnostic = Assert.Single(result.Diagnostics);

        Assert.Equal("SEM001", diagnostic.Code);
        Assert.Contains("+", diagnostic.Message);
        Assert.Contains("Integer", diagnostic.Message);
        Assert.Contains("Boolean", diagnostic.Message);
    }

    [Fact]
    public void Analyze_ValidArithmeticExpression_ReturnsIntegerWithoutDiagnostics()
    {
        var expression = new BinaryExpressionNode(
            new IntegerLiteralExpressionNode(10),
            "+",
            new IntegerLiteralExpressionNode(20));

        var result = SemanticAnalyzer.Analyze(expression);

        Assert.Equal(SemanticType.Integer, result.Type);
        Assert.True(result.IsValid);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void Analyze_InvalidUnaryOperand_ReturnsDiagnostic()
    {
        var expression = new UnaryExpressionNode(
            "!",
            new IntegerLiteralExpressionNode(42));

        var result = SemanticAnalyzer.Analyze(expression);

        Assert.Equal(SemanticType.Unknown, result.Type);
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Code == "SEM002");
    }

    [Theory]
    [InlineData("\"hello\" + 10;", "SEM001")]
    [InlineData("true - false;", "SEM001")]
    [InlineData("10 && 20;", "SEM001")]
    [InlineData("!42;", "SEM002")]
    [InlineData("\"hello\" < \"world\";", "SEM001")]
    public void Analyze_InvalidExpressions_ReturnsExpectedDiagnostic(
        string source,
        string expectedCode)
    {
        var expression = ParseExpression(source);
    
        var result = SemanticAnalyzer.Analyze(expression);
    
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Code == expectedCode);
    }
    
    [Fact]
    public void Analyze_UnknownIdentifier_DoesNotReportOperatorDiagnostic()
    {
        var expression = ParseExpression("unknownVariable + 10;");
    
        var result = SemanticAnalyzer.Analyze(expression);
    
        Assert.Equal(SemanticType.Unknown, result.Type);
        Assert.DoesNotContain(result.Diagnostics, d => d.Code == "SEM001");
    }
    
    [Fact]
    public void Analyze_NestedInvalidExpression_PreservesDiagnostic()
    {
        var expression = ParseExpression("(10 + true) * 2;");
    
        var result = SemanticAnalyzer.Analyze(expression);
    
        Assert.Equal(SemanticType.Unknown, result.Type);
        Assert.Contains(result.Diagnostics, d => d.Code == "SEM001");
    }


    [Fact]
    public void Analyze_ValidProgram_ReturnsNoDiagnostics()
    {
        var program = ParseProgram(
            """
            print(10 + 20);
            print(true && false);
            print("Hello");
            """);
    
        var result = SemanticAnalyzer.Analyze(program);
    
        Assert.True(result.IsValid);
        Assert.Empty(result.Diagnostics);
    }
    
    [Fact]
    public void Analyze_ProgramWithOneInvalidExpression_ReturnsDiagnostic()
    {
        var program = ParseProgram(
            """
            print(10 + true);
            print("Hello");
            """);
    
        var result = SemanticAnalyzer.Analyze(program);
    
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Code == "SEM001");
    }
    
    [Fact]
    public void Analyze_ProgramWithMultipleInvalidExpressions_ReturnsAllDiagnostics()
    {
        var program = ParseProgram(
            """
            print(10 + true);
            print(!42);
            print("Hello" < "World");
            """);
    
        var result = SemanticAnalyzer.Analyze(program);
    
        Assert.False(result.IsValid);
        Assert.Equal(3, result.Diagnostics.Count);
    
        Assert.Contains(result.Diagnostics, d => d.Code == "SEM001");
        Assert.Contains(result.Diagnostics, d => d.Code == "SEM002");
    }
    
    [Fact]
    public void Analyze_EmptyProgram_ReturnsNoDiagnostics()
    {
        var program = ParseProgram("");
    
        var result = SemanticAnalyzer.Analyze(program);
    
        Assert.True(result.IsValid);
        Assert.Empty(result.Diagnostics);
    }
    
    private static ProgramNode ParseProgram(string source)
    {
        var tokens = new Lexer(source).Tokenize();
        return new Parser(tokens).ParseProgram();
    }


    private static ExpressionNode ParseExpression(string source)
    {
        var tokens = new Lexer(source).Tokenize();
        var program = new Parser(tokens).ParseProgram();

        var statement = Assert.IsType<ExpressionStatementNode>(
            Assert.Single(program.Statements));

        return statement.Expression;
    }



}
