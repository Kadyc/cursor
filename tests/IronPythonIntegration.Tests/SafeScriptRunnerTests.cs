using Xunit;

namespace IronPythonIntegration.Tests;

public class SafeScriptRunnerTests : IDisposable
{
    private readonly SafeScriptRunner _runner;

    public SafeScriptRunnerTests()
    {
        _runner = new SafeScriptRunner(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task ExecuteAsync_ValidCode_ReturnsSuccess()
    {
        // Arrange
        var code = "1 + 1";

        // Act
        var result = await _runner.ExecuteAsync(code);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, (int)result.Value!);
        Assert.Null(result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_InvalidCode_ReturnsFailure()
    {
        // Arrange
        var code = "invalid syntax here !!!";

        // Act
        var result = await _runner.ExecuteAsync(code);

        // Assert
        Assert.False(result.Success);
        Assert.NotNull(result.Error);
        Assert.Contains("错误", result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_GenericVersion_ReturnsTypedResult()
    {
        // Arrange
        var code = "'Hello, IronPython!'";

        // Act
        var result = await _runner.ExecuteAsync<string>(code);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Hello, IronPython!", result.Value);
    }

    [Fact]
    public async Task ExecuteAsync_RecordsElapsedTime()
    {
        // Arrange
        var code = "sum(range(1000))";

        // Act
        var result = await _runner.ExecuteAsync(code);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.ElapsedMilliseconds >= 0);
    }

    [Fact]
    public async Task SetVariable_AndExecute_Works()
    {
        // Arrange
        _runner.SetVariable("data", new[] { 1, 2, 3, 4, 5 });

        // Act
        var result = await _runner.ExecuteAsync<int>("sum(data)");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(15, result.Value);
    }

    [Fact]
    public async Task ExecuteAsync_DivisionByZero_ReturnsFailure()
    {
        // Arrange
        var code = "1 / 0";

        // Act
        var result = await _runner.ExecuteAsync(code);

        // Assert
        Assert.False(result.Success);
        Assert.NotNull(result.Error);
    }

    public void Dispose()
    {
        _runner.Dispose();
    }
}
