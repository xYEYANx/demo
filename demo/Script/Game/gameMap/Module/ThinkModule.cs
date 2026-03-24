using BehaviourTree;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThinkModule 
{

   
    public Dictionary<int, JObject> thinkConfig;
    public List<CardSlotMoudle> slotMoudles = new List<CardSlotMoudle>();
    public List<int> thinkedList = new List<int>();
    public ThinkModule() {
        thinkConfig = ConfigManager.Instance.GetJson("Think");
        CardSlotMoudle slotMoudle1 = new CardSlotMoudle(490001);
        CardSlotMoudle slotMoudle2 = new CardSlotMoudle(490002);
        CardSlotMoudle slotMoudle3 = new CardSlotMoudle(490003);
        CardSlotMoudle slotMoudle4 = new CardSlotMoudle(490004);
        slotMoudles.Add(slotMoudle1);
        slotMoudles.Add(slotMoudle2);
        slotMoudles.Add(slotMoudle3);
        slotMoudles.Add(slotMoudle4);
    }
    //todo 根据输入 选择牌型
    public int GetThinkIdByInput(List<int> inputCard) {
        JObject outConfig = null;
        List<int> output = new List<int>();
        foreach (var item in thinkConfig)
        {
            var config = item.Value;
            int id = (int)config["id"];
            List<int> inCard = config["inCard"].ToObject<List<int>>();

            if (Until.ContainsSubset(inputCard, inCard))
            {
                if (!thinkedList.Contains(id) && (inCard.Count < output.Count || output.Count == 0))
                {
                    output = inCard;
                    outConfig = config;
                }

            }
        }
        return outConfig!=null?(int)outConfig["id"]:0;
    }
    // 选出 满足需求的最短的配置
    public JObject GetMinThinkByInput(List<int> inputCard) {
        JObject outConfig = null;
        List<int> output = new List<int>();
        foreach(var item in thinkConfig) {
            var config = item.Value;
            int id = (int)config["id"];
            List<int> inCard = config["inCard"].ToObject<List<int>>();

            if (Until.ContainsSubset(inCard, inputCard)) {
                if (!thinkedList.Contains(id)&&(inCard.Count < output.Count||output.Count==0))
                {
                    output = inCard;
                    outConfig = config;
                }
              
            }
        }
        return outConfig;
    }

    //玩家点确认之后的行为 并且记录
    public void ConfirmByThinkID(int thinkID) {
        var config = thinkConfig[thinkID];
        if (config == null) {
            Debug.Log("找不到think配置：" + thinkID);
            return;
        }
        //todo  .....进行行为 config.result

        List<BehaviourFunc> funcList = ConfigManager.Instance.DealResultActionHandle((JArray)config["result"]);
        foreach (BehaviourFunc func in funcList) {
            func.CallVoidFunc(GameMoudle.Instance);
        }
        //**************************************
        thinkedList.Add(thinkID);
    }

    public string GetThinkInfo(int thinkID)
    {
        var config = thinkConfig[thinkID];
        string info = (string)config["info"];
        return info;
    }
}
