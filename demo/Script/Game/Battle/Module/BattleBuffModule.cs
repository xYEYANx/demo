//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class BattleBuffTag
//{
//    public static string speed = "speed";
//    public static string health = "health";

//}
////变成基类
//public class BattleBuffModule
//{
//    public string buffID;
//    public float roundNum;
//    public float damage;
//    public string uuid;
//    private BattleRoleModule battleRole;
//    public BattleBuffModule(string buffID, float roundNum, float damage,BattleRoleModule battleRole)
//    {
//        this.buffID = buffID;
//        this.roundNum = roundNum;
//        this.damage = damage;
//        this.uuid = Guid.NewGuid().ToString();
//        this.battleRole = battleRole;
//    }

//    public void rebuild(float roundNum, float damage) {
//        this.roundNum = roundNum;
//        if (buffID == BattleBuffTag.speed)
//        {
//            this.damage = damage;
//        }
//        else if (buffID == BattleBuffTag.health) 
//        {
//            this.damage += damage;
//        }
//    }


//    public float GetSpeedRatio() {
//        if (buffID == BattleBuffTag.speed) {
//            return damage;
//        }

//        return 1f;
    
//    }
//    public float GetHpChange()
//    {
//        if (buffID == BattleBuffTag.health)
//        {
//            return damage;
//        }

//        return 0f;
//    }


//    public void UpdateNegativeBuff() {
//        if (buffID == BattleBuffTag.health|| buffID == BattleBuffTag.speed)
//        {
//            this.roundNum--;
//            if (this.roundNum <= 0)
//            {
//                battleRole.RemoveBuffByUuid(uuid);
//            }
//        }
//    }
//}
