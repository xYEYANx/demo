//using BehaviourTree;
//using Newtonsoft.Json.Linq;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using System.Xml.Linq;
//using Unity.VisualScripting;
//using UnityEngine;


//public enum BattleRoleType
//{
//    hero,
//    monster
//}

//public enum BattleRoleState
//{
//   alive,
//   die
//}


//public class BattleRoleModule
//{

//    public string name;

//    public BattleRoleType type = BattleRoleType.monster;
//    public BattleRoleState state = BattleRoleState.alive;

//    public string uuid;
//    public float attack;
//    public float maxHp;
//    public float speedRatio;

//    public float hp;
//    public float skillProgress;
//    public float maxProgress = 100;

//    public BattleSkillModule skill = null;

//    public List<BattleBuffModule> buffs = new List<BattleBuffModule>();
//    //����Ӣ��
//    public BattleRoleModule(string uuid)
//    {
//        CardMoudle card = GameMoudle.Instance.GetCardMoudleByUUID(uuid);

//        if (card == null) {
//            Debug.Log("�Ҳ�����Ӧ����" + uuid);
//            return;
//        }

//        dynamic battleRoleExtra = ConfigManager.Instance.GetJsonByID("BattleRoleExtra", card.id);
//        this.uuid = Guid.NewGuid().ToString();
//        skill = new BattleSkillModule((int)battleRoleExtra.skill,this);
//        type = BattleRoleType.hero;
//        attack = card.GetAttrValue("power");
//        maxHp = card.GetAttrValue("health");
//        speedRatio = card.GetAttrValue("speed");
//        name = card.name;

//        hp = maxHp;
//        skillProgress = 0;

//    }
//    //�������
//    public BattleRoleModule(int cardID) {
//        dynamic config = ConfigManager.Instance.GetJsonByID("Cards", cardID);
//        if (config == null)
//        {
//            Debug.Log("�Ҳ�����Ӧ����" + cardID);
//            return;
//        }
//        dynamic battleRoleExtra = ConfigManager.Instance.GetJsonByID("BattleRoleExtra", (int)config.id);
//        skill = new BattleSkillModule((int)battleRoleExtra.skill,this);
//        uuid = Guid.NewGuid().ToString();
//        type = BattleRoleType.monster;
//        attack = config.power;
//        maxHp = config.health;
//        speedRatio = config.speed;
//        name = config.name;

//        hp = maxHp;
//        skillProgress = 0;
//    }

//    public void UpdateSkill() {
//        if (state == BattleRoleState.die) return;
//        skillProgress += speedRatio* GetBuffSpeedRatio();
//        if (skillProgress >= maxProgress) {
//            skillProgress = 0;
//            UpdateNegativeBuff();
//            Attack();
//        }
//    }
//    #region buff
//    //攻击之前 结算 升上的buff伤害 结算增益效果
//    public void UpdateNegativeBuff() {
//        float attackBuffDamage = GetBuffHpGetHpChange();
//        BeAttack(attackBuffDamage);
//        for (int i = 0; i < buffs.Count; i++) {
//            BattleBuffModule buff = buffs[i];
//            buff.UpdateNegativeBuff();
//        }
//    }

//    public void AddBuff(JArray buffList)
//    {

//        for (int i = 0; i < buffList.Count; i++)
//        {
//            JToken aItem = buffList[i];
//            string buffID = aItem["buffID"].Value<string>();
//            float roundNum = aItem["round"].Value<float>();
//            float damage = aItem["damage"].Value<float>();
//            BattleBuffModule extBuff = GetBuffByBuffID(buffID);
//            if (extBuff == null)
//            {
//                //todo 重复的buff 
//                buffs.Add(new BattleBuffModule(buffID, roundNum, damage, this));
//            }
//            else {
//                extBuff.rebuild(roundNum, damage);
//            }
//        }
//    }

//    public BattleBuffModule GetBuffByBuffID(string buffID) {
//        return buffs.Find(item =>  item.buffID == buffID );
//    }
//    public void RemoveBuffByUuid(string uuid)
//    {
//        BattleBuffModule buff = buffs.Find(item => item.uuid == uuid);
//        if (buff == null)
//        {
//            Debug.Log("RemoveBuff id is null:" + buff);
//            return;
//        }
//        buffs.Remove(buff);
//        //todo....

//    }

//    public float GetBuffSpeedRatio()
//    {
//        float ratio = 1f;
//        for (int i = 0; i < buffs.Count; i++)
//        {
//            BattleBuffModule buff = buffs[i];
//            ratio *= buff.GetSpeedRatio();
//        }
//        return ratio;
//    }

//    public float GetBuffHpGetHpChange()
//    {
//        float ratio = 0f;
//        for (int i = 0; i < buffs.Count; i++)
//        {
//            BattleBuffModule buff = buffs[i];
//            ratio -= buff.GetHpChange();
//        }
//        return ratio;
//    }
//    #endregion 

//    public void BeAttack(float damageNum) {
//        if (state == BattleRoleState.die) return;
//        hp -= damageNum;
//        if (hp <= 0)
//        {
//            hp = 0;
//            Die();
//        }else if(hp>=maxHp) 
//        {
//            hp = maxHp;
//        }
//        EventCenter.Instance.EventTrigger<dynamic>(EventConfig.ROLEBEATTCK, new { uuid = uuid, damageNum = damageNum });
//    }
//    public void Die() {
//        state = BattleRoleState.die;
//    }
//    public void Attack() {
//        List<BattleRoleModule> targetList = skill.FindTarget();
//        for (int i = 0; i < targetList.Count; i++)
//        {
//            BattleRoleModule target = targetList[i];
//            target.BeAttack(skill.GetSkillDamage());
//            target.AddBuff(skill.GetBuff());
//        }
//        AddBuff(skill.GeSelfBuff());
//        //todo 
//        EventCenter.Instance.EventTrigger<string>(EventConfig.ROLEATTCK, uuid);
//    }

//}
