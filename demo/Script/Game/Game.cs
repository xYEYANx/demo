using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("加载了场景");
        UIManager.Instance.Init();
        //BalanceMoudle.Instance.Init();
        InitScence();
        // 锁定帧率
        //Application.targetFrameRate = 60;
    }
    private void InitScence()
    {
        UIManager.Instance.ShowPanel(PathName.main);
        UIManager.Instance.ShowPanel(PathName.cardContainterPanel,UILayer.top);
        UIManager.Instance.ShowPanel(PathName.tipsLayoutPanel, UILayer.top);
        UIManager.Instance.ShowPanel(PathName.dialogBoxPanel, UILayer.top);
        Debug.Log("加载了UI");
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHLOCATE);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        StartCoroutine(StartFirstEvent());
    }
    private void Update()
    {
        GameMoudle.Instance.gameTime += Time.deltaTime;
    }
    public IEnumerator StartFirstEvent()
    {
        yield return new WaitForSeconds(0.5f);
        GameMoudle.Instance.DoNextAction();
    }

}
