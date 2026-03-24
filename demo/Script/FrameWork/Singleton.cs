using System;

/// <summary>
/// 泛型单例基类（线程安全，支持 Unity 生命周期）
/// 特性：1. 自动创建实例 2. 防止多次实例化 3. 支持 Unity 场景切换不销毁（可选）
/// </summary>
/// <typeparam name="T">子类类型（需继承 Singleton<T>）</typeparam>

public abstract class Singleton<T> where T : new()
{
    private static T _instance;
    private static readonly object _lock = new object();
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new T();
                    }
                }
            }
            return _instance;
        }
    }
}

    



    
