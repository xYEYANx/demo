//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;

//public class BattleSlotItem : MonoBehaviour
//{
//    public Image cardBack;
//    public TextMeshProUGUI hpNum;
//    public TextMeshProUGUI cardName;
//    public TextMeshProUGUI skillName;
//    public Slider sliderMp;
//    public Slider sliderHp;
//    private Animation ani;
//    private BattleRoleModule data =null;
//    public GameObject damageNumPrefab;
//    // Start is called before the first frame update
//    void Start()
//    {
//        ani = GetComponent<Animation>();
        
//        EventCenter.Instance.AddEventListener<dynamic>(EventConfig.ROLEBEATTCK, BeAttackAnimation);
//        EventCenter.Instance.AddEventListener<string>(EventConfig.ROLEATTCK, AttackAnimation);
//    }
//    private void OnDestroy()
//    {
//        EventCenter.Instance.RemoveEventListener<dynamic>(EventConfig.ROLEBEATTCK, BeAttackAnimation);
//        EventCenter.Instance.RemoveEventListener<string>(EventConfig.ROLEATTCK, AttackAnimation);
//    }

//    public void refreshCard(BattleRoleModule data) {
//        this.data = data;
//        cardName.text = data.name;
//        hpNum.text = data.hp + "/" + data.maxHp;
//        skillName.text = data.skill.GetSkillName();
//        sliderHp.value = data.hp / (float)data.maxHp;
//        sliderMp.value = data.skillProgress/ (float)data.maxProgress;
       
//    }

//    void BeAttackAnimation(dynamic param) {
//        if (data == null) return;
//        if (data.uuid != param.uuid) return;
//        ani.Play("RoleBeAttack");
//        GameObject damageNum = ObjectPool.Instance.GetInstantiate(damageNumPrefab, transform);
//        damageNum.GetComponent<DamageNum>().refreshDamage(param.damageNum);
//    }

//    void AttackAnimation(string uuid) 
//    {
//        if (data == null) return;
//        if (data.uuid != uuid) return;
//        ani.Play("RoleAttack");
//    }


//    // Update is called once per frame
//    void Update()
//    {
        
//    }
//}
