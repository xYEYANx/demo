using System;
using UnityEngine;

/// <summary>
/// 资源加载辅助类，提供静态方法简化调用
/// </summary>
public static class ResourceLoader
{
    /*
    /// <summary>
    /// 加载资源
    /// </summary>
    public static void LoadAsset<T>(string key, Action<T> onLoaded) where T : UnityEngine.Object
    {
        if (LoadManager.Instance == null)
        {
            Debug.LogError("LoadManager instance is null! Make sure it's placed in the scene.");
            onLoaded?.Invoke(null);
            return;
        }
        
        LoadManager.Instance.LoadAssetAsync(key, onLoaded);
    }

    /// <summary>
    /// 加载场景
    /// </summary>
    public static void LoadScene(string sceneName, LoadSceneMode loadMode = LoadSceneMode.Single, 
                                Action onLoaded = null, Action<float> onProgress = null)
    {
        if (LoadManager.Instance == null)
        {
            Debug.LogError("LoadManager instance is null! Make sure it's placed in the scene.");
            onLoaded?.Invoke();
            return;
        }
        
        LoadManager.Instance.LoadSceneAsync(sceneName, loadMode, onLoaded, onProgress);
    }

    /// <summary>
    /// 从对象池获取对象
    /// </summary>
    public static void GetFromPool(string key, Transform parent, Action<GameObject> onGet)
    {
        if (LoadManager.Instance == null)
        {
            Debug.LogError("LoadManager instance is null! Make sure it's placed in the scene.");
            onGet?.Invoke(null);
            return;
        }
        
        LoadManager.Instance.GetObjectFromPool(key, parent, onGet);
    }

    /// <summary>
    /// 将对象放回对象池
    /// </summary>
    public static void ReturnToPool(string key, GameObject obj)
    {
        if (LoadManager.Instance == null)
        {
            Debug.LogError("LoadManager instance is null! Make sure it's placed in the scene.");
            return;
        }
        
        LoadManager.Instance.ReturnObjectToPool(key, obj);
    }

    /// <summary>
    /// 卸载未使用的资源
    /// </summary>
    public static void UnloadUnused()
    {
        if (LoadManager.Instance != null)
        {
            LoadManager.Instance.UnloadUnusedAssets();
        }
    }
    */
}
