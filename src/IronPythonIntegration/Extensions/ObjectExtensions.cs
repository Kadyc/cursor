namespace IronPythonIntegration.Extensions;

/// <summary>
/// 对象扩展方法，用于简化与 Python 对象的交互
/// </summary>
public static class ObjectExtensions
{
    /// <summary>
    /// 将 .NET 对象转换为 Python 友好的字典
    /// </summary>
    /// <param name="obj">源对象</param>
    /// <returns>属性字典</returns>
    public static IDictionary<string, object?> ToPythonDict(this object obj)
    {
        var dict = new Dictionary<string, object?>();
        var properties = obj.GetType().GetProperties();
        
        foreach (var prop in properties)
        {
            if (prop.CanRead)
            {
                dict[prop.Name] = prop.GetValue(obj);
            }
        }
        
        return dict;
    }

    /// <summary>
    /// 尝试将动态对象转换为指定类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="obj">源对象</param>
    /// <param name="result">转换结果</param>
    /// <returns>是否转换成功</returns>
    public static bool TryConvert<T>(this object? obj, out T? result)
    {
        try
        {
            if (obj is T typed)
            {
                result = typed;
                return true;
            }

            if (obj == null)
            {
                result = default;
                return !typeof(T).IsValueType || Nullable.GetUnderlyingType(typeof(T)) != null;
            }

            result = (T)Convert.ChangeType(obj, typeof(T));
            return true;
        }
        catch
        {
            result = default;
            return false;
        }
    }
}
