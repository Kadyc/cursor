# IronPython 集成指南

## 概述

本项目提供了一个在 .NET 应用程序中集成 IronPython 脚本引擎的完整解决方案。IronPython 是 Python 语言在 .NET 平台上的实现，允许您在 C# 应用程序中执行 Python 脚本，并实现 .NET 与 Python 之间的无缝互操作。

## 功能特性

- ✅ **执行 Python 代码** - 直接执行 Python 代码字符串或脚本文件
- ✅ **变量交互** - 在 .NET 和 Python 之间传递变量
- ✅ **函数调用** - 调用 Python 中定义的函数
- ✅ **类型转换** - 自动处理 .NET 和 Python 类型之间的转换
- ✅ **安全执行** - 提供超时控制和错误处理
- ✅ **.NET 互操作** - 在 Python 中访问 .NET 类库

## 快速开始

### 安装

```bash
dotnet restore
dotnet build
```

### 基本用法

```csharp
using IronPythonIntegration;

// 创建脚本引擎
using var engine = new ScriptEngine();

// 执行简单表达式
var result = engine.Execute<int>("1 + 2");
Console.WriteLine(result);  // 输出: 3

// 设置变量
engine.SetVariable("name", "世界");
var greeting = engine.Execute<string>("f'你好，{name}！'");
Console.WriteLine(greeting);  // 输出: 你好，世界！

// 定义并调用函数
engine.Execute(@"
def calculate(x, y):
    return x * y + 10
");
var funcResult = engine.CallFunction("calculate", 5, 3);
Console.WriteLine(funcResult);  // 输出: 25
```

### 安全执行器

对于需要超时控制和错误处理的场景，使用 `SafeScriptRunner`：

```csharp
using IronPythonIntegration;

using var runner = new SafeScriptRunner(TimeSpan.FromSeconds(10));

// 异步执行
var result = await runner.ExecuteAsync("sum(range(100))");

if (result.Success)
{
    Console.WriteLine($"结果: {result.Value}");
    Console.WriteLine($"耗时: {result.ElapsedMilliseconds}ms");
}
else
{
    Console.WriteLine($"错误: {result.Error}");
}
```

## 项目结构

```
├── src/
│   └── IronPythonIntegration/
│       ├── ScriptEngine.cs         # 核心脚本引擎
│       ├── SafeScriptRunner.cs     # 安全执行器
│       ├── ScriptResult.cs         # 结果封装类
│       └── Extensions/
│           └── ObjectExtensions.cs # 扩展方法
├── tests/
│   └── IronPythonIntegration.Tests/
│       ├── ScriptEngineTests.cs    # 引擎测试
│       └── SafeScriptRunnerTests.cs # 安全执行器测试
├── scripts/
│   ├── hello.py                    # 示例脚本
│   ├── data_processing.py          # 数据处理示例
│   └── dotnet_interop.py           # .NET 互操作示例
└── docs/
    └── README.md                   # 本文档
```

## API 参考

### ScriptEngine 类

| 方法 | 描述 |
|------|------|
| `Execute(string code)` | 执行 Python 代码 |
| `Execute<T>(string code)` | 执行代码并返回指定类型结果 |
| `ExecuteFile(string filePath)` | 执行脚本文件 |
| `SetVariable(string name, object value)` | 设置脚本变量 |
| `GetVariable(string name)` | 获取脚本变量 |
| `GetVariable<T>(string name)` | 获取指定类型的变量 |
| `CallFunction(string name, params object[] args)` | 调用 Python 函数 |
| `AddSearchPath(string path)` | 添加模块搜索路径 |
| `ResetScope()` | 重置作用域 |

### SafeScriptRunner 类

| 方法 | 描述 |
|------|------|
| `ExecuteAsync(string code, TimeSpan? timeout)` | 异步安全执行代码 |
| `ExecuteAsync<T>(string code, TimeSpan? timeout)` | 异步执行并返回指定类型 |
| `ExecuteFileAsync(string filePath, TimeSpan? timeout)` | 异步执行脚本文件 |

### ScriptResult 类

| 属性 | 描述 |
|------|------|
| `Success` | 是否执行成功 |
| `Value` | 执行结果值 |
| `Error` | 错误信息 |
| `ElapsedMilliseconds` | 执行耗时 |

## 最佳实践

1. **使用 using 语句** - 确保正确释放资源
2. **设置合理超时** - 防止恶意脚本无限执行
3. **验证输入** - 在执行用户提供的脚本前进行验证
4. **错误处理** - 始终检查 `ScriptResult.Success`
5. **类型安全** - 尽量使用泛型方法获取正确类型

## 许可证

MIT License
