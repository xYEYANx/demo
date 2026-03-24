using BehaviourTree;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSlotMoudle
{
    public int id;
    public string slotTypeURL = "Sprite/CardSlot/Person";
    //类型
    public JObject condition;

    public string message;

    public string slotUUID;
    public string cardUUID = "";

    //线路事件卡槽初始化
    public CardSlotMoudle(int cardSlotID) {
        var config = ConfigManager.Instance.GetJsonByID("CardSlot", cardSlotID);
        slotUUID  = Guid.NewGuid().ToString();
        id = (int)config["id"];
        slotTypeURL = (string)config["slotTypeURL"];
        message = (string)config["message"];
        condition = (JObject)config["condition"];//new BehaviourNode(config.condition,this);
    }
    //常驻事件卡槽初始化
    public CardSlotMoudle(int cardSlotID,string message)
    {
        this.id = cardSlotID;
        slotUUID = Guid.NewGuid().ToString();
        this.message = message;
        condition = null;
    }
    public CardSlotMoudle() { }

    public void PushCardID(string uuid) {
        this.cardUUID = uuid;
    }
    public void ResetCardUUID()
    {
        cardUUID = "";
    }
}
