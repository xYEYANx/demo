using BehaviourTree;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public enum TagType
{
    sign = 1,
    luck = 2,
    addAttr = 3,
    removeAttr = 4,
    countDownToDie = 5,
    exclusive = 6,
}
public class TagsMoudle
{
    public int id;
    public string name;
    public int tagRank;
    public TagType type = TagType.sign;
    public bool isStack = false;
    public int stackSize = 1;
    public string message;
    public string countDownInfoStay;
    public string countDownInfoShow;
    public List<BehaviourFunc> attrBuffBehavior = new List<BehaviourFunc>();
    public List<BehaviourFunc> rateBuffBehavior = new List<BehaviourFunc>();
    public List<BehaviourFunc> countDownBehavior = new List<BehaviourFunc>();
    public List<BehaviourFunc> stackBehavior = new List<BehaviourFunc>();
    public int triggerStackNumber = int.MaxValue;
    public int countDownStay;
    public int countDown;
    public int curePrice;
    public TagsMoudle(int _tagId)
    {
        JObject config = ConfigManager.Instance.GetJsonByID("Tags", _tagId);

        id = (int)config["id"];
        name = (string)config["name"];
        tagRank = (int)config["rank"];
        type = (TagType)(int)config["type"];
        isStack = (bool)config["isStack"];
        message = (string)config["message"];
        #region 存储反射方法
        if (config["attrBuffBehavior"] != null)
        {
            foreach (JObject aItem in config["attrBuffBehavior"])
            {
                foreach (var value in aItem)
                {
                    attrBuffBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        if (config["rateBuffBehavior"] != null)
        {
            foreach (JObject aItem in config["rateBuffBehavior"])
            {
                foreach (var value in aItem)
                {
                    rateBuffBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        if (config["countDownBehavior"] != null)
        {
            foreach (JObject aItem in config["countDownBehavior"])
            {
                foreach (var value in aItem)
                {
                    countDownBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        if (config["stackBehavior"] != null)
        {
            foreach (JObject aItem in config["stackBehavior"])
            {
                foreach (var value in aItem)
                {
                    stackBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        #endregion

        triggerStackNumber = (int)config["triggerStackNumber"];
        countDownStay = (int)config["countDown"];
        countDown = (int)config["countDown"];
        countDownInfoStay = (string)config["countDownInfo"];
        if(countDownInfoStay != null)
            countDownInfoShow = string.Format(countDownInfoStay, countDown.ToString());

        if (countDown > 100)
            countDown = int.MaxValue;

        curePrice = (int)config["curePrice"];
    }
    public TagsMoudle(int _tagId, int _countDown)
    {
        JObject config = ConfigManager.Instance.GetJsonByID("Tags", _tagId);

        id = (int)config["id"];
        name = (string)config["name"];
        tagRank = (int)config["rank"];
        type = (TagType)(int)config["type"];
        isStack = (bool)config["isStack"];
        message = (string)config["message"];
        #region 存储反射方法
        if (config["attrBuffBehavior"] != null)
        {
            foreach (JObject aItem in config["attrBuffBehavior"])
            {
                foreach (var value in aItem)
                {
                    attrBuffBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        if (config["rateBuffBehavior"] != null)
        {
            foreach (JObject aItem in config["rateBuffBehavior"])
            {
                foreach (var value in aItem)
                {
                    rateBuffBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        if (config["countDownBehavior"] != null)
        {
            foreach (JObject aItem in config["countDownBehavior"])
            {
                foreach (var value in aItem)
                {
                    countDownBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        if (config["stackBehavior"] != null)
        {
            foreach (JObject aItem in config["stackBehavior"])
            {
                foreach (var value in aItem)
                {
                    stackBehavior.Add(new BehaviourFunc(value));
                }
            }
        }
        #endregion

        triggerStackNumber = (int)config["triggerStackNumber"];
        countDownStay = (int)config["countDown"];
        countDown = _countDown;
        countDownInfoStay = (string)config["countDownInfo"];
        if (countDownInfoStay != null)
            countDownInfoShow = string.Format(countDownInfoStay, countDown.ToString());

        if (countDown > 100)
            countDown = int.MaxValue;

        curePrice = (int)config["curePrice"];
    }

    public TagsMoudle() { }

    public void NextDay()
    {
        countDown--;
        if (countDownInfoStay != null)
            countDownInfoShow = string.Format(countDownInfoStay, countDown.ToString());
    }
    public void AddStackSize()  {stackSize++; countDown = countDownStay; }
    public void RemoveStackSize() { stackSize--;}

    #region 会直接影响属性的函数

    public int ReduceAllAttr(long _reduceRate,int _attrValue,string _attrName)//重伤-全属性减半
    {
        int value = 0;
        float reduceRate = _reduceRate / 100f;
        value = Mathf.RoundToInt(0 - _attrValue * reduceRate);
        return value;
    }
    public int AddAttr(long _addRate,string _tagAttrName ,int _attrValue, string _attrName)//百分比增加属性
    {
        if (_attrName == _tagAttrName)
        {
            int value = 0;
            float addRate = _addRate / 100f;
            value = Mathf.RoundToInt(addRate * _attrValue);
            return value;
        }
        return 0;
    }
    public int AddAttrNumber(long number, string _tagAttrName, int _attrValue, string _attrName)//增加固定属性
    {
        if (_attrName == _tagAttrName)
        {
            return (int)number;
        }
        return 0;
    }
    #endregion

    #region 会直接影响概率的函数
    public int AddRate(long _addRate,int originalRate)//强运-固定增加十点正面倾向成功率
    {
        return (int)_addRate;
    }

    #endregion

    #region 倒计时与堆积触发的函数
    public void DestroySelfCard(string _cardUUID)//死亡事件-该卡牌死亡
    {
        CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(_cardUUID);
        UIManager.Instance.ShowTips(cardMoudle.name + "因为"+ this.name +"死亡");
        if(cardMoudle.id == 20001)
        {
            UIManager.Instance.ShowPanel(PathName.gameOverPanel, UILayer.top, "你因为"+this.name + "死亡");
        }
        GameMoudle.Instance.DestroyHandCardByUUID(_cardUUID);
    }

    public void RemoveThisTag(string _cardUUID)//移除该buff
    {
        CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(_cardUUID);
        UIManager.Instance.ShowTips(cardMoudle.name + "的" + this.name + "消散了");
        GameMoudle.Instance.RemoveCardTags(_cardUUID, new List<int> { id });
    }
    public void AddNewTag(long _tagId,string _cardUUID)
    {
        CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(_cardUUID);
        TagsMoudle newTag = new TagsMoudle((int)_tagId);
        UIManager.Instance.ShowTips(cardMoudle.name + "因为" + this.name + "感到了" + newTag.name);
        GameMoudle.Instance.AddCardTag(_cardUUID, (int)_tagId);
    }
    #endregion

    //反射触发
    public int CheckTagAttrBuff(int _attrValue,string _attrName)
    {
        int value = 0;
        foreach(var item in attrBuffBehavior)
        {
            System.Object[] newArray = (item.param ?? new System.Object[0]).Concat(new object[] { _attrValue ,_attrName}).ToArray();
            value += (int)Until.Apply(this, item.funcName, newArray);
        }
        return value;
    }
    public int CheckTagRateBuff(int _rate)
    {
        int value = 0;
        foreach (var item in rateBuffBehavior)
        {
            System.Object[] newArray = (item.param ?? new System.Object[0]).Concat(new object[] { _rate }).ToArray();
            value += (int)Until.Apply(this, item.funcName, newArray);
        }
        return value;
    }
    public void CheckTagCountDownEvent(string _cardUUID)
    {
        foreach (var item in countDownBehavior)
        {
            System.Object[] newArray = (item.param ?? new System.Object[0]).Concat(new object[] { _cardUUID }).ToArray();
            Until.Apply(this, item.funcName, newArray);
        }
    }
    public void CheckTagStack(string _cardUUID)
    {
        foreach (var item in stackBehavior)
        {
            System.Object[] newArray = (item.param ?? new System.Object[0]).Concat(new object[] { _cardUUID }).ToArray();
            Until.Apply(this, item.funcName, newArray);
        }
    }
}
