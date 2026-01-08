using Xunit;

namespace IronPythonIntegration.Tests;

public class ScriptEngineTests : IDisposable
{
    private readonly ScriptEngine _engine;

    public ScriptEngineTests()
    {
        _engine = new ScriptEngine();
    }

    [Fact]
    public void Execute_SimpleExpression_ReturnsResult()
    {
        // Arrange
        var code = "1 + 2";

        // Act
        var result = _engine.Execute<int>(code);

        // Assert
        Assert.Equal(3, result);
    }

    [Fact]
    public void Execute_StringConcatenation_ReturnsResult()
    {
        // Arrange
        var code = "'Hello, ' + 'World!'";

        // Act
        var result = _engine.Execute<string>(code);

        // Assert
        Assert.Equal("Hello, World!", result);
    }

    [Fact]
    public void SetVariable_AndUseInScript_Works()
    {
        // Arrange
        _engine.SetVariable("x", 10);
        _engine.SetVariable("y", 20);

        // Act
        var result = _engine.Execute<int>("x + y");

        // Assert
        Assert.Equal(30, result);
    }

    [Fact]
    public void GetVariable_AfterExecution_ReturnsValue()
    {
        // Arrange & Act
        _engine.Execute("result = 42");
        var result = _engine.GetVariable<int>("result");

        // Assert
        Assert.Equal(42, result);
    }

    [Fact]
    public void ContainsVariable_ExistingVariable_ReturnsTrue()
    {
        // Arrange
        _engine.SetVariable("myVar", "test");

        // Act & Assert
        Assert.True(_engine.ContainsVariable("myVar"));
    }

    [Fact]
    public void ContainsVariable_NonExistingVariable_ReturnsFalse()
    {
        // Act & Assert
        Assert.False(_engine.ContainsVariable("nonExisting"));
    }

    [Fact]
    public void CallFunction_DefinedFunction_ReturnsResult()
    {
        // Arrange
        _engine.Execute(@"
def add(a, b):
    return a + b
");

        // Act
        var result = _engine.CallFunction("add", 5, 3);

        // Assert
        Assert.Equal(8, (int)result);
    }

    [Fact]
    public void Execute_ListComprehension_Works()
    {
        // Arrange
        var code = "[x * 2 for x in range(5)]";

        // Act
        _engine.Execute($"result = {code}");
        var result = _engine.GetVariable("result");

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void ResetScope_ClearsVariables()
    {
        // Arrange
        _engine.SetVariable("testVar", 123);
        Assert.True(_engine.ContainsVariable("testVar"));

        // Act
        _engine.ResetScope();

        // Assert
        Assert.False(_engine.ContainsVariable("testVar"));
    }

    [Fact]
    public void Execute_WithDotNetObject_CanAccessProperties()
    {
        // Arrange
        var person = new { Name = "张三", Age = 30 };
        _engine.SetVariable("person", person);

        // Act
        var name = _engine.Execute<string>("person.Name");
        var age = _engine.Execute<int>("person.Age");

        // Assert
        Assert.Equal("张三", name);
        Assert.Equal(30, age);
    }

    public void Dispose()
    {
        _engine.Dispose();
    }
}
