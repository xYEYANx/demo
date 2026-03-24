using System.Collections.Generic;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.RuleTile.TilingRuleOutput;
using static UnityEngine.UI.Slider;

public enum PathName {
    main,
    cardDetail,
    thinkPanel,
    savePanel,
    settingPanel,
    eventTriggerPanel,
    eventFinishPanel,
    cardContainterPanel,
    tipsLayoutPanel,
    dialogBoxPanel,
    eventOptionPanel,
    eventRollPanel,
    eventStartBattlePanel,
    gameOverPanel,

    //常驻事件
    chengTianShan,
    tieJiangPu,
    shuZhai,
    yiGuan,

    battlePanel,
    battleResultPanel,
    blanceView
}

public enum UILayer
{
    hide,
    panel,
    top
}

public class PanelObejct {
    public GameObject panel;
    public PathName name;
}
/// <summary>
/// Unity 2D 专用 UI 管理器
/// 负责界面切换、弹窗管理、分辨率适配、UI事件分发
/// </summary>
public class UIManager : Singleton<UIManager>
{
    private Canvas _uiCanvas;
    public GameObject hideLayer;
    private GameObject panelLayer;
    private GameObject topLayer;

    public static Dictionary<PathName, string> pathUrl = new Dictionary<PathName, string>()
    {
        //在此添加地址
        {PathName.main, "Prefab/UI/MainPlane"},
        {PathName.cardDetail,"Prefab/UI/CardDetailPanel"},
        {PathName.thinkPanel,"Prefab/UI/ThinkPanel"},
        {PathName.savePanel,"Prefab/UI/SavePanel"},
        {PathName.settingPanel,"Prefab/UI/SettingPanel"},
        {PathName.eventTriggerPanel,"Prefab/UI/EventTriggerPanel" },
        {PathName.eventFinishPanel,"Prefab/UI/EventFinishPanel" },
        {PathName.cardContainterPanel,"Prefab/UI/CardContainerPanel" },
        {PathName.tipsLayoutPanel,"Prefab/UI/TipsLayout" },
        {PathName.dialogBoxPanel,"Prefab/UI/DialogBoxPanel" },
        {PathName.eventOptionPanel,"Prefab/UI/EventOptionPanel" },
        {PathName.eventRollPanel,"Prefab/UI/EventRollPanel" },
        {PathName.eventStartBattlePanel,"Prefab/UI/EventStartBattlePanel" },
        {PathName.battlePanel,"Prefab/UI/Battle/BattlePlane"},
        {PathName.battleResultPanel,"Prefab/UI/Battle/BattleResultPanel"},
        {PathName.gameOverPanel,"Prefab/UI/GameOverPanel" },

        //常驻事件地址TieJiangPu
        {PathName.chengTianShan,"Prefab/UI/OftenUI/ChengTianShan" },
        {PathName.tieJiangPu,"Prefab/UI/OftenUI/TieJiangPu" },
        {PathName.shuZhai,"Prefab/UI/OftenUI/ShuZhai" },
        {PathName.yiGuan,"Prefab/UI/OftenUI/YiGuan" },

       
        {PathName.blanceView,"Prefab/UI/Balance/BlanceView"},

    };

    private List<PanelObejct> panelList = new List<PanelObejct>();

    #region 查找循环查找节点
    public static GameObject FindRecursive(string name, GameObject root = null, int maxDepth = 0) {

        if (string.IsNullOrEmpty(name))
        {
            Debug.LogError("查找的对象名称不能为空");
            return null;
        }

        // 如果没有指定根节点，从所有场景根节点开始查找
        if (root == null)
        {
            foreach (var sceneRoot in GetSceneRoots())
            {
                var result = FindInChildren(sceneRoot, name, maxDepth, 0);
                if (result != null)
                    return result;
            }
            return null;
        }

        // 从指定根节点开始查找
        return FindInChildren(root, name, maxDepth, 0);
    }

    private static List<GameObject> GetSceneRoots()
    {
        List<GameObject> roots = new List<GameObject>();
        foreach (var rootTransform in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            roots.Add(rootTransform);
        }
        return roots;
    }

    private static  GameObject FindInChildren(GameObject parent, string name, int maxDepth, int currentDepth)
    {
        // 检查深度限制
        if (maxDepth > 0 && currentDepth > maxDepth)
            return null;

        // 检查当前节点
        if (parent.name == name)
            return parent;

        // 递归检查子节点
        foreach (UnityEngine.Transform child in parent.transform)
        {
            var result = FindInChildren(child.gameObject, name, maxDepth, currentDepth + 1);
            if (result != null)
                return result;
        }

        return null;
    }

    #endregion
    // 获取当前鼠标悬停的UI物体
    public static GameObject GetHoveredUIObject()
    {
        // 获取EventSystem实例
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
        {
            Debug.LogWarning("没有找到EventSystem！");
            return null;
        }

        // 获取当前指针数据
        PointerEventData pointerData = new PointerEventData(eventSystem)
        {
            position = Input.mousePosition
        };

        // 射线检测结果列表
        var results = new System.Collections.Generic.List<RaycastResult>();

        // 执行射线检测
        eventSystem.RaycastAll(pointerData, results);

        // 返回第一个命中的UI物体（最上层）
        if (results.Count > 0)
        {
            return results[0].gameObject;
        }

        return null;
    }

    //获取鼠标在画布上的位置
    public Vector2 GetMousePosition()
    {
        // 获取鼠标在画布上的坐标
        Vector2 mousePosition;
        //获取位置信息
        Canvas canvas = GetUICanvas();
        RectTransform rectTransform = canvas.GetComponent<RectTransform>();

        // 方法1：使用当前画布的RectTransform
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, // 目标RectTransform
            Input.mousePosition, // 屏幕坐标
            canvas.worldCamera, // 渲染相机
            out mousePosition // 输出的局部坐标
        );
        return mousePosition;
    }
    public static void DestroyAllChildren(UnityEngine.Transform transform)
    {
        foreach (UnityEngine.Transform child in transform)
        {
            Object.Destroy(child.gameObject);
        }
    }
    public static void HideAllChildren(UnityEngine.Transform transform)
    {
        foreach (UnityEngine.Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }

    public void ShowTips(string text) {
        EventCenter.Instance.EventTrigger<string>(EventConfig.SHOWTIPSPANEL, text);
    }

    public void ShowDiffrentEventFinishPanel(SideEventMoudle data)
    {
        int type = data.type;
        switch (type) {
            case 1:
                ShowPanel(PathName.eventFinishPanel, UILayer.top, data);
                break;
            case 2:
                ShowPanel(PathName.eventOptionPanel, UILayer.top, data);
                break;
            case 3:
                ShowPanel(PathName.eventRollPanel, UILayer.top, data);
                break;
            case 5:
                ShowPanel(PathName.eventStartBattlePanel, UILayer.panel, data);
                break;
        }
    }
    /// <summary>
    /// 初始化Canvas适配设置（针对2D场景优化）
    /// </summary>
    public void Init()
    {
        GameObject uiCanvasObj = FindRecursive("Canvas");
        _uiCanvas = uiCanvasObj.GetComponent<Canvas>();
        panelLayer = FindRecursive("PanelLayer", uiCanvasObj);
        topLayer = FindRecursive("TopLayer", uiCanvasObj);
        hideLayer = FindRecursive ("HideLayer", uiCanvasObj);
    }

    public Canvas GetUICanvas() {
        return _uiCanvas;
    }

    private GameObject getParentNode(UILayer uILayer) {
        GameObject outData = null;
        switch (uILayer) {
            case UILayer.panel:
                outData = panelLayer;
                break;
            case UILayer.top:
                outData = topLayer;
                break;
            case UILayer.hide:
                outData = hideLayer;
                break;
        }

        return outData;
    }

    public void ShowPanel<T>(PathName name, UILayer uILayer = UILayer.panel, T data = default) {
        PanelObejct panelObejct = GetPanelObejct(name);

        if (GetPanelObejct(name) != null)
        {
            if (data != null) panelObejct.panel.GetComponent<UIBase>().SetData<T>(data);
            return;
        }
        GameObject panelprefab = Resources.Load<GameObject>(pathUrl[name]);
        GameObject parentNode = getParentNode(uILayer);
        GameObject panel = Object.Instantiate(panelprefab, parentNode.transform);
        PanelObejct panelData = new PanelObejct();
        panelData.panel = panel;
        panelData.name = name;
        
        panelList.Add(panelData);

       if(data!=null) panel.GetComponent<UIBase>().SetData<T>(data);
        
    }
    public void ShowPanel(PathName name, UILayer uILayer = UILayer.panel)
    {
        PanelObejct panelObejct = GetPanelObejct(name);
        GameObject panelprefab = Resources.Load<GameObject>(pathUrl[name]);
        GameObject parentNode = getParentNode(uILayer);
        GameObject panel = Object.Instantiate(panelprefab, parentNode.transform);
        PanelObejct panelData = new PanelObejct();
        panelData.panel = panel;
        panelData.name = name;

        panelList.Add(panelData);
    }

    public PanelObejct GetPanelObejct(PathName name) 
    {
       return panelList.Find(p => p.name == name);
    }

    public void ClosePanel(PathName name) {
        PanelObejct obj = GetPanelObejct(name);
      
        if (obj != null)
        {
             panelList.Remove(obj);
             Object.Destroy(obj.panel);
        }
    }
    public void CloseAllPanel()
    {
        Debug.Log("当前窗口数量" + panelList.Count);
        while (panelList.Count > 0)
        {
            //Debug.Log(panelList[0].name);
            ClosePanel(panelList[0].name);
        }
    }
}