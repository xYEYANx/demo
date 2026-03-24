using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour
{
    // Start is called before the first frame update
    public RectTransform story;
    public TextMeshProUGUI dayUI;
    public Image backGroundImage;
    public Image waterImage;
    public Sprite dayTimeBG;
    public Sprite nightTimeBG;
    public Sprite dayBGwater;
    public Sprite nightBGwater;
    public TextMeshProUGUI nextRoundButtonText;
    public GameObject nextDayAnim;
    private Canvas Canvas;

    public GameObject locatePrefab;


    [Header("全局属性")]
    public TextMeshProUGUI renlunText;
    public Image renlunSlider;
    public TextMeshProUGUI quanshiText;
    public Image quanshiSlider;
    public TextMeshProUGUI guqiText;
    public Image guiqiSlider;
    public TextMeshProUGUI minxinText;
    public Image minxinSlider;

    [Header("常驻事件物体")]
    public GameObject TieJiangPu_item;
    public GameObject YiGuan_item;
    public GameObject ShuZhai_item;

    //临时数据
    public GameObject testCard;
    private List<string> lunarCalendar = new List<string>
{
    "三月十四", "三月十五", "三月十六", "三月十七", "三月十八",
    "三月十九", "三月二十", "三月廿一", "三月廿二", "三月廿三",
    "三月廿四", "三月廿五", "三月廿六", "三月廿七", "三月廿八",
    "三月廿九", "四月初一", "四月初二", "四月初三", "四月初四",
    "四月初五", "四月初六", "四月初七", "四月初八", "四月初九",
    "四月初十", "四月十一", "四月十二", "四月十三", "四月十四",
    "四月十五", "四月十六", "四月十七"
};
    private void Awake()
    {
        EventCenter.Instance.AddEventListener(EventConfig.SIDEEVENTDOWN, NewDay);
        EventCenter.Instance.AddEventListener(EventConfig.REFRESHLOCATE, RefreshLocate);
        EventCenter.Instance.AddEventListener(EventConfig.REFRESHLOCATE, RefreshBalanceView);
        EventCenter.Instance.AddEventListener(EventConfig.REFRESHBALANCEATTR, RefreshBalanceView);
        EventCenter.Instance.AddEventListener<int>(EventConfig.OPENOFTENEVENT,OpenOftenEvent);

        Canvas = UIManager.Instance.GetUICanvas();
    }
    void Start()
    {
        RefreshBalanceView();
        SoundManager.instance.PlayBGM("BGM_Day");
    }

    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener(EventConfig.SIDEEVENTDOWN, NewDay);
        EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHLOCATE, RefreshLocate);
        EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHLOCATE, RefreshBalanceView);
        EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHBALANCEATTR, RefreshBalanceView);
        EventCenter.Instance.RemoveEventListener<int>(EventConfig.OPENOFTENEVENT, OpenOftenEvent);
    }
    public void onClickNextButton()
    {
        //播放点击音效
        SoundManager.instance.PlayButtonClick("NormalClick");
        //播放动画并执行逻辑
        StartCoroutine(StartNextAnim());

        
    }

    public void OnClickThinkButton()
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("NormalClick");
        //展示界面
        UIManager.Instance.ShowPanel(PathName.thinkPanel);
    }

    //设置按钮
    public void SettingButton()
    {
        UIManager.Instance.ShowPanel(PathName.settingPanel,UILayer.panel);
    }
    public void CloseSettingButton()
    {
        UIManager.Instance.ClosePanel(PathName.settingPanel);
    }

    //设置界面按钮
    public void ManagerSave()
    {
        //settingPanel.SetActive(false);
        UIManager.Instance.ShowPanel(PathName.savePanel,UILayer.panel);
    }
    //返回主界面
    public void ReturnEnterScence()
    {
        //settingPanel.SetActive(false);
        SoundManager.instance.PlayBGM("BGM_Next");
        UIManager.Instance.CloseAllPanel();
        ObjectPool.Instance.ClearObjectPool();
        SceneManager.LoadScene("Start");
    }

    #region 常驻事件触发
    public void ChengTianShanBattle()
    {
        SoundManager.instance.PlayButtonClick("MapItemClick");
        UIManager.Instance.ShowPanel(PathName.chengTianShan, UILayer.panel);
    }
    public void TeJiangPu()
    {
        SoundManager.instance.PlayButtonClick("MapItemClick");
        UIManager.Instance.ShowPanel(PathName.tieJiangPu, UILayer.panel);
    }
    public void ShuZhai()
    {
        SoundManager.instance.PlayButtonClick("MapItemClick");
        UIManager.Instance.ShowPanel(PathName.shuZhai, UILayer.panel);
    }
    public void YiGuan()
    {
        SoundManager.instance.PlayButtonClick("MapItemClick");
        UIManager.Instance.ShowPanel(PathName.yiGuan, UILayer.panel);
    }

    public void OpenOftenEvent(int number)
    {
        if(number == 1)
        {
            GameMoudle.Instance.oftenStory["TieJiangPu"] = true;
            TieJiangPu_item.SetActive(true);
        }
        if(number == 2)
        {
            GameMoudle.Instance.oftenStory["YiGuan"] = true;
            YiGuan_item.SetActive(true);
        }
    }
    #endregion

    void RefreshLocate()
    {
        PushToObjectPool(story);
        List<LocateMoudle> locates = GameMoudle.Instance.locates;

        //UnityEngine.Debug.Log("loacte:"+locates.Count);
        int day = GameMoudle.Instance.dayTime % 33;
        if (GameMoudle.Instance.dayOrNight == DayOrNight.dayTime)
        {
            backGroundImage.sprite = dayTimeBG;
            waterImage.sprite = dayBGwater;
            nextRoundButtonText.text = "入夜";
            dayUI.text = lunarCalendar[day] + "\n日间";
        }
        else
        {
            backGroundImage.sprite = nightTimeBG;
            waterImage.sprite = nightBGwater;
            nextRoundButtonText.text = "下一天";
            dayUI.text = lunarCalendar[day] + "\n夜间";
        }
        foreach (LocateMoudle locate in locates)
        {
            if (locate.triggerTime == GameMoudle.Instance.dayOrNight || locate.triggerTime == DayOrNight.allTime)
            {
                GameObject mapItemPanel = ObjectPool.Instance.GetInstantiate(locatePrefab, story);
                mapItemPanel.GetComponent<MapItem>().Refresh(locate.id);
            }
        }

        //检测并刷新常驻事件
        foreach(var oftenMapItem in GameMoudle.Instance.oftenStory)
        {
            switch(oftenMapItem.Key)
            {
                case "TieJiangPu":
                    if(oftenMapItem.Value)
                        TieJiangPu_item.SetActive(true);
                    else
                        TieJiangPu_item.SetActive(false);
                    break;
                case "YiGuan":
                    if (oftenMapItem.Value)
                        YiGuan_item.SetActive(true);
                    else
                        YiGuan_item.SetActive(false);
                    break ;
                default:
                    break;
            }
        }
    }


    void RefreshBalanceView()
    {
        renlunText.text = "人伦 " + GameMoudle.Instance.balanceAttrList[0];
        renlunSlider.fillAmount = GameMoudle.Instance.balanceAttrList[0] / GameMoudle.Instance.renlunMax;

        quanshiText.text = "权势 " + GameMoudle.Instance.balanceAttrList[1];
        quanshiSlider.fillAmount = GameMoudle.Instance.balanceAttrList[1] / GameMoudle.Instance.quanshiMax;

        guqiText.text = "鬼气 " + GameMoudle.Instance.balanceAttrList[2];
        guiqiSlider.fillAmount = GameMoudle.Instance.balanceAttrList[2] / GameMoudle.Instance.guiqiMax;

        minxinText.text = "民心 " + GameMoudle.Instance.balanceAttrList[3];
        minxinSlider.fillAmount = GameMoudle.Instance.balanceAttrList[3] / GameMoudle.Instance.minxinMax;
    }
    void PushToObjectPool(Transform _transform)
    {
        MapItem[] objects = _transform.GetComponentsInChildren<MapItem>();
        for (int i = 0; i < objects.Length; i++)
        {
            ObjectPool.Instance.PushDestroy(objects[i].gameObject);
        }
    }

    //同步动画延时
    private IEnumerator StartNextAnim()
    {
        nextDayAnim.GetComponent<Animation>().Play("NextDay");
        //SoundManager.instance.PlayBGM("BGM_Next");

        yield return new WaitForSeconds(2f);
        NextDayLogic();
    }
    private void NextDayLogic()
    {
        if (GameMoudle.Instance.dayOrNight == DayOrNight.dayTime)
        {
            GameMoudle.Instance.dayOrNight = DayOrNight.nightTime;
        }
        else
        {
            GameMoudle.Instance.dayOrNight = DayOrNight.dayTime;
        }
        GameMoudle.Instance.GotoNextRound();
    }
    private void NewDay()
    {
        nextDayAnim.GetComponent<Animation>().Play("NewDay");
        if (GameMoudle.Instance.dayOrNight == DayOrNight.dayTime)
        {
            SoundManager.instance.PlayBGM("BGM_Day");
        }
        else
        {
            SoundManager.instance.PlayBGM("BGM_Night");
        }
    }
}
