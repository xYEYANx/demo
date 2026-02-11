using BehaviourTree;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Remoting.Messaging;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

/// <summary> 
/// 配置管理器（单例）
/// 负责读取JSON配置文件，加载数据到内存，提供查询接口
/// </summary>
/// 
public class ConfigManager : Singleton<ConfigManager> 
{
    public static Dictionary<string, string> configDir = new Dictionary<string, string>()
    {
        //在此添加地址
        {"Cards", "Config/Json/Cards"},
        {"Init","Config/Json/Init"},
        {"Locates","Config/Json/Locates"},
        {"StoryEvent","Config/Json/StoryEvent"},
        {"CardSlot","Config/Json/CardSlot"},
        {"Think","Config/Json/Think"},
        {"SideEvent","Config/Json/SideEvent" },
        {"Tags","Config/Json/Tags" },

        {"Battle","Config/Json/Battle/Battle" },
        {"BattleRoleExtra","Config/Json/Battle/BattleRoleExtra" },
        {"Skill","Config/Json/Battle/Skill" },
        {"Buff","Config/Json/Battle/Buff" },

        {"BalanceEvent","Config/Json/Balance/BalanceEvent" },

        {"BluePrint","Config/Json/BluePrint" },
        {"Shop","Config/Json/Shop" }
    };

    //dynamic类型的数据在使用时有专门的转换函数，不要进行强制类型转换
    public Dictionary<string,Dictionary<int, JObject>> TableList = new Dictionary<string,Dictionary<int, JObject>>();

    //Number：表的下标
    //id：行id
    public JObject GetJsonByID  (string head, int id =1)
    {
        if (TableList[head].TryGetValue(id, out JObject Table))
        {
            
            Debug.Log("当前返回数据类型为:"+Table.GetType());
            return Table;
        }
        return null;
    }
    public Dictionary<int, JObject> GetJson(string head)
    {
        return TableList[head];
    }
    public void ProcessJsonFile(string folderPath, string headStr)
    {
        List<JObject> Alldata = new List<JObject>();
        TextAsset[] jsonDatas = Resources.LoadAll<TextAsset>(folderPath);
        for (int i = 0; i < jsonDatas.Length; i++)
        {
            string jsonContent = jsonDatas[i].text;
            var data = ParseJsonDynamic(jsonContent);
            Alldata.AddRange(data);
        }

        if (Alldata != null)
        {
            //Debug.Log("当前data数据为:" + Alldata[0].GetType());
            StoreDataInDictionary(Alldata, headStr);
        }

    }
    public List<JObject> ParseJsonDynamic(string jsonString)
    {
        try
        {
            return JsonConvert.DeserializeObject<List<JObject>>(jsonString);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Dynamic JSON parsing failed: {e.Message}");
            return null;
        }
    }


    private void StoreDataInDictionary(List<JObject> items,string headStr)
    {
        Dictionary<int, JObject> itemDictionary = new Dictionary<int, JObject>();

        foreach (var item in items)
        {
            int id = (int)item["id"];
            itemDictionary[id] = item;
        }
        TableList[headStr] = itemDictionary;
    }

    public void init() {

        //todo 读文件夹下面所有 json 的方法
        foreach (var item in configDir)
        {
             string path = Path.Combine(Application.dataPath, item.Value);

            //LoadCardJson(path); 
            ProcessJsonFile(item.Value,item.Key);
        }
        Debug.Log("ConfigManager运行了");
    }

    public List<BehaviourFunc>  DealResultActionHandle(JArray action) {
        List<BehaviourFunc> funcList = new List<BehaviourFunc>();
        for (int i= 0;i<action.Count;i++)
        {
            JObject aItem = action[i] as JObject;
            foreach (var value in aItem)
            {
                BehaviourFunc behaviourFunc = new BehaviourFunc(value);
                funcList.Add(behaviourFunc);
            }
        }
        return funcList;
    }

}

