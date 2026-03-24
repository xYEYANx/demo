//using BehaviourTree;
//using Newtonsoft.Json.Linq;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using Unity.VisualScripting.FullSerializer;
//using UnityEngine;


//public class BattleSkillFindTargetType
//{
//    public static string hpLow = "hpLow";
//    public static string hpHigh = "hpHigh";

//}

//public class BattleSkillFindTargetZone
//{
//    public static string self = "self";
//    public static string target = "target";

//}
//public class BattleSkillModule
//{

//    public BattleRoleModule proto = null;
//    public dynamic config = null;
//    public BattleSkillModule(int skillId, BattleRoleModule proto) {
//        config = ConfigManager.Instance.GetJsonByID("Skill",skillId);
//        this.proto = proto;
//    }


//    public List<BattleRoleModule> FindTarget()
//    {
//        List<BattleRoleModule> outTarget = new List<BattleRoleModule>();
//        List<BattleRoleModule> targetList = new List<BattleRoleModule>();
//        if (proto.type == BattleRoleType.hero)
//        {
//            if (config.findTargetZone == BattleSkillFindTargetZone.self)
//            {
//                targetList = BattleModule.Instance.heroList;
//            }
//            else if(config.findTargetZone == BattleSkillFindTargetZone.target)
//            {
//                targetList = BattleModule.Instance.monsterList;
//            }
//        }
//        else if (proto.type == BattleRoleType.monster)
//        {
//            if (config.findTargetZone == BattleSkillFindTargetZone.self)
//            {
//                targetList = BattleModule.Instance.monsterList;
//            }
//            else if (config.findTargetZone == BattleSkillFindTargetZone.target)
//            {
//                targetList = BattleModule.Instance.heroList;
//            }
//        }
//        //�ҵ�Ѫ�����ٵĵ���

//        targetList = targetList.Where(item => item.state == BattleRoleState.alive).ToList();
//        if (config.findTargetType == BattleSkillFindTargetType.hpLow)
//        {
//            targetList.Sort((H1, H2) => H1.hp.CompareTo(H2.hp));
//        }
//        else if (config.findTargetType == BattleSkillFindTargetType.hpHigh) 
//        {
//            targetList.Sort((H1, H2) => H2.hp.CompareTo(H1.hp));
//        }
//        int findCount = Mathf.Min((int)config.findTargetCount,targetList.Count);
//        outTarget = targetList.Take(findCount).ToList();
//        return outTarget;
//    }

//    public JArray GetBuff()
//    {
//        JArray buffList = config.addBuffId;

//        return buffList;

//    }
//    public JArray GeSelfBuff()
//    {
//        JArray buffList = config.addSelfBuffId;

//        return buffList;

//    }

//    public float GetSkillDamage() {

//        return (float)config.damage;
//    }

//    public string GetSkillName() {
//        return config.name;
//    }
//}
