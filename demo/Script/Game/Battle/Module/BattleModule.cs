//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.U2D.IK;


//public enum BattleResult {
//    heroWin,
//    monsterWin
//}
//public class BattleModule : Singleton<BattleModule>
//{
//    public int battleID;
//    public List<BattleRoleModule> heroList = new List<BattleRoleModule>();
//    public List<BattleRoleModule> monsterList = new List<BattleRoleModule>();
//    public BattleResult lastResult;

//    public void Init()
//    {
       
//    }

//    private List<BattleRoleModule> GetHeroInCardSlot(Dictionary<int, CardSlotMoudle> cardSlot) {
//        List<BattleRoleModule> outList = new List<BattleRoleModule>();
//        foreach (var item in cardSlot) {
//            CardSlotMoudle cardSlotMoudle = item.Value;
//            string cardUUID = cardSlotMoudle.cardUUID;
//            if (cardUUID != "") {
//                outList.Add(new BattleRoleModule(cardUUID));

//            }
//        }
//        return outList;
//    }
//    private List<BattleRoleModule> GetHeroByUUID(List<string> cardUUID)
//    {
//        List<BattleRoleModule> outList = new List<BattleRoleModule>();
//        foreach (var item in cardUUID)
//        {
//            if (item != "")
//            {
//                outList.Add(new BattleRoleModule(item));

//            }
//        }
//        return outList;
//    }
//    private List<BattleRoleModule> GetMonsterInConfg(int battleID)
//    {
//        List<BattleRoleModule> outList = new List<BattleRoleModule>();
//        var config = ConfigManager.Instance.GetJsonByID("Battle", battleID);
//        if (config == null)
//        {
//            Debug.Log("没有对应的表格" + battleID);
//            return outList;
//        }

//        for (int i = 0; i < config.monsterId.Count; i++) {
//            int monsterId = config.monsterId[i];
//            outList.Add(new BattleRoleModule(monsterId));
//        }
//        return outList;
//    }


//    public void StartBattle(int battleID,Dictionary<int, CardSlotMoudle> cardSlot) {
//        monsterList = GetMonsterInConfg(battleID);
//        if (monsterList.Count == 0) {
//            Debug.Log("没有对应敌人");
//            return;
//        }
//        heroList = GetHeroInCardSlot(cardSlot);
//        if (heroList.Count == 0) {
//            Debug.Log("没有对应英雄");
//            return;
//        }
//        //todo BATTLE START
//        UIManager.Instance.ShowPanel(PathName.battlePanel);
//        EventCenter.Instance.EventTrigger(EventConfig.STARTBATTLE);
//    }
//    public void StartBattleInSideEvent(int battleID, List<string> cardsUUID)
//    {
//        monsterList = GetMonsterInConfg(battleID);
//        if (monsterList.Count == 0)
//        {
//            Debug.Log("没有对应敌人");
//            return;
//        }
//        heroList = GetHeroByUUID(cardsUUID);
//        if (heroList.Count == 0)
//        {
//            Debug.Log("没有对应英雄");
//            return;
//        }
//        //todo BATTLE START
//        UIManager.Instance.ShowPanel(PathName.battlePanel);
//        EventCenter.Instance.EventTrigger(EventConfig.STARTBATTLE);
//    }

//    public List<BattleRoleModule> GetRoleList() {
//        List<BattleRoleModule> roleList = new List<BattleRoleModule>(heroList); // 先添加 listA 的所有元素
//        roleList.AddRange(monsterList); // 再添加 listB 的所有元素
//        return roleList;
//    }

//    public void UpdateSkill() {
//        for (int i = 0; i < heroList.Count; i++)
//        {
//            heroList[i].UpdateSkill();
//        }

//        for (int j = 0; j < monsterList.Count; j++)
//        {
//            monsterList[j].UpdateSkill();
//        }

//        CheckBattleOver();
//    }
//    public void CheckBattleOver() {
//        BattleRoleModule hero =  heroList.Find((item) => item.state == BattleRoleState.alive);
//        if (hero == null) 
//        {
//            lastResult = BattleResult.monsterWin;
//            EventCenter.Instance.EventTrigger<BattleResult>(EventConfig.OVERBATTLE, BattleResult.monsterWin);
//            return;
//        }
//        BattleRoleModule monster = monsterList.Find((item) => item.state == BattleRoleState.alive);
//        if (monster == null)
//        {
//            lastResult = BattleResult.heroWin;
//            EventCenter.Instance.EventTrigger(EventConfig.OVERBATTLE, BattleResult.heroWin);
//            return;
//        }
//    }


    
//}
