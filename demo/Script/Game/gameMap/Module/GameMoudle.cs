using BehaviourTree;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using UnityEditor;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public enum DayOrNight
{
    dayTime,
    nightTime,
    allTime,
}
public class GameMoudle : Singleton<GameMoudle>
{

    public static readonly List<string> AttrMes = new List<string> { "power", "speed", "health", "charm", "knowledge", "socialize", "luckly", "mind","allPowerful"};
    public static readonly List<string> AttrMesLang = new List<string> { "武艺", "敏捷", "体魄", "形象", "学识", "礼节","气运", "心智","万能" };
    public string YourName = "张砚之";
    public int moneyCardId = 20201;
    /// <summary>
    /// 平衡属性
    /// </summary>

    //人伦、鬼气、权势、民心
    public List<float> balanceAttrList = new List<float>() { 10, 0, 5, 0 };

    public float renlunMax = 100;
    public float guiqiMax = 100;
    public float quanshiMax = 100;
    public float minxinMax = 100;


    public int dayTime = 0;
    public DayOrNight dayOrNight = DayOrNight.dayTime;

    public List<SideEventMoudle> sideEvents = new List<SideEventMoudle>();
    public List<CardMoudle> handCards = new List<CardMoudle>();
    public List<LocateMoudle> locates = new List<LocateMoudle>();
    public ThinkModule think = new ThinkModule();
    public Dictionary<OftenEventType,List<OftenEventCardSlot>> oftenCardSlotDic = new Dictionary<OftenEventType, List<OftenEventCardSlot>>();
    public ReadyMoudle readyMoudle = new ReadyMoudle();

    #region 用于记录发生过的数据
    public Dictionary<int, bool> oldStory = new Dictionary<int, bool>();//记录已经触发过的故事
    public Dictionary<string,bool> oftenStory = new Dictionary<string, bool>() { {"TieJiangPu",false },{"YiGuan",false }};//记录已经开启的常驻事件
    public float gameTime = 0;
    public bool isNextRound = false;//判断是否进入下一个回合
    public bool isDoingEventAnim = false;
    public string dragingCardUUID = "";
    #endregion

    #region 常驻事件数据
    //商店列表
    public Dictionary<string, List<Commodity>> commodityList = new Dictionary<string, List<Commodity>>();
    #endregion
    public List<CardMoudle> GetHandCardsByViewIdx() {
        return handCards.OrderBy(card => card.viewIdx).ToList();
    }
    public void ChangeCardViewIdx_WhenDestoryCard(int destoryCardIndex)
    {
        List<CardMoudle> cardMoudleList = GetHandCardsByViewIdx();

        foreach (CardMoudle card in cardMoudleList)
        {
            if (card.viewIdx > destoryCardIndex)
            {
                card.viewIdx = card.viewIdx - 1;
            }
        }
    }
    public void InitGameData()
    {
        #region 洗数据
        balanceAttrList = new List<float>() { 10, 0, 5, 0 };
        renlunMax = 100;
        guiqiMax = 100;
        quanshiMax = 100;
        minxinMax = 100;
        dayTime = 0;
        dayOrNight = DayOrNight.dayTime;
        sideEvents = new List<SideEventMoudle>();
        handCards = new List<CardMoudle>();
        locates = new List<LocateMoudle>();
        think = new ThinkModule();
        oftenCardSlotDic = new Dictionary<OftenEventType, List<OftenEventCardSlot>>();
        readyMoudle = new ReadyMoudle();
        oldStory = new Dictionary<int, bool>();//记录已经触发过的故事
        oftenStory = new Dictionary<string, bool>() { { "TieJiangPu", false }, { "YiGuan", false } };//记录已经开启的常驻事件
        gameTime = 0;
        isNextRound = false;//判断是否进入下一个回合
        isDoingEventAnim = false;
        commodityList = new Dictionary<string, List<Commodity>>();
        #endregion
        var initData = ConfigManager.Instance.GetJsonByID("Init");
        var shopdata = ConfigManager.Instance.GetJson("Shop");
        Debug.Log("开始初始化数据");
        foreach (int cardID in (JArray)initData["handCards"])
        {
            Debug.Log("开始循环");
            handCards.Add(new CardMoudle(cardID));
        }
        Debug.Log("成功存入card");
        foreach (int locateID in (JArray)initData["locates"])
        {
            locates.Add(new LocateMoudle(locateID));
        }
        Debug.Log("成功存入locate");
        foreach (int sideEventId in (JArray)initData["sideEventId"])
        {
            AddSideStory(sideEventId, new List<string>());
        }
        Debug.Log("成功存入sideEvent");
        foreach (var shopList in shopdata)
        {
            JObject config = shopList.Value;
            List<Commodity> commodities = new List<Commodity>();

            string shopName = "";
            List<int> commodityId = new List<int>();
            List<int> commodityPrice = new List<int>();
            shopName = (string)shopList.Value["shopName"];
            foreach (int cardId in (JArray)config["commodityId"])
            {
                commodityId.Add(cardId);
            }
            Debug.Log("成功存入commodityId");
            foreach (int cardPrice in (JArray)config["commodityPrice"])
            {
                commodityPrice.Add(cardPrice);
            }
            Debug.Log("成功存入commodityPrice");

            for (int i = 0; i < commodityId.Count; i++)
            {
                Commodity commodity = new Commodity();
                commodity.cardId = commodityId[i];
                commodity.price = commodityPrice[i];
                commodities.Add(commodity);
            }
            commodityList.Add(shopName, commodities);
        }

        //替换主角卡牌名称
        CardMoudle userCard = GetCardMoudle(20001);
        userCard.name = YourName;
    }

    #region GetMoudle
    public CardMoudle GetCardMoudle(int cardID)
    {
        CardMoudle item = handCards.Find(item => item.id == cardID);
        return item;
    }
    public CardMoudle GetCardMoudleByUUID(string UUID)
    {
        CardMoudle item = handCards.Find(item => item.uuid == UUID);
        return item;
    }
    public CardMoudle GetCardMoudleByViewId(int viewIdx)
    {
        CardMoudle item = handCards.Find(item => item.viewIdx == viewIdx);
        return item;
    }
    public LocateMoudle GetLocateMoudle(int locateID)
    {
        LocateMoudle locate = locates.Find(locate => locate.id == locateID);
        return locate;
    }
    public StoryEventMoudle GetStoryEventMoudle(int storyID)
    {
        LocateMoudle locate = locates.Find(locate => locate.story.id == storyID);
        return locate.story;
    }

    public CardSlotMoudle GetCardSlotMoudle(string _slotUUID) {
        foreach (LocateMoudle locate in locates) {
            StoryEventMoudle story = locate.story;
            foreach (var slotItem in story.cardSlots) {
                CardSlotMoudle slot = slotItem.Value;
                if (slot.slotUUID == _slotUUID) {
                    return slot;
                }
            }
        }
        //思考
        foreach(var slotItem in think.slotMoudles)
        {
            CardSlotMoudle slot = slotItem;
            if (slot.slotUUID == _slotUUID)
            {
                return slot;
            }
        }
        //常驻
        foreach (var cardSlotList in oftenCardSlotDic)
        {
            for (int i = 0; i < cardSlotList.Value.Count; i++)
            {
                CardSlotMoudle slot = cardSlotList.Value[i].cardSlotMoudle;
                if (slot.slotUUID == _slotUUID)
                {
                    return slot;
                }
            }
        }
        return null;
    }
    public CardSlotMoudle GetCardSlotMoudleByCardUUID(string cardUUID)
    {
        foreach (LocateMoudle locate in locates)
        {
            StoryEventMoudle story = locate.story;
            foreach (var slotItem in story.cardSlots)
            {
                CardSlotMoudle slot = slotItem.Value;
                if (slot.cardUUID == cardUUID)
                {
                    return slot;
                }
            }
        }
        //思考
        foreach (var slotItem in think.slotMoudles)
        {
            CardSlotMoudle slot = slotItem;
            if (slot.cardUUID == cardUUID)
            {
                return slot;
            }
        }
        //常驻
        foreach (var cardSlotList in oftenCardSlotDic)
        {
            for (int i = 0; i < cardSlotList.Value.Count; i++)
            {
                CardSlotMoudle slot = cardSlotList.Value[i].cardSlotMoudle;
                if(slot != null)
                if (slot.cardUUID == cardUUID)
                {
                    return slot;
                }
            }
        }
        return null;
    }
    public CardSlotMoudle GetCardSlotMoudleById(int _slotId)
    {
        foreach (LocateMoudle locate in locates)
        {
            StoryEventMoudle story = locate.story;
            foreach (var slotItem in story.cardSlots)
            {
                CardSlotMoudle slot = slotItem.Value;
                if (slot.id == _slotId)
                {
                    return slot;
                }
            }
        }
        return null;
    }
    public List<Commodity> GetShopCommodity(string shopName)
    {
        commodityList.TryGetValue(shopName, out List<Commodity> commodity);
        return commodity;
    }
    #endregion

    #region CardSlot相关操作
    public bool CanDragCardInSlot(string uuid, string _slotUUID) {
        CardMoudle card = GetCardMoudleByUUID(uuid);
        CardSlotMoudle slot = GetCardSlotMoudle(_slotUUID);
        BehaviourNode node = new BehaviourNode(slot.condition, card);
        bool result = node.CheckResult();

        return result;
    }

    public void PushCardInSlot(string uuid,string _slotUUID) {

        CardMoudle card = GetCardMoudleByUUID(uuid);
        CardSlotMoudle oldSlot = GetCardSlotMoudleByCardUUID(uuid);
        CardSlotMoudle newSlot = GetCardSlotMoudle(_slotUUID);

        //如果是从旧卡槽位移至新卡槽，则删除旧卡槽卡牌，添加新卡槽卡牌
        if(oldSlot != null)
        {
            oldSlot.ResetCardUUID();
            Debug.Log("旧卡槽id为" + oldSlot.id);
        }
        if (newSlot == null || card == null)
        {
            Debug.Log("pushCardInSlot no have card or slot");
            return;
        }
        card.SetIsShowHand(false);
        newSlot.PushCardID(card.uuid);
        //Debug.Log("新卡槽id为" + newSlot.id);
    }
    public void PushCardInThinkSlot(string uuid, string _slotUUID)
    {
        CardMoudle card = GetCardMoudleByUUID(uuid);
        CardSlotMoudle oldSlot = GetCardSlotMoudleByCardUUID(uuid);
        CardSlotMoudle newSlot = GetCardSlotMoudle(_slotUUID);

        //如果是从旧卡槽位移至新卡槽，则删除旧卡槽卡牌，添加新卡槽卡牌
        if (oldSlot != null)
        {
            oldSlot.ResetCardUUID();
            Debug.Log("旧卡槽id为" + oldSlot.id);
        }
        if (newSlot == null || card == null)
        {
            Debug.Log("pushCardInSlot no have card or slot");
            return;
        }
        card.SetIsShowHand(false);
        newSlot.PushCardID(card.uuid);
        Debug.Log("新卡槽id为" + newSlot.id);
    }

    #endregion

    #region locate And Story相关操作
    public void AddLocateByID(long llocateID) {
        int locateID = (int)llocateID;
        if (GetLocateMoudle(locateID) == null) {
            locates.Add(new LocateMoudle((int)locateID));
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHLOCATE);
    }
    public void RemoveLocate(int locateId)
    {
        Debug.Log("Locate.Count = " + locates.Count);
        LocateMoudle locate = locates.Find(item => item.id == locateId);
        if (locate == null)
        {
            Debug.Log("RemoveLocate id is null:" + locateId);
            for(int i = 0;i<locate.story.lockCards.Count;i++)
            {
                locate.story.lockCards[i].isShowHand = true;
            }
            return ;
        }
        locates.Remove(locate);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHLOCATE);
    }
    public void ChangeLocateStory(int locateId,int storyId) 
    {
        LocateMoudle locate = GetLocateMoudle(locateId);
        Debug.Log("我要改变了locate：" + locate);
        if (locate == null) return;
        locate.ChangeStory(storyId);
        EventCenter.Instance.EventTrigger<int>(EventConfig.CHANGELOCATESTORY,locateId);

    }
    #endregion

    #region Card相关操作
    public void AddNewCard(long cardId)
    {
        CardMoudle newCard = new CardMoudle((int)cardId);
        CardMoudle oldCard = GetCardMoudle((int)cardId);
        if (newCard.type != CardType.property || oldCard == null ||oldCard.isShowHand == false)
        {
            handCards.Add(newCard);
        }
        else if (newCard.type == CardType.property || oldCard != null)
        {
            oldCard.AddStack();
        }
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    //添加多个道具卡
    public void AddMoreCard(long cardId,long number)
    {
        CardMoudle newCard = new CardMoudle((int)cardId);
        CardMoudle oldCard = GetCardMoudle((int)cardId);
        if (newCard.type != CardType.property || oldCard == null || oldCard.isShowHand == false)
        {
            newCard.AddStack((int)number - 1);
            handCards.Add(newCard);
        }
        else if (newCard.type == CardType.property || oldCard != null)
        {
            oldCard.AddStack((int)number);
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    //道具卡牌数量按钮专用函数
    public void AddNewCardByNumberClick(int cardId,CardMoudle oldCard,int number)
    {
        foreach (CardMoudle card in handCards)
        {
            if(card.id == cardId && card!= oldCard && card.isShowHand == true)
            {
                card.AddStack(number);
                return;
            }
        }
        CardMoudle newCard = new CardMoudle((int)cardId);
        newCard.AddStack(number - 1);
        handCards.Add(newCard);

        //changeTwoCardViewIdx(newCard.viewIdx,oldCard.viewIdx + 1);
        TakeOneCardToSomeIdx(oldCard.viewIdx + 1, newCard.viewIdx);
    }
    //卡牌排序
    public void SortCard()
    {
        //int newIdx = 0;
        List<CardMoudle> newCardMoudles = new List<CardMoudle>();
        for(int i =0;i< handCards.Count;i++)
        {
            bool T = false;//判段是否有成功插入
            for(int j =0;j< newCardMoudles.Count; j++)
            {
                if (handCards[i].id < newCardMoudles[j].id)
                {
                    newCardMoudles.Insert(j, handCards[i]);
                    T = true;
                    break;
                }
            }
            if(T == false)
            {
                newCardMoudles.Add(handCards[i]);
            }
        }
        for(int i = 0;i< newCardMoudles.Count;i++)
        {
            newCardMoudles[i].viewIdx = i;
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    //交互两个卡牌的位置
    public void changeTwoCardViewIdx(int viewIdx1,int viewIdx2)
    {
        if(viewIdx1 == viewIdx2)
        {
            Debug.Log("当前交互卡牌位置需求相同");
            return;
        }

        CardMoudle changeCard1 = GetCardMoudleByViewId(viewIdx1);
        CardMoudle changeCard2 = GetCardMoudleByViewId(viewIdx2);

        if(changeCard1 == null || changeCard2 == null)
        {
            Debug.Log("未能根据编号查找卡牌");
            return;
        }

        changeCard1.viewIdx = viewIdx2;
        changeCard2.viewIdx = viewIdx1;

        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    //卡的新位置和旧位置
    public void TakeOneCardToSomeIdx(int newViewIdx,int oldViewIdx)
    {
        if(newViewIdx == oldViewIdx)
        {
            //Debug.Log("卡牌位置没有改变");
            return;
        }
        if (newViewIdx > oldViewIdx)
        {
            CardMoudle mainCard = GetCardMoudleByViewId(oldViewIdx);
            for(int i = oldViewIdx + 1; i <= newViewIdx; i++)
            {
                CardMoudle moveCard = GetCardMoudleByViewId(i);
                if (moveCard == null) return;
                moveCard.viewIdx -= 1;
            }
            mainCard.viewIdx = newViewIdx;
            //Debug.Log("前往后托");
        }
        else
        {
            CardMoudle mainCard = GetCardMoudleByViewId(oldViewIdx);
            for (int i = oldViewIdx - 1; i >= newViewIdx; i--)
            {
                CardMoudle moveCard = GetCardMoudleByViewId(i);
                if (moveCard == null) return;
                moveCard.viewIdx += 1;
            }
            mainCard.viewIdx = newViewIdx;
            //Debug.Log("后往前托");
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    //减少卡牌数量，若数量过少，则删除卡牌
    public void ReduceCard(string uuid,long number)
    {
        CardMoudle oldCard = GetCardMoudleByUUID(uuid);
        if(oldCard == null)
        {
            Debug.Log("can't find card to reduce!");
            return;
        }
        if(oldCard.type == CardType.property)
        {
            oldCard.RemoveStack((int)number);
            if (oldCard.stackSize < 1)
            {
                DestroyHandCardByUUID(uuid);
            }
        }
        else
        {
            DestroyHandCardByUUID(uuid);
        }
    }
    public void DestroyHandCardByUUID(string uuid)
    {
        CardMoudle card = GetCardMoudleByUUID(uuid);
        if (card == null) { return; }
        //重新排序
        ChangeCardViewIdx_WhenDestoryCard(card.viewIdx);
        //返回装备
        card.RemoveEquipment(EquipType.weapon);
        card.RemoveEquipment(EquipType.clothes);
        card.RemoveEquipment(EquipType.jewelry);

        handCards.Remove(card);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    public void BackCardInHand(string uuid)
    {
        CardMoudle card = GetCardMoudleByUUID(uuid);
        CardSlotMoudle slot = GetCardSlotMoudleByCardUUID(uuid);
        if (card == null)
        {
            Debug.Log("pushCardInSlot no have card or slot");
            return;
        }
        card.SetIsShowHand(true);
        if (slot != null)
        {
            slot.ResetCardUUID();
            //Debug.Log("slot.uuid:"+slot.uuid);
        }
    }
    //删除卡牌标签
    public void RemoveCardTags(string uuid,List<int> tagsId)
    {
        if (tagsId == null)
            return;
        if(tagsId.Count == 0) 
            return;

        CardMoudle cardMoudle = GetCardMoudleByUUID(uuid);
        for (int i = 0; i < tagsId.Count; i++)
        {
            for (int j = 0;j<cardMoudle.tags.Count;j++)
            {
                if (tagsId[i] == cardMoudle.tags[j].id)
                {
                    cardMoudle.tags.Remove(cardMoudle.tags[j]);
                }
            }
        }
    }
    //添加卡牌标签
    public void AddCardTag(string uuid,int tagId)
    {
        CardMoudle cardMoudle = GetCardMoudleByUUID(uuid);
        for(int i = 0;i < cardMoudle.tags.Count; i++)
        {
            if (cardMoudle.tags[i].id == tagId)
            {
                cardMoudle.tags[i].AddStackSize();
                return;
            }
        }
        cardMoudle.tags.Add(new TagsMoudle(tagId));
    }
    #endregion

    #region 下一回合与SideEvent相关处理
    public void AddSideStory(long sideStoryID,List<string> cardsUUID)
    {
        //Debug.Log("sideStoryID" + sideStoryID);
        SideEventMoudle newSideEvent = sideEvents.Find(item => item.id == (int)sideStoryID);
        if (newSideEvent == null)
        {
            AddSideEventID((int)sideStoryID,cardsUUID);
        }
    }
    private void AddSideEventID(int sideStoryID, List<string> cardsUUID) {
        sideEvents.Add(new SideEventMoudle(sideStoryID,cardsUUID));
    }
    public void AddSideStoryNow(long sideStoryID,List<string> cardsUUID)
    {
        AddSideStory(sideStoryID,cardsUUID);
        DoNextAction();
    }
    public SideEventMoudle GetFristSideEvent() {
        for (int i = sideEvents.Count - 1; i >= 0; i--) { 
            SideEventMoudle sideEvent = sideEvents[i];
            if (!sideEvent.isDeal) {
                return sideEvent;
            }
        }
        return null;
    }
    public SideEventMoudle ExistSideEvent()
    {
        for (int i = sideEvents.Count - 1; i >= 0; i--)
        {
            SideEventMoudle sideEvent = sideEvents[i];
            if (!sideEvent.isDeal)
            {
                return sideEvent;
            }
        }
        return null;
    }
    public void GotoNextRound() {
        //
        //
        isNextRound = true;
        if (dayOrNight == DayOrNight.nightTime)
        {
            for (int i = 0; i < locates.Count; i++)
            {
                if (locates[i].triggerTime == DayOrNight.dayTime)
                {
                    LocateMoudle locate = locates[i];
                    locate.story?.NextRound();
                }
            }
            //检查是否没干活
            if(ExistSideEvent() == null)
            {
                AddSideStory(60056, new List<string>());
            }
            DoNextAction();
        }
        else
        {
            for (int i = 0; i < locates.Count; i++)
            {
                if (locates[i].triggerTime == DayOrNight.nightTime || locates[i].triggerTime == DayOrNight.allTime)
                {
                    LocateMoudle locate = locates[i];
                    locate.story?.NextRound();
                }
            }
            //检查是否没干活
            if (ExistSideEvent() == null)
            {
                AddSideStory(60056, new List<string>());
            }
            DoNextAction();
            dayTime++;
            readyMoudle.NextRound();
            //BalanceMoudle.Instance.OnGotoNextRound();

            EventCenter.Instance.EventTrigger(EventConfig.GOTONEXTROUND);
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHLOCATE);
    }

    public void DoNextAction()
    {
        SideEventMoudle sideEvent = GetFristSideEvent();
        //Debug.Log(sideEvent); 
        if (sideEvent != null)
        {
            UIManager.Instance.ShowDiffrentEventFinishPanel(sideEvent);
        }
        else
        {
            UIManager.Instance.ClosePanel(PathName.eventFinishPanel);

            if (isNextRound)
            {
                CheckCardLifeTimeAndTagEvent();
                EventCenter.Instance.EventTrigger(EventConfig.SIDEEVENTDOWN);
                isNextRound = false;
            }

            CheckStoryLockCardInHand();
            sideEvents.Clear();
        }
    }
    private void CheckStoryLockCardInHand()
    {
        foreach(var L in locates)
        {
            foreach(var lockCard in L.story.lockCards)
            {
                CardMoudle handLockCard = GetCardMoudleByUUID(lockCard.uuid);
                if( handLockCard != null)
                {
                    handLockCard.isShowHand = false;
                }
            }
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    private void CheckCardLifeTimeAndTagEvent()
    {
        if (dayOrNight == DayOrNight.dayTime)
            for (int i = handCards.Count - 1; i >= 0; i--)
            {
                handCards[i].lifeTime--;
                if (handCards[i].lifeTime <= 0 && handCards[i].isShowHand && handCards[i].lifeTimeEventAction.Count > 0)
                {
                    handCards[i].doingLifeTimeEvent();
                }
            }

        for (int i = handCards.Count - 1; i >= 0; i--)
        {
            if (dayOrNight == DayOrNight.dayTime)
            {
                for (int j = handCards[i].tags.Count - 1; j >= 0; j--)
                {
                    handCards[i].tags[j].NextDay();
                    if (handCards[i].tags[j].countDown <= 0 && handCards[i].isShowHand)
                    {
                        handCards[i].tags[j].CheckTagCountDownEvent(handCards[i].uuid);
                    }
                }
            }
            for (int j = handCards[i].tags.Count - 1; j >= 0; j--)
            {
                if (handCards[i].tags[j].stackSize >= handCards[i].tags[j].triggerStackNumber)
                {
                    handCards[i].tags[j].CheckTagStack(handCards[i].uuid);
                }
            }
        }
    }
    #endregion

    #region Think表函数
    public void ThinkAddSideStoryNow(long sideStoryID)
    {
        AddSideStory(sideStoryID, new List<string>());
        DoNextAction();
    }
    #endregion

    //事件成功率计算
    public int CheckSuccessRate(int _playerAttr,int _storyAttr,List<string> _cardsUUID)
    {
        float rate = 0;
        if (_storyAttr != 0)
            rate = (float)_playerAttr / (float)(_storyAttr);
        else
            rate = 1;
        int number = Mathf.RoundToInt(rate * 100);

        //计算标签
        int tagChangeNumber = 0;
        Dictionary<int,bool> recordTags = new Dictionary<int,bool>();
        for(int i = 0; i < _cardsUUID.Count;i++)
        {
            CardMoudle cardMoudle = GetCardMoudleByUUID(_cardsUUID[i]);
            if(cardMoudle != null)
            {
                for(int j = 0; j < cardMoudle.tags.Count; j++)
                {
                    if (cardMoudle.tags[j].rateBuffBehavior != null && !recordTags.TryGetValue(cardMoudle.tags[j].id,out bool bobo))
                    {
                        recordTags.Add(cardMoudle.tags[j].id, true);
                        tagChangeNumber += cardMoudle.tags[j].CheckTagRateBuff(number);
                        Debug.Log("标签概率"+tagChangeNumber);
                    }
                }
            }
        }
        number = number + tagChangeNumber;
        return number;
    }
    public void ClickSideEventOption(int eventId,int optionId)
    {
        for (int i = 0;i < sideEvents.Count;i++)
        {
            SideEventMoudle sideEvent = sideEvents[i];
            if (sideEvent.id == eventId)
            {
               
                sideEvent.DealOption(optionId);
            }
        }
    }
    public List<int> GetPushCardsListByLocateID(int locateID)
    {
        List<int> cardIDs = new List<int>();
        StoryEventMoudle story = GetStoryEventMoudle(locateID);
        foreach(var cardSlot in story.cardSlots)
        {
            CardMoudle newCardMoudle = GetCardMoudleByUUID(cardSlot.Value.cardUUID);
            cardIDs.Add(newCardMoudle.id);
        }
        return cardIDs;
    }

    public void ChangeBalanceAttr(float renlun, float guiqi, float quanshi, float minxin) {

        this.balanceAttrList[0] += renlun;
        this.balanceAttrList[1] += guiqi;
        this.balanceAttrList[2] += quanshi;
        this.balanceAttrList[3] += minxin;
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHBALANCEATTR);
    }
}  
