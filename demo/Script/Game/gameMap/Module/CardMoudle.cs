using BehaviourTree;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static System.Collections.Specialized.BitVector32;

public enum CardType
{
    none = 0,
    person = 1,
    property = 2,
    equip = 3,
    locate = 4,
    bluePrintEquip = 5,
    bluePrintMedicine = 6,
    specialProps = 7,
    battleCard = 8,
    fourCard = 9,
    book = 10,
    magicItem = 11
}

public enum EquipType
{
    none = 0,
    weapon = 1,
    clothes = 2,
    jewelry = 3
}

public class CardMoudle
{
    public int id = 0;
    public string name = "";
    public int lifeTime = 0;
    public string imageUrl = "";
    public string handUrl = "";
    public string text = "";
    public string uuid = "";

    public List<BehaviourFunc> lifeTimeEventAction = new List<BehaviourFunc>();
    public List<TagsMoudle> tags = new List<TagsMoudle>();
    public List<int> otherData = new List<int>();
    public Dictionary<EquipType, CardMoudle> equips = new Dictionary<EquipType, CardMoudle>();
    public int stackSize = 1;
    public CardType type = CardType.none;
    public EquipType equipType = EquipType.none;
    public int rank = 1;

    public bool isShowHand = true;
    public Dictionary<string,int> AttrDic = new Dictionary<string,int>();//属性字典

    public int price { get; set; } = 0;//价格
    public int viewIdx = 0;//排序编号
    public string slotSoundName;//音频名称

    public CardMoudle(int cardID)
    {
        JObject config = ConfigManager.Instance.GetJsonByID("Cards", cardID);
        id = (int)config["id"];
        uuid = Guid.NewGuid().ToString();
        imageUrl = (string)config["url"];
        handUrl = (string)config["handUrl"];
        rank = (int)config["rank"];
        type = (CardType)(int)config["type"];
        name = (string)config["name"];
        text = (string)config["text"];
        text = string.Format(text, GameMoudle.Instance.YourName);
        for(int i = 0; i < GameMoudle.AttrMes.Count; i++)
        {
            AttrDic.Add(GameMoudle.AttrMes[i], (int)config[GameMoudle.AttrMes[i]]);
        }
        lifeTime = (int)config["lifeTime"];
        if(lifeTime == 0 || lifeTime > 100)
        {
            lifeTime = int.MaxValue;
        }
        else
        {
            lifeTime += 1;
        }
        price = (int)config["price"];
        slotSoundName = (string)config["slotSoundName"];

        viewIdx = GameMoudle.Instance.handCards.Count;
        if (type == CardType.equip)
        {
            equipType = (EquipType)(int)config["equipType"];
        }
        foreach (int tagId in (JArray)config["tags"])
        {
            tags.Add(new TagsMoudle(tagId));
        }
        if(type == CardType.bluePrintEquip || type == CardType.bluePrintMedicine)
        {
            foreach (int data in (JArray)config["otherData"])
            {
                otherData.Add(data);
            }
        }
        //
        if (config["lifeTimeEvent"] != null)
        {
            foreach (JObject aItem in config["lifeTimeEvent"])
            {
                foreach (var value in aItem)
                {
                    lifeTimeEventAction.Add(new BehaviourFunc(value));
                }
            }
            //for(int i=0;i< lifeTimeEventAction.Count; i++)
            //{
            //    Debug.Log("卡牌初始化倒计时方法：" + lifeTimeEventAction[i].funcName + lifeTimeEventAction[i].param.ToString());
            //}
        }
        Debug.Log("卡牌初始化阶段5");
    }

    public CardMoudle() { }


    #region 卡槽反射方法
    public bool CheckAttr(string attrName, string op, long value) {

        return Until.CheckAttr(this, attrName, op, (int)value);
    }

    public bool CheckTag(long tagID) {

        for (int i = 0; i < tags.Count; i++)
        {
            if (tags[i].id == tagID)
            {
                return true;
            }
        }
        return false;
    }
    public bool CheckNoTag(long tagID)
    {

        for (int i = 0; i < tags.Count; i++)
        {
            if (tags[i].id == tagID)
            {
                return false;
            }
        }
        return true;
    }

    public bool CheckCardID(long cardID) {

        return id == (int)cardID;
    }
    public bool CheckCardIdAndNumber(long cardID,long number)
    {
        if(id == (int)cardID && stackSize >= number)
        {
            int newNumber = stackSize -(int)number;
            if(newNumber > 0)
            {
                stackSize = (int)number;
                GameMoudle.Instance.AddNewCardByNumberClick((int)cardID,this,newNumber);
            }
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHONECARD, uuid);
            return true;
        }
        return false;
    }
    public bool CheckCardNumberBetween(long cardId,long minNumber,long maxNumber)
    {
        if (id == (int)cardId && stackSize >= minNumber)
        {
            if (stackSize > maxNumber)
            {
                int newNumber = stackSize - (int)maxNumber;
                if (newNumber > 0)
                {
                    stackSize = (int)maxNumber;
                    GameMoudle.Instance.AddNewCardByNumberClick((int)cardId, this, newNumber);
                }
            }
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHONECARD, uuid);
            return true;
        }
        return false;
    }
    public bool CheckCardTypeAndNumber(long cardType, long number)
    {
        if ((int)type == (int)cardType && stackSize >= number)
        {
            int newNumber = stackSize - (int)number;
            if (newNumber > 0)
            {
                stackSize = (int)number;
                GameMoudle.Instance.AddNewCardByNumberClick(id, this, newNumber);
            }
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHONECARD, uuid);
            return true;
        }
        return false;
    }

    public bool CheckNoCardSlot(long slotId)
    {
        CardSlotMoudle noCardSlotMoudle = GameMoudle.Instance.GetCardSlotMoudleById((int)slotId);
        if(noCardSlotMoudle != null)
        {
            if(noCardSlotMoudle.cardUUID != "")
            {
                return false;
            }
        }
        return true;
    }
    public void SetIsShowHand(bool isShow) {
        isShowHand = isShow;
    }

    public bool CheckType(long cardType) {
        return type == (CardType)cardType;
    }
    public bool CheckTwoType(long cardType1,long cardType2)
    {
        if(type == (CardType)cardType1 || type == (CardType)cardType2)
        {
            return true;
        }
        else
            return false;
    }
    public bool CheckThinkSlot()
    {
        if (stackSize >= 1)
        {
            int newNumber = stackSize - 1;
            if (newNumber > 0)
            {
                stackSize = 1;
                GameMoudle.Instance.AddNewCardByNumberClick(id, this, newNumber);
            }
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHONECARD, uuid);
            return true;
        }
        return false;
    }
    #endregion

    #region 卡牌本身反射方法
    //展示标签
    public void ShowTips(string text)
    {
        UIManager.Instance.ShowTips(text);
    }
    //销毁自身
    public void DestroySelfCard()
    {
        GameMoudle.Instance.DestroyHandCardByUUID(uuid);
    }
    public void AddSideStoryNow(long sideStoryId)
    {
        GameMoudle.Instance.AddSideStoryNow(sideStoryId, new List<string>());
    }
    public void ReduceCard(long cardId,long number)
    {
        CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudle((int)cardId);
        if (cardMoudle!=null)
        {
            if(cardMoudle.isShowHand)
                GameMoudle.Instance.ReduceCard(cardMoudle.uuid, number);
            else
            {
                ShowTips("你已经没有" + cardMoudle.name + "了");
            }
        }
        else
        {
            ShowTips("你已经没有" + new CardMoudle((int)cardId).name + "了");
        }
    }
    public void newLifeTime(long time)
    {
        lifeTime = (int)time;
    }
    //反射
    public void doingLifeTimeEvent()
    {
        for(int i = 0; i< lifeTimeEventAction.Count; i++)
        {
            lifeTimeEventAction[i].CallVoidFunc(this);
        }
    }
    #endregion





    public void AddStack() => stackSize++;
    public void AddStack(int number) => stackSize += number;
    public void RemoveStack()
    {
        stackSize--;
    }
    public void RemoveStack(int number)
    {
        stackSize -= number;
    }

    public void EquipEquipment(string _uuid)
    {
        CardMoudle equipCard = GameMoudle.Instance.GetCardMoudleByUUID(_uuid);
        //查找装备槽是否存在装备，如果存在则将旧装备返还手牌
        if (equips.TryGetValue(equipCard.equipType,out CardMoudle oldEquipCard))
        {
            RemoveEquipment(equipCard.equipType);
            equips[equipCard.equipType] = equipCard;
            equipCard.isShowHand = false;
            //AddEquipAttr(equipCard);
        }
        else
        {
            equips[equipCard.equipType] = equipCard;
            equipCard.isShowHand = false;
            tags.AddRange(equipCard.tags);
            //AddEquipAttr(equipCard);
        }
        EventCenter.Instance.EventTrigger(EventConfig.CARDANDEQUIP, uuid);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    public void RemoveEquipment(EquipType _equipType)
    {
        if (equips.TryGetValue(_equipType,out CardMoudle oldEquipCard))
        {
            GameMoudle.Instance.BackCardInHand(oldEquipCard.uuid);
            equips.Remove(_equipType);
            tags.RemoveAll(x => oldEquipCard.tags.Contains(x));
            //RemoveEquipAttr(oldEquipCard);
        }
        else
        {
            return;
        }
        EventCenter.Instance.EventTrigger(EventConfig.CARDANDEQUIP, uuid);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }

    public void EquipBook(string bookCardUUID)
    {
        CardMoudle bookCard = GameMoudle.Instance.GetCardMoudleByUUID(bookCardUUID);
        if(bookCard != null)
        {
            tags.AddRange(bookCard.tags);//获取书籍的标签
            bookCard.tags.Clear();//清理书本的标签以免影响属性
            for (int i = 0;i<GameMoudle.AttrMes.Count;i++)
            {
                if (bookCard.AttrDic.TryGetValue(GameMoudle.AttrMes[i],out var bookattr))
                {
                    this.AddAttrValue(GameMoudle.AttrMes[i], bookattr);//获取书本的基础属性
                }
            }
            GameMoudle.Instance.DestroyHandCardByUUID(bookCardUUID);//销毁书本
        }
    }
    //获取属性
    public int GetAttrValue(string attrName)
    {
        int value = 0;

        CardMoudle weapon = null;
        CardMoudle clothes = null;
        CardMoudle jewelry = null;
        equips.TryGetValue(EquipType.weapon,out weapon);
        equips.TryGetValue(EquipType.clothes,out clothes);
        equips.TryGetValue(EquipType.jewelry,out jewelry);

        value = AttrDic[attrName];
        if (weapon != null)
            value += weapon.AttrDic[attrName];
        if (clothes != null)
            value += clothes.AttrDic[attrName];
        if (jewelry != null)
            value += jewelry.AttrDic[attrName];


        //标签buff检测
        int sumBuffValue = 0;
        for(int i = 0; i < tags.Count; i++)
        {
            if (tags[i].attrBuffBehavior != null)
            {
                sumBuffValue += tags[i].CheckTagAttrBuff(value,attrName);
            }
        }
        value = value + sumBuffValue;
        return value;
    }
    //增加属性
    public void AddAttrValue(string attrName,int value)
    {
        AttrDic[attrName] += value;
    }

    //获取Tag数据
    public TagsMoudle GetTagMoudleById(int tagId)
    {
        for(int i = 0;i < tags.Count;i++)
        {
            if(tagId == tags[i].id)
            {
                return tags[i];
            }
        }
        return null;
    }
}

