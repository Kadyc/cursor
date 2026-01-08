using System.Diagnostics;

namespace IronPythonIntegration;

/// <summary>
/// 安全的脚本执行器，提供错误处理和超时控制
/// </summary>
public class SafeScriptRunner : IDisposable
{
    private readonly ScriptEngine _engine;
    private readonly TimeSpan _defaultTimeout;
    private bool _disposed;

    public SafeScriptRunner(TimeSpan? defaultTimeout = null)
    {
        _engine = new ScriptEngine();
        _defaultTimeout = defaultTimeout ?? TimeSpan.FromSeconds(30);
    }

    /// <summary>
    /// 安全执行 Python 代码
    /// </summary>
    /// <param name="code">Python 代码</param>
    /// <param name="timeout">超时时间（可选）</param>
    /// <returns>执行结果</returns>
    public async Task<ScriptResult> ExecuteAsync(string code, TimeSpan? timeout = null)
    {
        ThrowIfDisposed();
        var effectiveTimeout = timeout ?? _defaultTimeout;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var cts = new CancellationTokenSource(effectiveTimeout);
            var result = await Task.Run(() => _engine.Execute(code), cts.Token);
            stopwatch.Stop();
            return ScriptResult.Ok(result, stopwatch.ElapsedMilliseconds);
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();
            return ScriptResult.Fail($"脚本执行超时 ({effectiveTimeout.TotalSeconds}秒)", stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return ScriptResult.Fail($"脚本执行错误: {ex.Message}", stopwatch.ElapsedMilliseconds);
        }
    }

    /// <summary>
    /// 安全执行 Python 代码并返回指定类型结果
    /// </summary>
    /// <typeparam name="T">结果类型</typeparam>
    /// <param name="code">Python 代码</param>
    /// <param name="timeout">超时时间（可选）</param>
    /// <returns>执行结果</returns>
    public async Task<ScriptResult<T>> ExecuteAsync<T>(string code, TimeSpan? timeout = null)
    {
        ThrowIfDisposed();
        var effectiveTimeout = timeout ?? _defaultTimeout;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var cts = new CancellationTokenSource(effectiveTimeout);
            var result = await Task.Run(() => _engine.Execute<T>(code), cts.Token);
            stopwatch.Stop();
            return ScriptResult<T>.Ok(result, stopwatch.ElapsedMilliseconds);
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();
            return ScriptResult<T>.Fail($"脚本执行超时 ({effectiveTimeout.TotalSeconds}秒)", stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return ScriptResult<T>.Fail($"脚本执行错误: {ex.Message}", stopwatch.ElapsedMilliseconds);
        }
    }

    /// <summary>
    /// 安全执行 Python 脚本文件
    /// </summary>
    /// <param name="filePath">脚本文件路径</param>
    /// <param name="timeout">超时时间（可选）</param>
    /// <returns>执行结果</returns>
    public async Task<ScriptResult> ExecuteFileAsync(string filePath, TimeSpan? timeout = null)
    {
        ThrowIfDisposed();
        var effectiveTimeout = timeout ?? _defaultTimeout;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var cts = new CancellationTokenSource(effectiveTimeout);
            var result = await Task.Run(() => _engine.ExecuteFile(filePath), cts.Token);
            stopwatch.Stop();
            return ScriptResult.Ok(result, stopwatch.ElapsedMilliseconds);
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();
            return ScriptResult.Fail($"脚本执行超时 ({effectiveTimeout.TotalSeconds}秒)", stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return ScriptResult.Fail($"脚本执行错误: {ex.Message}", stopwatch.ElapsedMilliseconds);
        }
    }

    /// <summary>
    /// 设置脚本变量
    /// </summary>
    public void SetVariable(string name, object? value)
    {
        ThrowIfDisposed();
        _engine.SetVariable(name, value);
    }

    /// <summary>
    /// 获取脚本变量
    /// </summary>
    public T GetVariable<T>(string name)
    {
        ThrowIfDisposed();
        return _engine.GetVariable<T>(name);
    }

    /// <summary>
    /// 添加搜索路径
    /// </summary>
    public void AddSearchPath(string path)
    {
        ThrowIfDisposed();
        _engine.AddSearchPath(path);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(SafeScriptRunner));
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _engine.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
