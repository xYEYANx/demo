//using Newtonsoft.Json.Linq;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class BalanceMoudle : Singleton<BalanceMoudle>
//{
//    public static readonly List<string> AttrMesLang = new List<string> { "道法", "俗望", "鬼气", "人伦"};
//    public float difficultyNum = 10.0f;
//    private dynamic eventItem;
//    public void Init() {

        
//    }
//    private dynamic GetRandomItem() {
//        Dictionary<int, JObject> config = ConfigManager.Instance.GetJson("BalanceEvent");
//        if (config != null && config.Count > 0)
//        {
//            // 1. 获取所有键的集合（转成数组方便通过索引访问）
//            int[] keys = new int[config.Count];
//            config.Keys.CopyTo(keys, 0);

//            // 2. 生成随机索引（0 到 集合长度-1）
//            System.Random random = new System.Random(); // 注意：不要在循环内重复创建 Random，否则可能生成重复值
//            int randomIndex = random.Next(0, keys.Length);

//            // 3. 获取随机键和对应的值
//            int randomKey = keys[randomIndex];
//            dynamic randomValue = config[randomKey];

//            // 此时 randomKey 是随机键，randomValue 是对应的值，即你要的随机 item
//            // Console.WriteLine($"随机获取的键：{randomKey}，值：{randomValue}");
//            return randomValue;
//        }
//        else
//        {
//            return null;
//            // Console.WriteLine("配置字典为空或未加载成功");
//        }
//    }
    
//    public void OnGotoNextRound() {
//        //todo
//        eventItem = GetRandomItem();
//        UIManager.Instance.ShowPanel(PathName.blanceView, UILayer.panel, eventItem);
//    }

//    public void ChoseItem(int index) 
//    {
//        Until.DealResultActionHandle(eventItem.option[index].action, this);
//    }

//    public float GetDifficultyNum() {
//        return GameMoudle.Instance.dayTime * difficultyNum;
//    }


//    #region 反射方法

//    public void ChangeBalanceAttr(long renlun,long guiqi,long daofa,long suwang) 
//    {

//        float num = GetDifficultyNum();
//        GameMoudle.Instance.ChangeBalanceAttr((float)renlun * num, (float)guiqi * num, (float)daofa * num, (float)suwang * num);
//    }

//    #endregion
//}
