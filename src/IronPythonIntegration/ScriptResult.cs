namespace IronPythonIntegration;

/// <summary>
/// 脚本执行结果封装类
/// </summary>
/// <typeparam name="T">结果类型</typeparam>
public class ScriptResult<T>
{
    /// <summary>
    /// 是否执行成功
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// 执行结果值
    /// </summary>
    public T? Value { get; init; }

    /// <summary>
    /// 错误信息（如果执行失败）
    /// </summary>
    public string? Error { get; init; }

    /// <summary>
    /// 执行耗时（毫秒）
    /// </summary>
    public long ElapsedMilliseconds { get; init; }

    /// <summary>
    /// 创建成功结果
    /// </summary>
    public static ScriptResult<T> Ok(T value, long elapsed = 0) => new()
    {
        Success = true,
        Value = value,
        ElapsedMilliseconds = elapsed
    };

    /// <summary>
    /// 创建失败结果
    /// </summary>
    public static ScriptResult<T> Fail(string error, long elapsed = 0) => new()
    {
        Success = false,
        Error = error,
        ElapsedMilliseconds = elapsed
    };
}

/// <summary>
/// 非泛型脚本执行结果
/// </summary>
public class ScriptResult : ScriptResult<object?>
{
    /// <summary>
    /// 创建成功结果
    /// </summary>
    public static ScriptResult Ok(object? value = null, long elapsed = 0) => new()
    {
        Success = true,
        Value = value,
        ElapsedMilliseconds = elapsed
    };

    /// <summary>
    /// 创建失败结果
    /// </summary>
    public new static ScriptResult Fail(string error, long elapsed = 0) => new()
    {
        Success = false,
        Error = error,
        ElapsedMilliseconds = elapsed
    };
}
