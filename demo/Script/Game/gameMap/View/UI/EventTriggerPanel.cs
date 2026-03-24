using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EventTriggerPanel : UIBase//, IPointerExitHandler, IPointerMoveHandler
{
    public TextMeshProUGUI textTitle;
    public TextMeshProUGUI textContent;
    public TextMeshProUGUI textHint;
    public TextMeshProUGUI textCountDown;
    public TextMeshProUGUI textSuccessRate;

    public Image storyLocateImage;
    public GameObject storyPropertyLayout;
    public GameObject playerPropertyLayout;
    public GameObject halvingLine;
    public Transform cardSlotLayout;
    public GameObject cannotClickShade;
    public GameObject doingEventShade;
    public GameObject cardPrefab;

    public GameObject[] cardSlotList;
    public GameObject[] lockCardList;

    private StoryEventMoudle story;

    private void Start()
    {
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, CheckMustCardSlot);
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshPlayerWindow);
    }
    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, CheckMustCardSlot);
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshPlayerWindow);
    }
    public override void SetData<T>(T data)
    {
        story = data as StoryEventMoudle;
        SetEventTriggerPanel();
    }

    public void SetEventTriggerPanel()
    {
        ////设置故事属性
        //for (int i=0;i<GameMoudle.AttrMes.Count;i++)
        //{
        //    string key = GameMoudle.AttrMes[i];
        //    int attrValue = story.GetStoryAttr(GameMoudle.AttrMes[i]);
        //    GameObject property = UIManager.FindRecursive("property" + i, storyPropertyLayout);
        //    property.SetActive(true);
        //    UIManager.FindRecursive("name", property).GetComponent<TextMeshProUGUI>().text = GameMoudle.AttrMesLang[i]; 
        //    UIManager.FindRecursive("number", property).GetComponent<TextMeshProUGUI>().text = attrValue.ToString();

        //    if(attrValue <= 0)
        //    {
        //        property.SetActive(false);
        //    }
        //}
        //设置背景
        storyLocateImage.sprite = Resources.Load<Sprite>(story.storyLocateImage);
        if(GameMoudle.Instance.dayOrNight == DayOrNight.dayTime)
        {
            storyLocateImage.color = Color.white;
        }

            //设置文本信息
            textTitle.text = story.tile;
        textContent.text = story.info;
        if(story.hint != "nan")
        {
            textHint.text = story.hint;
            halvingLine.SetActive(true);
            textHint.gameObject.SetActive(true);
        }
        else
        {
            textHint.text = "";
            halvingLine.SetActive(false);
            textHint.gameObject.SetActive(false);
        }
        if (story.triggerTime == DayOrNight.dayTime)
        {
            textCountDown.text = "执行时间" + story.countDown.ToString() + "天    " + "事件会在最后一天入夜时结算";
        }
        else
        {
            textCountDown.text = "执行时间" + story.countDown.ToString() + "天    " + "事件会在最后一天结束时结算";
        }

        //设置遮罩信息
        if (story.eventType == EventType.Triggering)
        {
            doingEventShade.SetActive(true);
        }
        else
        {
            doingEventShade.SetActive(false);
        }

        //设置卡槽信息
        RefreshLockCard();
        RefreshSlot();
        RefreshPlayerWindow();
    }
    public void RefreshLockCard()
    {
        for (int i = 0; i < lockCardList.Length; i++)
        {
            lockCardList[i].SetActive(false);
        }
        int j = 0;
        foreach (var V in story.lockCards)
        {
            GameObject lockCard = lockCardList[j];
            j++;

            lockCard.SetActive(true);

            GameObject cardPanel = Instantiate(cardPrefab, lockCard.transform);
            cardPanel.transform.SetAsFirstSibling();
            cardPanel.GetComponent<Card>().Refresh(V);
            cardPanel.GetComponent<Card>().CloseLifeTime();
            (cardPanel.transform as RectTransform).anchoredPosition = new Vector2(59.8f, -97.3f);
            
        }
    }

    public void RefreshSlot() {
        
        for(int i=0;i<cardSlotList.Length;i++)
        {
            cardSlotList[i].SetActive(false);
        }

        int slot = 0;
        foreach (var V in story.cardSlots)
        {
            CardSlot cardSlot = cardSlotList[slot].GetComponent<CardSlot>();
            slot++;

            cardSlot.SetCardSlot(V.Value.slotUUID);
            cardSlot.gameObject.SetActive(true);
            cardSlot.RefreshCardSlot();
            cardSlot.slotTypeImage.color = Color.black;
            foreach (int mustSlotId in story.mustCardSlot)
            {
                if(mustSlotId == cardSlot.cardSlotMoudle.id)
                    cardSlot.slotTypeImage.color = Color.red;
            }
        }

        CheckMustCardSlot();
    }

    #region 信号触发方法
    //检测必要卡槽是否放置卡牌，不放置则无法点击
    public void CheckMustCardSlot()
    {
        //cardUUID参数未使用
        cannotClickShade.SetActive(false);
        for (int i=0;i<story.mustCardSlot.Count;i++)
        {
            if (story.cardSlots[story.mustCardSlot[i]].cardUUID == "")
            {
                cannotClickShade.SetActive(true);
            }
        }
    }

    //刷新玩家属性和计算成功率
    public void RefreshPlayerWindow()
    {
        //获取卡牌属性
        List<CardMoudle> slotCardsMoudle = new List<CardMoudle>();
        List<string> slotCardsUUID = new List<string>();
        foreach(var cardSlot in story.cardSlots) 
        {
            CardMoudle slotCard = GameMoudle.Instance.GetCardMoudleByUUID(cardSlot.Value.cardUUID);
            if (slotCard != null)
            {
                slotCardsUUID.Add(slotCard.uuid);
                slotCardsMoudle.Add(slotCard);
            }
        }
        //设置人物属性
        int effectiveAttr = 0;//有效属性
        int needAttr = 0;//需要的属性
        for (int i = 0; i < GameMoudle.AttrMes.Count; i++)
        {
            string key = GameMoudle.AttrMes[i];
            int storyAttrValue = story.GetStoryAttr(key);
            int playerAttrValue = 0;
            if (storyAttrValue != 0)
            {
                for (int j = 0; j < slotCardsMoudle.Count; j++)
                {
                    playerAttrValue += slotCardsMoudle[j].GetAttrValue(GameMoudle.AttrMes[i]) * slotCardsMoudle[j].stackSize;
                }
            }

            GameObject property = UIManager.FindRecursive("property" + i, playerPropertyLayout);
            property.SetActive(true);
            UIManager.FindRecursive("name", property).GetComponent<TextMeshProUGUI>().text = GameMoudle.AttrMesLang[i];
            UIManager.FindRecursive("number", property).GetComponent<TextMeshProUGUI>().text = playerAttrValue.ToString();

            if (storyAttrValue <= 0)
            {
                property.SetActive(false);
            }
            else
            {
                effectiveAttr += playerAttrValue;
                needAttr += storyAttrValue;
            }
        }
        //计算万能属性
        if (story.AttrDic["allPowerful"] == 0)
        for (int j = 0; j < slotCardsMoudle.Count; j++)
        {
            effectiveAttr += slotCardsMoudle[j].GetAttrValue("allPowerful") * slotCardsMoudle[j].stackSize;
        }

        //设置概率条
        int rate = GameMoudle.Instance.CheckSuccessRate(effectiveAttr, needAttr,slotCardsUUID);
        //Debug.Log("当前概率条值为" + successRateSlider.value + " " + effectiveAttr + " "+needAttr);
        textSuccessRate.text = rate.ToString() + "%\n成功率";

    }
    #endregion

    public void ReturnCard()
    {
        foreach (var V in story.cardSlots)
        {
            if (V.Value.cardUUID != "")
            {
                GameMoudle.Instance.BackCardInHand(V.Value.cardUUID);
            }
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }

    #region 固定卡牌点击
    public void LockCardClick1()
    {
        if(story.lockCards.Count >= 1)
        {
            //播放音效
            SoundManager.instance.PlayButtonClick("NormalClick");

            UIManager.Instance.ShowPanel(PathName.cardDetail, UILayer.panel, story.lockCards[0]);
        }
    }
    public void LockCardClick2()
    {
        if (story.lockCards.Count >= 2)
        {
            //播放音效
            SoundManager.instance.PlayButtonClick("NormalClick");

            UIManager.Instance.ShowPanel(PathName.cardDetail, UILayer.panel, story.lockCards[1]);
        }
    }
    public void LockCardClick3()
    {
        if (story.lockCards.Count >= 3)
        {
            //播放音效
            SoundManager.instance.PlayButtonClick("NormalClick");

            UIManager.Instance.ShowPanel(PathName.cardDetail, UILayer.panel, story.lockCards[2]);
        }
    }
    public void LockCardClick4()
    {
        if (story.lockCards.Count >= 4)
        {
            //播放音效
            SoundManager.instance.PlayButtonClick("NormalClick");

            UIManager.Instance.ShowPanel(PathName.cardDetail, UILayer.panel, story.lockCards[3]);
        }
    }
    #endregion

    public void OnCancelClick()
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("EventTriggerPanelButtonClick");

        //事件回归未触发态，归还卡牌，关闭窗口
        if (story.eventType != EventType.Triggering)
        {
            story.eventType = EventType.NotTriggered;
            ReturnCard();
        }
        UIManager.Instance.ClosePanel(PathName.eventTriggerPanel);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHLOCATE);
    }
    public void OnConfirmClick()
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("EventTriggerPanelButtonClick");

        //事件转为即将触发态，关闭窗口
        if (story.countDown == 0)
        {
            story.DoingEvent();
        }
        else if(story.eventType == EventType.NotTriggered)
        {
            story.eventType = EventType.WillTrigger;
        }
        UIManager.Instance.ClosePanel(PathName.eventTriggerPanel);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHLOCATE);
    }
}
