using BehaviourTree;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;


public enum RollResult
{
    bigSuccess,
    success,
    littleSuccess,
    fail
}
public class SideEventOption
{
    public int id;
    public string text;
    public JArray result;
}
public class SideEventMoudle
{
    public int id;
    public string tile;
    public int relevantStoryId;
    public string storyName;
    public int type;
    public string info;
    public int countDown;

    public bool isDeal = false;
    public Dictionary<int, CardSlotMoudle> cardSlots = new Dictionary<int, CardSlotMoudle>();
    public List<string> cardsUUID = new List<string>();
    public JArray behaviourList;
    #region 分支参数
    public List<SideEventOption> optionsList= new List<SideEventOption>();
    public RollResult rollResult = RollResult.success;
    public int rate;//成功率
    public int roolNumber;//rool点结果
    public int winSideStoryId = 0;
    public int failSideStoryId = 0;
    #endregion
    public SideEventMoudle(int SideEventID,List<string> _cardsUUID) { 
        JObject config = ConfigManager.Instance.GetJsonByID("SideEvent", SideEventID);
        id = (int)config["id"];
        tile = (string)config["tile"];
        relevantStoryId = (int)config["relevantStoryId"];
        storyName = (string)config["storyName"];
        type = (int)config["type"];
        info = (string)config["info"];

        List<string> cardsName = new List<string>();
        for(int i = 0; i < _cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(_cardsUUID[i]);
            if(cardMoudle != null)
            {
                cardsName.Add(cardMoudle.name);
                //Debug.Log("触发了："+ cardMoudle.name);
            }
            else
            {
                cardsName.Add("|未找到卡牌|");
            }
        }
        while(cardsName.Count < 4)
        {
            cardsName.Add("|未找到卡牌|");
        }
        //Debug.Log("当前cardsName数量未" + cardsName[0] + cardsName[1] + cardsName[2] + cardsName[3]);
        info = string.Format(info, GameMoudle.Instance.YourName, cardsName[0], cardsName[1], cardsName[2], cardsName[3]);
        


        countDown = (int)config["countDown"];
        foreach (int slotID in (JArray)config["cardSlot"])
        {
            cardSlots[slotID] = new CardSlotMoudle(slotID);
        }
        behaviourList = (JArray)config["behaviourList"];

        foreach (JObject option in config["options"]) { 
            SideEventOption optionData= new SideEventOption();
            optionData.id = (int)option["id"];
            optionData.text = (string)option["text"];
            optionData.result = (JArray)option["result"];
            optionsList.Add(optionData);

        }
        cardsUUID = _cardsUUID;
        string str = "";
        string str2 = "";
        for(int i = 0;i<cardsUUID.Count;i++)
        {
            str = str + "||" + cardsUUID[i];
        }
        for (int i = 0; i < _cardsUUID.Count; i++)
        {
            str2 = str2 + "||" + cardsUUID[i];
        }
        Debug.Log( id+"新建了一个sideEvent" + str + "\n" + str2);
    }
    public SideEventMoudle() { }

    #region 行为树判断
    public bool AlwaysTure (){
        Debug.Log("AlwaysTure");

        return true; 
    }
    public bool CheckCardID(long cardId,long bol)
    {
        Debug.Log("当前卡槽数量为" + cardsUUID.Count);
        bool result = false;
        if (bol == 0)
        {
            result = false;
        }
        else if (bol == 1)
        {
            result = true;
        }
        for (int i = 0;i<cardsUUID.Count;i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if(cardMoudle!=null)
            if(cardMoudle.id == cardId)
            {
                return result;
            }
        }
        return !result;
    }
    public bool CheckCardType(long _cardType, long bol)
    {
        bool result = false;
        if (bol == 0)
        {
            result = false;
        }
        else if (bol == 1)
        {
            result = true;
        }
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if (cardMoudle != null)
            {
                Debug.Log("当前卡名称：" +i+ cardMoudle.name + "当前卡类型：" +cardMoudle.type + "需要卡类型 :"+_cardType);
                if ((int)cardMoudle.type == (int)_cardType)
                {
                    Debug.Log("当前种类为" + _cardType + "\n " + result);
                    return result;
                }
            }
        }
        return !result;
    }
    public bool CheckCardTags(long tagId,long bol)
    {
        bool result = false;
        if (bol == 0)
        {
            result = false;
        }
        else if (bol == 1)
        {
            result = true;
        }
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if (cardMoudle != null)
            {
                for (int j = 0;j< cardMoudle.tags.Count; j++)
                {
                    if (cardMoudle.tags[j].id == (int)tagId)
                    {
                        return result;
                    }
                    Debug.Log("当前卡名称：" + i + cardMoudle.name + "当前卡标签：" + cardMoudle.tags[j].name);
                }
            }
        }
        return !result ;
    }
    public bool CheckCardSlot(long slot1,long slot2, long slot3,long slot4)
    {
        List<long> slotList = new List<long>();
        slotList.Add(slot1);
        slotList.Add(slot2);
        slotList.Add(slot3);
        slotList.Add(slot4);
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if (cardMoudle == null && slotList[i] > 0)
            {
                return false;
            }
            if (cardMoudle != null && slotList[i] < 0)
            {
                return false ;
            }
        }
        return true;
    }
    #endregion

    #region 行为树行为
    public void ShowTips(string text)
    {
        UIManager.Instance.ShowTips(text);
    }
    public void ShowKillCardAnim(long cardId)
    {
        List<int> killCardId = new List<int>() {(int)cardId };
        List<int> killCardNumber = new List<int>() {1};
        AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.RemoveCardMod, cardsUUID, killCardId, "", killCardNumber);
        EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
    }
    #region 地点行为
    public void AddLocate(long locateId)
    {
        GameMoudle.Instance.AddLocateByID(locateId);
    }
    public void AddLocateEventFewDaysLater(long locateId,long day)
    {
        //ReadyLocateEventsMoudle.Instance.AddLocateEventFewDaysLater((int)locateId,(int)day);
        GameMoudle.Instance.readyMoudle.AddLocateEventFewDaysLater((int)locateId, (int)day);
    }
    public void AddSideEventFewDaysLater(long sideEventId,long day)
    {
        GameMoudle.Instance.readyMoudle.AddSideEventFewDaysLater((int)sideEventId, (int)day);
    }
    public void ChangeLocateStory(long locateId,long storyId) {
        Debug.Log("新老地点"+ locateId + " " + storyId); 
        GameMoudle.Instance.ChangeLocateStory((int)locateId,(int)storyId);
    }
    public void RemoveLocate(long locateId) {
        Debug.Log("移除地点：" + locateId);
        GameMoudle.Instance.RemoveLocate((int)locateId);
    }
    #endregion
    #region 卡牌行为
    private void ReturnLockCard()
    {
        StoryEventMoudle story = GameMoudle.Instance.GetStoryEventMoudle(relevantStoryId);
        if (story == null)
        {
            Debug.Log("无法查到关联故事");
            return;
        }
        else
        {
            foreach(var lockCard in story.lockCards)
            {
                lockCard.isShowHand = true;
            }
        }
    }
    public void ReturnHandCardByType(long type)
    {
        for (int i=0;i<cardsUUID.Count;i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if(cardMoudle != null)
            {
                if((int)cardMoudle.type == type)
                {
                    GameMoudle.Instance.BackCardInHand(cardMoudle.uuid);
                }
                else
                {
                    GameMoudle.Instance.DestroyHandCardByUUID(cardMoudle.uuid);
                }
            }
        }
        ReturnLockCard();
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    public void ReturnHandCardByCardSlot(long slot1,long slot2,long slot3,long slot4)
    {
        //Debug.Log("当前卡牌槽数伪："+ cardsUUID.Count);
        //Debug.Log("当前cardsName数量未1" + cardsUUID[0] + "|| 2"+cardsUUID[1] +"   ||  3" + cardsUUID[2]);
        List<bool> slotsBool = new List<bool>();
        slotsBool.Add((slot1 != 0));
        slotsBool.Add((slot2 != 0));
        slotsBool.Add((slot3 != 0));
        slotsBool.Add((slot4 != 0));
        List<int> destoryCardId = new List<int>();
        List<int> destoryCardNumber = new List<int>();
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if (cardMoudle != null)
            {
                if (slotsBool[i])
                {
                    Debug.Log("返回了卡：" + cardMoudle.name);
                    GameMoudle.Instance.BackCardInHand(cardMoudle.uuid);
                }
                else
                {
                    destoryCardId.Add(cardMoudle.id);//记录被删除的卡牌id
                    destoryCardNumber.Add(cardMoudle.stackSize);//记录被删除卡牌对应的数量
                    GameMoudle.Instance.DestroyHandCardByUUID(cardMoudle.uuid);
                }
            }
        }
        ReturnLockCard();
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    public void AddNewCard(long cardsId)
    {
        GameMoudle.Instance.AddNewCard(cardsId);
        List<int> numberList = new List<int>() { 1 };
        //添加动画
        AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.AddCardMod,cardsUUID,new List<int> {(int)cardsId},"",numberList);
        EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
    }
    public void AddNewMoreCard(long cardsId,long number)
    {
        GameMoudle.Instance.AddMoreCard(cardsId,number);
        List<int> numberList = new List<int>() { (int)number };
        //添加动画
        AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.AddCardMod, cardsUUID, new List<int> { (int)cardsId }, "", numberList);
        EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
    }
    public void KillCard(long cardId)
    {
        CardMoudle killCard = GameMoudle.Instance.GetCardMoudle((int)cardId);
        GameMoudle.Instance.DestroyHandCardByUUID(killCard.uuid);
    }
    #endregion
    #region 常驻事件专属行为
    //酒馆添加人物卡牌
    public void AddHotalPersonCard(long successSideEventId,long failedSideEventId)
    {
        int number = 0;
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if (cardMoudle != null && i == 1)
            {
                number = cardMoudle.stackSize;
            }
        }
        //获取酒馆的人物卡牌列表
        List<Commodity> personConmodityList = GameMoudle.Instance.GetShopCommodity("Hotal");
        int newCardId = 0;
        bool winOrfaile = false;
        for (int i = personConmodityList.Count - 1; i >= 0; i--)
        {
            if(number > personConmodityList[i].price)
            {
                if(i==0 && personConmodityList[i].price == 0)
                {
                    newCardId = personConmodityList[i].cardId;
                    winOrfaile = false;
                }
                int roll = Random.Range(1, 100);
                if(roll > 60)
                {
                    newCardId = personConmodityList[i].cardId;
                    personConmodityList.Remove(personConmodityList[i]);//移除出队列
                    winOrfaile = true;
                    break;
                }
            }
        }
        if (!winOrfaile)
        {
            AddSideStory(failedSideEventId);
            AddNewCard(newCardId);
        }
        else
        {
            AddSideStory(successSideEventId);
            AddNewCard(newCardId);
        }
    }
    //添加特殊buff
    public void AddSpecialBuff(string shopName)
    {
        //获取寺庙的特殊标签列表
        List<Commodity> buffConmodityList = GameMoudle.Instance.GetShopCommodity(shopName);
        int newTagId = 0;
        int roll = Random.Range(0, buffConmodityList.Count - 1);
        newTagId = buffConmodityList[roll].cardId;
        if (buffConmodityList[roll].price != 0)
        {
            buffConmodityList.Remove(buffConmodityList[roll]);
        }
        AddNewTagToPersonCard(newTagId);
    }
    //添加特殊卡牌
    public void AddSpecialCard(string listName)
    {
        //获取酒馆的特殊卡牌列表
        List<Commodity> personConmodityList = GameMoudle.Instance.GetShopCommodity(listName);
        int newCardId = 0;
        int roll  = Random.Range(0, personConmodityList.Count - 1);
        newCardId = personConmodityList[roll].cardId;
        if (personConmodityList[roll].price != 0)
        {
            personConmodityList.Remove(personConmodityList[roll]);
        }
        AddNewCard(newCardId);
    }
    //读书事件函数
    public void EquipBook()
    {
        CardMoudle personCard = null;
        CardMoudle bookCard = null;
        for(int i = 0;i<cardsUUID.Count;i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if(cardMoudle != null)
            {
                if(cardMoudle.type == CardType.person)
                    personCard = cardMoudle;
                if(cardMoudle.type == CardType.book)
                    bookCard = cardMoudle;
            }
        }
        //添加动画
        if (bookCard != null && personCard != null)
        {
            List<string> personCardList = new List<string>();
            List<int> numberList = new List<int>();
            personCardList.Add(personCard.uuid);
            numberList.Add(personCard.stackSize);
            if(bookCard.tags.Count > 0)
            {
                //添加动画
                AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.AddTagMod, personCardList, new List<int> { }, bookCard.tags[0].name, numberList);
                EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
            }
        }
        if(personCard != null && bookCard != null)
        {
            personCard.EquipBook(bookCard.uuid);
        }
        else
        {
            Debug.LogWarning("读书事件没能找到人物卡或书本卡！");
        }

    }
    #endregion
    #region 属性行为
    public void AddAttr(string attrName,long attrValue)
    {
        List<string> addAttrCardUUIDList = new List<string>();
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if (cardMoudle != null && cardMoudle.type == CardType.person)
            {
                addAttrCardUUIDList.Add(cardMoudle.uuid);
                cardMoudle.AddAttrValue(attrName, (int)attrValue);
            }
        }
        //添加动画
        AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.AddAttr, cardsUUID, attrName,(int)attrValue);
        EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
    }
    //增加全局属性
    public void AddGlobalAttr(long renlun,long guiqi,long quanshi, long minxin)
    {
        GameMoudle.Instance.ChangeBalanceAttr(renlun,guiqi,quanshi,minxin);
        List<int> globalAttrList = new List<int>();
        List<int> changeNumberList = new List<int>();
        if(renlun != 0)
        {
            globalAttrList.Add(0);
            changeNumberList.Add((int)renlun);
        }
        if(guiqi != 0)
        {
            globalAttrList.Add(1);
            changeNumberList.Add((int)guiqi);
        }
        if(quanshi != 0)
        {
            globalAttrList.Add(2);
            changeNumberList.Add((int)quanshi);
        }
        if(minxin != 0)
        {
            globalAttrList.Add(3);
            changeNumberList.Add((int)(minxin));
        }
        AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.ChangeGlobalAttr,globalAttrList,changeNumberList);
        EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
    }
    #endregion
    #region 标签行为
    public void AddNewTagToPersonCard(long tagId)
    {
        TagsMoudle newTag = new TagsMoudle((int)tagId);
        if (newTag == null)
        {
            Debug.Log("未查到该标签id");
            return;
        }
        List<string> theCardsAddNewTag = new List<string>();
        List<int> numberList = new List<int>();
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if (cardMoudle != null && cardMoudle.type == CardType.person)
            {
                GameMoudle.Instance.AddCardTag(cardMoudle.uuid, (int)tagId);
                theCardsAddNewTag.Add(cardMoudle.uuid);
                numberList.Add(cardMoudle.stackSize);
            }
        }
        //添加动画
        AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.AddTagMod, theCardsAddNewTag, new List<int> { }, newTag.name, numberList);
        EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
    }
    public void AddTagToCard(long cardId,long tagId)
    {
        TagsMoudle newTag = new TagsMoudle((int)tagId);
        if (newTag == null)
        {
            Debug.Log("未查到该标签id");
            return;
        }
        List<string> theCardsAddNewTag = new List<string>();
        List<int> numberList = new List<int>();
        
            CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudle((int)cardId);
            if (cardMoudle != null && cardMoudle.type == CardType.person)
            {
                GameMoudle.Instance.AddCardTag(cardMoudle.uuid, (int)tagId);
                theCardsAddNewTag.Add(cardMoudle.uuid);
                numberList.Add(cardMoudle.stackSize);
            }
        
        //添加动画
        AnimCardMoudle animCardMoudle = new AnimCardMoudle(AnimType.AddTagMod, theCardsAddNewTag, new List<int> { }, newTag.name, numberList);
        EventCenter.Instance.EventTrigger(EventConfig.ADDANIMCARDTOSHOW, animCardMoudle);
    }
    #endregion
    #region 事件行为
    public void OpenOftenEvent(long number)
    {
        int n = (int)number;
        EventCenter.Instance.EventTrigger(EventConfig.OPENOFTENEVENT,n);
    }
    //public void StartBattle(long battleId, long _winSideStoryId, long _failSideStoryId)
    //{
    //    Debug.Log("胜利事件id：" + winSideStoryId);
    //    winSideStoryId = (int)_winSideStoryId;
    //    failSideStoryId = (int)_failSideStoryId;
    //    //BattleModule.Instance.StartBattleInSideEvent((int)battleId, cardsUUID);
    //}
    public void AddRollSideEvent(long bigSuccessSideId, long succeedSideId,long littleSucceedId,long failId)
    {
        int effectiveAttr = 0;//有效属性
        int needAttr = 0;//需要的属性
        StoryEventMoudle storyEventMoudle = GameMoudle.Instance.GetStoryEventMoudle(relevantStoryId);
        List<CardMoudle> slotCardsMoudle = new List<CardMoudle>();
        for(int i = 0; i < cardsUUID.Count; i++)
        {
            CardMoudle slotCard = GameMoudle.Instance.GetCardMoudleByUUID(cardsUUID[i]);
            if(slotCard != null)
            {
                slotCardsMoudle.Add(slotCard);
            }
        }
        //计算对应属性
        for (int i = 0;i<GameMoudle.AttrMes.Count;i++)
        {
            if(GameMoudle.AttrMes[i] != "allPowerful") 
            if(storyEventMoudle.GetStoryAttr(GameMoudle.AttrMes[i]) != 0)
            {
                needAttr += storyEventMoudle.GetStoryAttr(GameMoudle.AttrMes[i]);
                for(int j = 0; j < slotCardsMoudle.Count; j++)
                {
                    effectiveAttr += slotCardsMoudle[j].GetAttrValue(GameMoudle.AttrMes[i]) * slotCardsMoudle[j].stackSize;
                }
            }
        }
        //计算万能属性
        if (storyEventMoudle.AttrDic["allPowerful"] == 0)
        for (int j = 0; j < slotCardsMoudle.Count; j++)
        {
            effectiveAttr += slotCardsMoudle[j].GetAttrValue("allPowerful") * slotCardsMoudle[j].stackSize;
        }
        rate = GameMoudle.Instance.CheckSuccessRate(effectiveAttr, needAttr,cardsUUID);
        roolNumber = Random.Range(1, 100);
        Debug.Log("当前有效属性为：" + effectiveAttr+"\n"+"当前需要属性为: " + needAttr + "\n" + "当前roll点为rate:" + rate + "  当前roll点为roolNumber:" + roolNumber);
        if(rate >= 3 *  roolNumber)
        {
            rollResult = RollResult.bigSuccess;
            AddSideStory(bigSuccessSideId);
        }
        else if(rate >= 2 * roolNumber)
        {
            rollResult = RollResult.success;
            AddSideStory(succeedSideId);
        }
        else if(rate >= roolNumber)
        {
            rollResult = RollResult.littleSuccess;
            AddSideStory(littleSucceedId);
        }
        else if(rate < roolNumber)
        {
            rollResult = RollResult.fail;
            AddSideStory(failId);
        }
    }
    public void AddSideStory(long sideStoryID)
    {
        string str = "";
        for (int i = 0; i < cardsUUID.Count; i++)
        {
            str = str + "||" + cardsUUID[i];
        }
        Debug.Log(id + "添加的事件结算id" + sideStoryID + "\n携带的卡牌：" + str);
        GameMoudle.Instance.AddSideStory(sideStoryID, cardsUUID);
    }

    public void GameOver(string text)
    {
        UIManager.Instance.ShowPanel(PathName.gameOverPanel, UILayer.top,text);
    }
    #endregion
    #endregion


    #region 行为树执行
    public void DealOption(int optionID) {
        SideEventOption option = optionsList.Find(item => item.id == optionID);
        
        if (option == null) {
           
            return;
        } 
        Until.DealResultActionHandle(option.result,this);
        isDeal = true;
    }

    private void DealBehaviourList()
    {
        Until.DealBehaviourList(behaviourList, this);
    }

    public void DealAtOnce()
    {
        if (countDown > 0) return;
        DealBehaviourList();
        isDeal = true;
    }
    #endregion
}
