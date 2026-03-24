using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class ObjectPool : MonoBehaviour
{
    #region MonoBehaviour单例
    private static ObjectPool _instance;
    private static readonly object _lock = new object();
    // 外部访问入口（懒加载+线程安全）
    public static ObjectPool Instance
    {
        get
        {
            // 线程安全检查
            lock (_lock)
            {
                // 若实例为空，尝试在场景中查找
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ObjectPool>();

                    // 若场景中未找到，自动创建一个挂载单例的 GameObject
                    if (_instance == null)
                    {
                        GameObject singletonObj = new GameObject(typeof(ObjectPool).Name + "_Singleton");
                        _instance = singletonObj.AddComponent<ObjectPool>();
                        Debug.Log($"场景中未找到 {typeof(ObjectPool).Name}，已自动创建实例！");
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
            _instance = this as ObjectPool;
            DontDestroyOnLoad(gameObject); // 可选：注释则随场景销毁，保留则跨场景持久化
        }
        else
        {
            // 若已存在实例，销毁当前重复对象
            Destroy(gameObject);
            Debug.LogWarning($"已存在 {typeof(ObjectPool).Name} 实例，当前重复对象已销毁！");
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
    private Dictionary<string, List<GameObject>> poolDic = new Dictionary<string, List<GameObject>>();

    public GameObject GetInstantiate(GameObject prefab, Transform parent)
    {
        if (prefab == null|| parent == null)
        {
            Debug.LogError("GetObj: Prefab cannot be null");
            return null;
        }

        string key = prefab.name;
        GameObject obj = GetObjectFromPool(key);

        if (obj == null)
        {
            obj = GetNewInstantiate(prefab, parent);
        }
        else {
            obj.SetActive(true);
            //新的生命周期函数
            obj.SendMessage("RefreshFromPool", SendMessageOptions.DontRequireReceiver);
            obj.transform.SetParent(parent);
        }

            return obj;
    }

    public void PushDestroy(GameObject obj)
    {
        if (obj == null)
        {
            Debug.LogError("PushObject: Cannot push null object");
            return;
        }

        string key = obj.name;
        //Debug.Log(obj.name);
        obj.SetActive(false);
        obj.transform.SetParent(transform);

        if (poolDic.ContainsKey(key))
        {
            poolDic[key].Add(obj);
        }
        else 
        {
            List<GameObject> pool = new List<GameObject>();
            pool.Add(obj);
            poolDic[key] = pool;
        }
        //if (poolDic.TryGetValue(key, out List<GameObject> pool))
        //{
        //    pool.Add(obj);
        //}
        //else
        //{
        //    pool = new List<GameObject>();
        //    pool.Add(obj);
        //    poolDic.Add(key, pool);
        //}
    }
    private GameObject GetObjectFromPool(string key)
    {
        if (poolDic.TryGetValue(key, out List<GameObject> pool) && pool.Count > 0)
        {
            GameObject obj = pool[0];
            pool.RemoveAt(0);
            return obj;
        }
        return null;
    }
    private GameObject GetNewInstantiate(GameObject prefab, Transform parent)
    {
        if (prefab == null || parent == null)
        {
            Debug.LogError("不能为空....");
            return null;
        }

        GameObject obj = GameObject.Instantiate(prefab, parent.position, Quaternion.identity, parent);
        obj.name = prefab.name;
        return obj;
    }

    //切换界面时清空对象池
    public void ClearObjectPool()
    {
        foreach (var obj in poolDic)
        {
            for(int i = obj.Value.Count - 1; i >= 0; i--)
            {
                Destroy(obj.Value[i]);
            }
        }
        poolDic.Clear();
    }
}
