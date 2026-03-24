using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AnimType
{
    AnimCardIdle,
    AddCardMod,
    RemoveCardMod,
    AddTagMod,
    RemoveTagMod,
    AddAttr,
    ChangeGlobalAttr
}
public class AnimCardMoudle
{
    public AnimType animType;
    public List<string> cardsUUID;
    public List<int> addCardsId;
    public string tagInfo;
    public List<int> number;

    public string attrName;
    public int attrValue;

    public List<int> globalAttrNumber;
    public List<int> changeNumber;

    //添加卡牌+删除卡牌+添加标签+删除标签 动画模组
    public AnimCardMoudle(AnimType animType, List<string> cardsUUID, List<int> addCardsId, string tagInfo, List<int> number)
    {
        this.animType = animType;
        this.cardsUUID = cardsUUID;
        this.addCardsId = addCardsId;
        this.tagInfo = tagInfo;
        this.number = number;
        attrName = string.Empty;
        attrValue = 0;
    }

    //增加属性的动画模组
    public AnimCardMoudle(AnimType animType, List<string> cardsUUID,string attrName, int attrValue)
    {
        this.animType = animType;
        this.cardsUUID = cardsUUID;
        this.addCardsId = new List<int>();
        this.tagInfo = "";
        this.number = new List<int>();
        this.attrName = attrName;
        this.attrValue = attrValue;
    }

    //增加全局属性的动画模组
    public AnimCardMoudle(AnimType animType,List<int> globalAttrNumber,List<int> changeNumber)
    {
        this.animType = animType;
        this.globalAttrNumber = globalAttrNumber;
        this.changeNumber = changeNumber;
    }
    public AnimCardMoudle() { }
}