using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.AddressableAssets;
//using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
//用于管理内存资源加载卸载的 不知道带不带引用计数
public class LoadManager : MonoBehaviour
{
    #region MonoBehaviour单例
    private static LoadManager _instance;
    private static readonly object _lock = new object();
    // 外部访问入口（懒加载+线程安全）
    public static LoadManager Instance
    {
        get
        {
            // 线程安全检查
            lock (_lock)
            {
                // 若实例为空，尝试在场景中查找
                if (_instance == null)
                {
                    _instance = FindObjectOfType<LoadManager>();

                    // 若场景中未找到，自动创建一个挂载单例的 GameObject
                    if (_instance == null)
                    {
                        GameObject singletonObj = new GameObject(typeof(LoadManager).Name + "_Singleton");
                        _instance = singletonObj.AddComponent<LoadManager>();
                        Debug.Log($"场景中未找到 {typeof(LoadManager).Name}，已自动创建实例！");
                    }
                }
                return _instance;
            }
        }
    }
    void Awake()
    {
        // 若实例未初始化，当前对象作为实例
        if (_instance == null)
        {
            _instance = this as LoadManager;
            DontDestroyOnLoad(gameObject); // 可选：注释则随场景销毁，保留则跨场景持久化
        }
        else
        {
            // 若已存在实例，销毁当前重复对象
            Destroy(gameObject);
            Debug.LogWarning($"已存在 {typeof(LoadManager).Name} 实例，当前重复对象已销毁！");
        }
    }
    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
    #endregion
    /*
    // 资源缓存字典
    private Dictionary<string, object> _resourceCache = new Dictionary<string, object>();
    
    // 异步操作字典，用于跟踪正在加载的资源
    private Dictionary<string, AsyncOperationHandle> _asyncOperations = new Dictionary<string, AsyncOperationHandle>();
    
    // 对象池字典
    private Dictionary<string, Queue<GameObject>> _objectPools = new Dictionary<string, Queue<GameObject>>();

    #region 资源加载

    /// <summary>
    /// 异步加载资源（使用Addressables）
    /// </summary>
    /// <typeparam name="T">资源类型</typeparam>
    /// <param name="key">资源键值</param>
    /// <param name="onLoaded">加载完成回调</param>
    public void LoadAssetAsync<T>(string key, Action<T> onLoaded) where T : UnityEngine.Object
    {
        // 检查缓存
        if (_resourceCache.TryGetValue(key, out var cachedAsset))
        {
            onLoaded?.Invoke(cachedAsset as T);
            return;
        }

        // 检查是否已有相同的加载操作
        if (_asyncOperations.TryGetValue(key, out var existingHandle))
        {
            // 如果操作已完成，直接使用结果
            if (existingHandle.IsDone)
            {
                var result = existingHandle.Result as T;
                _resourceCache[key] = result;
                onLoaded?.Invoke(result);
                _asyncOperations.Remove(key);
            }
            else
            {
                // 操作正在进行中，添加完成回调
                existingHandle.Completed += handle =>
                {
                    if (handle.Status == AsyncOperationStatus.Succeeded)
                    {
                        var result = handle.Result as T;
                        _resourceCache[key] = result;
                        onLoaded?.Invoke(result);
                    }
                    else
                    {
                        Debug.LogError($"Failed to load asset: {key} - {handle.OperationException.Message}");
                        onLoaded?.Invoke(null);
                    }
                    _asyncOperations.Remove(key);
                };
            }
            return;
        }

        // 开始新的加载操作
        var handle = Addressables.LoadAssetAsync<T>(key);
        _asyncOperations[key] = handle;

        handle.Completed += operation =>
        {
            if (operation.Status == AsyncOperationStatus.Succeeded)
            {
                _resourceCache[key] = operation.Result;
                onLoaded?.Invoke(operation.Result);
            }
            else
            {
                Debug.LogError($"Failed to load asset: {key} - {operation.OperationException.Message}");
                onLoaded?.Invoke(null);
            }
            _asyncOperations.Remove(key);
        };
    }
    */
    /// <summary>
    /// 异步加载场景
    /// </summary>
    /// <param name="sceneName">场景名称</param>
    /// <param name="loadMode">加载模式</param>
    /// <param name="onLoaded">加载完成回调</param>
    /// <param name="onProgress">加载进度回调</param>
    public void LoadSceneAsync(string sceneName, LoadSceneMode loadMode, Action onLoaded = null, Action<float> onProgress = null)
    {
        Debug.Log("进入了LoadManager方法");
        StartCoroutine(LoadSceneCoroutine(sceneName, loadMode, onLoaded, onProgress));
    }

    private IEnumerator LoadSceneCoroutine(string sceneName, LoadSceneMode loadMode, Action onLoaded, Action<float> onProgress)
    {
        AsyncOperation asyncOp = SceneManager.LoadSceneAsync(sceneName, loadMode);
        asyncOp.allowSceneActivation = true;

        while (!asyncOp.isDone)
        {
            // 进度值在0.9时场景已加载完成，等待最后激活
            float progress = Mathf.Clamp01(asyncOp.progress / 0.9f);
            onProgress?.Invoke(progress);
            yield return null;
        }

        onLoaded?.Invoke();
    }
    /*
    #endregion
    
    #region 对象池管理

    /// <summary>
    /// 从对象池获取对象
    /// </summary>
    /// <param name="key">预制体键值</param>
    /// <param name="parent">父节点</param>
    /// <param name="onGet">获取到对象回调</param>
    public void GetObjectFromPool(string key, Transform parent, Action<GameObject> onGet)
    {
        // 检查对象池
        if (_objectPools.TryGetValue(key, out var pool) && pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            obj.transform.SetParent(parent);
            obj.transform.localPosition = Vector3.zero;
            onGet?.Invoke(obj);
            return;
        }

        // 池中没有，加载新对象
        LoadAssetAsync<GameObject>(key, prefab =>
        {
            if (prefab != null)
            {
                GameObject obj = Instantiate(prefab, parent);
                obj.name = prefab.name; // 移除克隆标记
                onGet?.Invoke(obj);
            }
            else
            {
                Debug.LogError($"Failed to get object from pool: {key} - prefab not found");
                onGet?.Invoke(null);
            }
        });
    }

    /// <summary>
    /// 将对象放回对象池
    /// </summary>
    /// <param name="key">预制体键值</param>
    /// <param name="obj">要回收的对象</param>
    public void ReturnObjectToPool(string key, GameObject obj)
    {
        if (obj == null) return;

        obj.SetActive(false);
        obj.transform.SetParent(transform); // 归位到LoadManager下

        if (!_objectPools.ContainsKey(key))
        {
            _objectPools[key] = new Queue<GameObject>();
        }

        // 防止重复入池
        if (!_objectPools[key].Contains(obj))
        {
            _objectPools[key].Enqueue(obj);
        }
    }

    /// <summary>
    /// 清理指定对象池
    /// </summary>
    /// <param name="key">预制体键值</param>
    public void ClearObjectPool(string key)
    {
        if (_objectPools.TryGetValue(key, out var pool))
        {
            while (pool.Count > 0)
            {
                Destroy(pool.Dequeue());
            }
            _objectPools.Remove(key);
        }
    }

    /// <summary>
    /// 清理所有对象池
    /// </summary>
    public void ClearAllObjectPools()
    {
        foreach (var pool in _objectPools.Values)
        {
            while (pool.Count > 0)
            {
                Destroy(pool.Dequeue());
            }
        }
        _objectPools.Clear();
    }

    #endregion

    #region 资源卸载

    /// <summary>
    /// 卸载指定资源
    /// </summary>
    /// <param name="key">资源键值</param>
    public void UnloadAsset(string key)
    {
        if (_resourceCache.TryGetValue(key, out var asset))
        {
            _resourceCache.Remove(key);
            Addressables.Release(asset);
        }
    }

    /// <summary>
    /// 卸载所有未使用的资源
    /// </summary>
    public void UnloadUnusedAssets()
    {
        Resources.UnloadUnusedAssets();
        // 对于Addressables资源，我们可以释放没有引用的资源
        List<string> keysToRemove = new List<string>();
        foreach (var kvp in _resourceCache)
        {
            // 简单检查：如果是GameObject且已被销毁，则移除
            if (kvp.Value is GameObject go && go == null)
            {
                keysToRemove.Add(kvp.Key);
            }
        }
        foreach (var key in keysToRemove)
        {
            _resourceCache.Remove(key);
        }
    }

    /// <summary>
    /// 清理所有资源
    /// </summary>
    public void ClearAllResources()
    {
        foreach (var asset in _resourceCache.Values)
        {
            Addressables.Release(asset);
        }
        _resourceCache.Clear();
        
        // 取消所有正在进行的加载操作
        foreach (var handle in _asyncOperations.Values)
        {
            if (!handle.IsDone)
            {
                Addressables.Release(handle);
            }
        }
        _asyncOperations.Clear();
        
        ClearAllObjectPools();
    }

    #endregion

    private void OnDestroy()
    {
        ClearAllResources();
    }
    */

}