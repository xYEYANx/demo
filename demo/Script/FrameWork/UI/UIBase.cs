using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// <summary>
/// UI界面基类（所有主界面需继承此类）
/// 封装界面显示/隐藏、动画、事件绑定等基础功能
/// </summary>
public  class UIBase : MonoBehaviour
{
    public virtual void SetData<T>(T data) 
    { 

    }
    public virtual void SetData()
    {

    }
}