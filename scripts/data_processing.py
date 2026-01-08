# IronPython 示例脚本 - 数据处理
# 此脚本演示如何在 IronPython 中进行数据处理

def process_data(data):
    """
    处理数据列表，返回统计信息
    
    参数:
        data: 数字列表
    返回:
        包含统计信息的字典
    """
    if not data:
        return {"error": "数据为空"}
    
    sorted_data = sorted(data)
    n = len(data)
    
    return {
        "count": n,
        "sum": sum(data),
        "min": min(data),
        "max": max(data),
        "mean": sum(data) / n,
        "median": sorted_data[n // 2] if n % 2 == 1 else (sorted_data[n // 2 - 1] + sorted_data[n // 2]) / 2
    }

def filter_data(data, predicate_code):
    """
    根据条件过滤数据
    
    参数:
        data: 数据列表
        predicate_code: 过滤条件（Python 表达式字符串，使用 x 作为变量）
    返回:
        过滤后的列表
    """
    return [x for x in data if eval(predicate_code)]

def transform_data(data, transform_code):
    """
    转换数据列表中的每个元素
    
    参数:
        data: 数据列表
        transform_code: 转换表达式（Python 表达式字符串，使用 x 作为变量）
    返回:
        转换后的列表
    """
    return [eval(transform_code) for x in data]

def group_by(data, key_func_code):
    """
    按键分组数据
    
    参数:
        data: 数据列表
        key_func_code: 分组键表达式（Python 表达式字符串，使用 x 作为变量）
    返回:
        分组后的字典
    """
    result = {}
    for x in data:
        key = eval(key_func_code)
        if key not in result:
            result[key] = []
        result[key].append(x)
    return result

# 示例用法
if __name__ == "__main__":
    # 测试数据
    numbers = [1, 5, 3, 8, 2, 9, 4, 7, 6, 10]
    
    # 处理数据
    stats = process_data(numbers)
    print(f"数据统计: {stats}")
    
    # 过滤偶数
    evens = filter_data(numbers, "x % 2 == 0")
    print(f"偶数: {evens}")
    
    # 转换数据（平方）
    squares = transform_data(numbers, "x ** 2")
    print(f"平方: {squares}")
    
    # 按奇偶分组
    grouped = group_by(numbers, "'偶数' if x % 2 == 0 else '奇数'")
    print(f"分组: {grouped}")
