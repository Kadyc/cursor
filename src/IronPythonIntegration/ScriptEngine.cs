using IronPython.Hosting;
using Microsoft.Scripting.Hosting;

namespace IronPythonIntegration;

/// <summary>
/// IronPython 脚本引擎封装类，提供在 .NET 应用中执行 Python 脚本的能力
/// </summary>
public class ScriptEngine : IDisposable
{
    private readonly Microsoft.Scripting.Hosting.ScriptEngine _engine;
    private readonly ScriptScope _scope;
    private bool _disposed;

    public ScriptEngine()
    {
        _engine = Python.CreateEngine();
        _scope = _engine.CreateScope();
    }

    /// <summary>
    /// 执行 Python 代码字符串
    /// </summary>
    /// <param name="code">Python 代码</param>
    /// <returns>执行结果</returns>
    public dynamic? Execute(string code)
    {
        ThrowIfDisposed();
        var source = _engine.CreateScriptSourceFromString(code);
        return source.Execute(_scope);
    }

    /// <summary>
    /// 执行 Python 代码并返回指定类型的结果
    /// </summary>
    /// <typeparam name="T">返回值类型</typeparam>
    /// <param name="code">Python 代码</param>
    /// <returns>执行结果</returns>
    public T Execute<T>(string code)
    {
        ThrowIfDisposed();
        var source = _engine.CreateScriptSourceFromString(code);
        return source.Execute<T>(_scope);
    }

    /// <summary>
    /// 执行 Python 脚本文件
    /// </summary>
    /// <param name="filePath">脚本文件路径</param>
    /// <returns>执行结果</returns>
    public dynamic? ExecuteFile(string filePath)
    {
        ThrowIfDisposed();
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"脚本文件不存在: {filePath}");
        }
        return _engine.ExecuteFile(filePath, _scope);
    }

    /// <summary>
    /// 设置脚本变量
    /// </summary>
    /// <param name="name">变量名</param>
    /// <param name="value">变量值</param>
    public void SetVariable(string name, object? value)
    {
        ThrowIfDisposed();
        _scope.SetVariable(name, value);
    }

    /// <summary>
    /// 获取脚本变量
    /// </summary>
    /// <param name="name">变量名</param>
    /// <returns>变量值</returns>
    public dynamic? GetVariable(string name)
    {
        ThrowIfDisposed();
        return _scope.GetVariable(name);
    }

    /// <summary>
    /// 获取指定类型的脚本变量
    /// </summary>
    /// <typeparam name="T">变量类型</typeparam>
    /// <param name="name">变量名</param>
    /// <returns>变量值</returns>
    public T GetVariable<T>(string name)
    {
        ThrowIfDisposed();
        return _scope.GetVariable<T>(name);
    }

    /// <summary>
    /// 检查变量是否存在
    /// </summary>
    /// <param name="name">变量名</param>
    /// <returns>是否存在</returns>
    public bool ContainsVariable(string name)
    {
        ThrowIfDisposed();
        return _scope.ContainsVariable(name);
    }

    /// <summary>
    /// 调用 Python 函数
    /// </summary>
    /// <param name="functionName">函数名</param>
    /// <param name="args">参数列表</param>
    /// <returns>函数返回值</returns>
    public dynamic? CallFunction(string functionName, params object[] args)
    {
        ThrowIfDisposed();
        var func = _scope.GetVariable(functionName);
        return _engine.Operations.Invoke(func, args);
    }

    /// <summary>
    /// 添加搜索路径，用于导入模块
    /// </summary>
    /// <param name="path">路径</param>
    public void AddSearchPath(string path)
    {
        ThrowIfDisposed();
        var paths = _engine.GetSearchPaths();
        paths.Add(path);
        _engine.SetSearchPaths(paths);
    }

    /// <summary>
    /// 重置作用域，清除所有变量
    /// </summary>
    public void ResetScope()
    {
        ThrowIfDisposed();
        var variables = _scope.GetVariableNames().ToList();
        foreach (var name in variables)
        {
            _scope.RemoveVariable(name);
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(ScriptEngine));
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
