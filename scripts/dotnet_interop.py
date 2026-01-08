# IronPython 示例脚本 - .NET 互操作
# 此脚本演示如何在 IronPython 中使用 .NET 类库

import clr

# 添加 .NET 程序集引用
clr.AddReference("System")
clr.AddReference("System.Collections")

from System import DateTime, TimeSpan, Guid
from System.Collections.Generic import List, Dictionary

def get_current_time():
    """获取当前时间（使用 .NET DateTime）"""
    return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

def create_guid():
    """创建新的 GUID"""
    return str(Guid.NewGuid())

def create_dotnet_list(items):
    """创建 .NET List<string>"""
    dotnet_list = List[str]()
    for item in items:
        dotnet_list.Add(str(item))
    return dotnet_list

def create_dotnet_dictionary(py_dict):
    """将 Python 字典转换为 .NET Dictionary"""
    dotnet_dict = Dictionary[str, str]()
    for key, value in py_dict.items():
        dotnet_dict.Add(str(key), str(value))
    return dotnet_dict

def time_difference(start_str, end_str):
    """
    计算两个时间之间的差异
    
    参数:
        start_str: 开始时间字符串 (格式: yyyy-MM-dd HH:mm:ss)
        end_str: 结束时间字符串 (格式: yyyy-MM-dd HH:mm:ss)
    返回:
        时间差信息字典
    """
    start = DateTime.Parse(start_str)
    end = DateTime.Parse(end_str)
    diff = end - start
    
    return {
        "total_days": diff.TotalDays,
        "total_hours": diff.TotalHours,
        "total_minutes": diff.TotalMinutes,
        "total_seconds": diff.TotalSeconds
    }

# 示例用法
if __name__ == "__main__":
    print(f"当前时间: {get_current_time()}")
    print(f"新 GUID: {create_guid()}")
    
    # 创建 .NET 集合
    items = ["苹果", "香蕉", "橙子"]
    dotnet_list = create_dotnet_list(items)
    print(f".NET List 元素数量: {dotnet_list.Count}")
    
    # 创建 .NET 字典
    py_dict = {"name": "张三", "age": "30", "city": "北京"}
    dotnet_dict = create_dotnet_dictionary(py_dict)
    print(f".NET Dictionary 元素数量: {dotnet_dict.Count}")
