using BehaviourTree;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;
public enum EventType
{
    NotTriggered,
    WillTrigger,
    Triggering
}
public class StoryEventMoudle
{
    public bool isTrigger = false;

    public int id;
    public string tile;
    public string storyLocateImage = "";
    public string info;
    public string hint;
    public int locateId = 0;
    public int lifeTime;
    public int countDown = 0;
    public bool isNewTrigger = false;

    public EventType eventType = EventType.NotTriggered;
    public DayOrNight triggerTime = DayOrNight.dayTime;
    public bool isForcedEvent = false;
    public List<CardMoudle> lockCards = new List<CardMoudle>();
    public Dictionary<int,CardSlotMoudle> cardSlots = new Dictionary<int,CardSlotMoudle>();
    public List<int> mustCardSlot = new List<int>();

    public JArray behaviourList;
    public Dictionary<string,int> AttrDic = new Dictionary<string,int>();

    public StoryEventMoudle(int storyEventID) { 
        
        var config = ConfigManager.Instance.GetJsonByID("StoryEvent", storyEventID);
        if(config == null)
        {
            Debug.Log("找不到事件");

            return;
        }
        //.....
        cardSlots = new Dictionary<int, CardSlotMoudle>();
        id = (int)config["id"];
        tile = (string)config["tile"];
        storyLocateImage = (string)config["storyLocateImage"];
        info = (string)config["info"];
        hint = (string)config["hint"];
        info = string.Format(info, GameMoudle.Instance.YourName);

        lifeTime = (int)config["lifeTime"];
        countDown = (int)config["countDown"];
        isForcedEvent = (bool)config["isForcedEvent"];
        #region 属性赋值
        for (int i = 0; i < GameMoudle.AttrMes.Count; i++)
        {
            AttrDic.Add(GameMoudle.AttrMes[i], (int)config[GameMoudle.AttrMes[i]]);
        }
        #endregion
        behaviourList = (JArray)config["behaviourList"];

        //卡槽赋值
        foreach (int slotID in (JArray)config["cardSlot"])
        {
            cardSlots[slotID] = new CardSlotMoudle(slotID);
        }
        foreach(int mustSlotId in (JArray)config["mustCardSlot"])
        {
            mustCardSlot.Add(mustSlotId);
        }

        //固定卡牌赋值和检测
        foreach (int lockCardId in (JArray)config["lockCards"])
        {
            CardMoudle lockCard = GameMoudle.Instance.GetCardMoudle(lockCardId);
            if(lockCard != null)
            {
                lockCards.Add(lockCard);
                lockCard.isShowHand = false;
                EventCenter.Instance.EventTrigger(EventConfig.REFRESHONECARD, lockCard.uuid);
            }
            else
            {
                lockCard = new CardMoudle(lockCardId);
                lockCards.Add(lockCard);
            }
        }

        //检测是否是新触发的事件
        if (GameMoudle.Instance.oldStory.TryGetValue(id, out bool value))
        {
            isNewTrigger = false;
        }
        else
        {
            GameMoudle.Instance.oldStory.Add(id, true);
            isNewTrigger = true;
        }
    }
    public StoryEventMoudle() { }
    //todo 后续行为 
    //是否是下回合触发
    #region yingshebiaopanduan
    public bool AlwaysTure()
    {
        return true;
    }
    #endregion
    
    #region xingweishujieguo
    public void AddSideStory(long sideStoryID)
    {
        //Debug.Log("sideStoryID" + sideStoryID);

        List<string> cardsUUID = new List<string>() { };
        foreach(var slot in cardSlots)
        {
            cardsUUID.Add(slot.Value.cardUUID);
        }
        if (countDown < 0)
        {
            GameMoudle.Instance.AddSideStoryNow(sideStoryID, cardsUUID);
        }
        else
        {
            GameMoudle.Instance.AddSideStory(sideStoryID, cardsUUID);
        }
    }
    public void AddSideStoryNow(long sideStoryID)
    {
        Debug.Log("立刻触发事件结算" + sideStoryID);
        List<string> cardsUUID = new List<string>() { };
        foreach (var slot in cardSlots)
        {
            cardsUUID.Add(slot.Value.cardUUID);
        }

        GameMoudle.Instance.AddSideStoryNow(sideStoryID, cardsUUID);
    }
    public void ShowTips(string text)
    {
        UIManager.Instance.ShowTips(text);
    }
    #endregion

    public void DealBehaviourList() {
        Until.DealBehaviourList(behaviourList, this);
    }
    public void NextRound()
    {
        lifeTime--;
        //如果事件未触发且超时，则销毁事件 
        if (lifeTime <= 0 && eventType == EventType.NotTriggered && isForcedEvent == false)
        {
            GameMoudle.Instance.RemoveLocate(locateId);

        }
        //事件从即将触发转换为触发
        else if ((lifeTime >= 0 && eventType == EventType.WillTrigger) || (lifeTime <= 0 && isForcedEvent == true))
        {
            lifeTime = int.MaxValue;
            eventType = EventType.Triggering;

            DoingEvent();
        } //事件触发中，计算事件倒计时和触发结果
        else if (eventType == EventType.Triggering)
        {
            DoingEvent();
        }

        //Debug.Log("当前状态state = " + state ); 
        //Debug.Log("当前lifeTime = " + lifeTime );
    }

    public void DoingEvent()
    {
        if (isTrigger == true) return;

        countDown--;
        if (countDown <= 0)
        {
            DealBehaviourList();
            isTrigger = true;
        }
    }

    public int GetStoryAttr(string attrName)
    {
        int value = AttrDic[attrName];
        return value;
    }

}
