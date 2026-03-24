using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;


public class SaveDate
{
    public string userName = "";
    public string saveTime = "";
    public string gameTimeData = "";

    public string balanceAttrData = "";
    public string dayTimeDate = "";
    public string dayOrNightDate = "";
    public string sideEventDate = "";
    public string handCardData = "";
    public string locateDate = "";
    public string thinkData = "";
    public string readyMoudleDate = "";
    public string oldStoryListDate = "";
    public string oftenStoryOpenDate = "";
    public string commodityListDate = "";

    public SaveDate() { }
}
public class SaveManager : Singleton<SaveManager>
{
    //存档路径（硬编码）
    public string savePath = Path.Combine(Application.persistentDataPath,"Save");
    //存档名称 (硬编码）
    public string saveName = "saveDate";
    //设置文件名称
    public string settingName = "setting";

    public SaveDate saveDate = new SaveDate();
    public string saveDateStr = "";

    public void Save(int saveNumber)
    {
        // ================================
        // 1. 确保存档文件夹存在
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
            Debug.Log($"创建存档文件夹: {savePath}");
        }
        // ================================
        saveDate.userName = JsonConvert.SerializeObject(GameMoudle.Instance.YourName);
        saveDate.saveTime = JsonConvert.SerializeObject(DateTime.Now.ToString());
        saveDate.gameTimeData = JsonConvert.SerializeObject(GameMoudle.Instance.gameTime);
        saveDate.balanceAttrData = JsonConvert.SerializeObject(GameMoudle.Instance.balanceAttrList);
        saveDate.dayTimeDate = JsonConvert.SerializeObject(GameMoudle.Instance.dayTime);
        saveDate.dayOrNightDate = JsonConvert.SerializeObject(GameMoudle.Instance.dayOrNight);
        saveDate.sideEventDate = JsonConvert.SerializeObject(GameMoudle.Instance.sideEvents);
        saveDate.handCardData = JsonConvert.SerializeObject(GameMoudle.Instance.handCards);
        saveDate.locateDate = JsonConvert.SerializeObject(GameMoudle.Instance.locates);
        saveDate.thinkData = JsonConvert.SerializeObject(GameMoudle.Instance.think);
        saveDate.readyMoudleDate = JsonConvert.SerializeObject(GameMoudle.Instance.readyMoudle);
        saveDate.oldStoryListDate = JsonConvert.SerializeObject(GameMoudle.Instance.oldStory);
        saveDate.oftenStoryOpenDate = JsonConvert.SerializeObject(GameMoudle.Instance.oftenStory);
        saveDate.commodityListDate = JsonConvert.SerializeObject(GameMoudle.Instance.commodityList);
        saveDateStr = JsonConvert.SerializeObject(saveDate);

        //存储槽位saveNumber 1-10
        string truePath = Path.Combine(savePath, saveName + saveNumber.ToString() + ".json"); //获取存档名称

        // ================================
        try
        {
            System.IO.File.WriteAllText(truePath, saveDateStr);
            UnityEngine.Debug.Log($"存档成功！路径: {truePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"存档失败: {e.Message}");
            throw; // 重新抛出异常，以便上层处理
        }
        // ================================
    }
    public void Load(int saveNumber)
    {
        var truePath = Path.Combine(savePath, saveName + saveNumber.ToString() + ".json");//获取存档名称
        if (File.Exists(truePath))
        {
            saveDateStr = File.ReadAllText(truePath);
            saveDate = JsonConvert.DeserializeObject<SaveDate>(saveDateStr);
        }
        else
        {
            Debug.Log("读档出错！");
            return;
        }
        var userName = JsonConvert.DeserializeObject<string>(saveDate.userName);
        var gameTime = JsonConvert.DeserializeObject<float>(saveDate.gameTimeData);
        var balanceAttr = JsonConvert.DeserializeObject<List<float>>(saveDate.balanceAttrData);
        var dayTime = JsonConvert.DeserializeObject<int>(saveDate.dayTimeDate);
        var dayOrNight = JsonConvert.DeserializeObject<DayOrNight>(saveDate.dayOrNightDate);
        var sideEvents = JsonConvert.DeserializeObject<List<SideEventMoudle>>(saveDate.sideEventDate);
        var handCards = JsonConvert.DeserializeObject<List<CardMoudle>>(saveDate.handCardData);
        var locates = JsonConvert.DeserializeObject<List<LocateMoudle>>(saveDate.locateDate);
        var think = JsonConvert.DeserializeObject<ThinkModule>(saveDate.thinkData);
        var readyMoudle = JsonConvert.DeserializeObject<ReadyMoudle>(saveDate.readyMoudleDate);
        var oldStoryList = JsonConvert.DeserializeObject<Dictionary<int, bool>>(saveDate.oldStoryListDate);
        var oftenStory = JsonConvert.DeserializeObject<Dictionary<string, bool>>(saveDate.oftenStoryOpenDate);
        var commodityList = JsonConvert.DeserializeObject<Dictionary<string, List<Commodity>>>(saveDate.commodityListDate);
        GameMoudle.Instance.YourName = userName;
        GameMoudle.Instance.gameTime = gameTime;
        GameMoudle.Instance.balanceAttrList = balanceAttr;
        GameMoudle.Instance.dayTime = dayTime;
        GameMoudle.Instance.dayOrNight = dayOrNight;
        GameMoudle.Instance.sideEvents = sideEvents;
        GameMoudle.Instance.handCards = handCards;
        GameMoudle.Instance.locates = locates;
        GameMoudle.Instance.think = think;
        GameMoudle.Instance.readyMoudle = readyMoudle;
        GameMoudle.Instance.oldStory = oldStoryList;
        GameMoudle.Instance.oftenStory = oftenStory;
        GameMoudle.Instance.commodityList = commodityList;

        EventCenter.Instance.EventTrigger(EventConfig.REFRESHLOCATE);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHBALANCEATTR);
    }

    //检测存档位
    public SaveDate LoadInfo(int saveNumber)
    {
        var truePath = Path.Combine(savePath, saveName + saveNumber.ToString() + ".json");//获取存档名称
        if (File.Exists(truePath))
        {
            string str = File.ReadAllText(truePath);
            var data = JsonConvert.DeserializeObject<SaveDate>(str);
            if (str.Length > 30)
            {
                try
                {
                    return data;
                }
                catch
                {
                    return null;
                }
            }
        } 
        return null;
    }

    //保存设置数据
    public void SaveSetting(SettingModel settingModel)
    {
        //确保存档文件夹存在
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
            Debug.Log($"创建存档文件夹: {savePath}");
        }

        string settingFileTxt = JsonConvert.SerializeObject(settingModel);

        //设置文件存储
        string truePath = Path.Combine(savePath, settingName + ".json");
        // ================ 存储开始 ================
        try
        {
            System.IO.File.WriteAllText(truePath, settingFileTxt);
            UnityEngine.Debug.Log($"存档成功！路径: {truePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"存档失败: {e.Message}");
            throw; // 重新抛出异常，以便上层处理
        }
        // ================ 存储结束 ================
    }

    //读取设置数据
    public SettingModel LoadSetting()
    {
        var truePath = Path.Combine(savePath, settingName + ".json");//获取存档名称
        string settingFileTxt;
        SettingModel settingData = null;
        if (File.Exists(truePath))
        {
            settingFileTxt = File.ReadAllText(truePath);
            settingData = JsonConvert.DeserializeObject<SettingModel>(settingFileTxt);
        }
        else
        {
            Debug.Log("读档出错！");
            return null;
        }

        return settingData;
    }
}
