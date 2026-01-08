# IronPython 示例脚本 - Hello World
# 此脚本演示基本的 IronPython 功能

def greet(name):
    """向指定的人打招呼"""
    return f"你好，{name}！欢迎使用 IronPython！"

def calculate_sum(numbers):
    """计算数字列表的总和"""
    return sum(numbers)

def fibonacci(n):
    """生成斐波那契数列的前 n 项"""
    if n <= 0:
        return []
    elif n == 1:
        return [0]
    elif n == 2:
        return [0, 1]
    
    fib = [0, 1]
    for i in range(2, n):
        fib.append(fib[i-1] + fib[i-2])
    return fib

# 如果直接运行此脚本
if __name__ == "__main__":
    print(greet("开发者"))
    print(f"1到10的和: {calculate_sum(range(1, 11))}")
    print(f"斐波那契数列前10项: {fibonacci(10)}")
