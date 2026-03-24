//using System.Collections;
//using System.Collections.Generic;
//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.UI;

//public class BattlePlane : UIBase
//{
//    // Start is called before the first frame update
//    public GameObject[] selfHeros;
//    public GameObject[] otherHeros;
//    public Sprite[] speedBtnSpr;
//    public Image speedBtnImage;
//    public GameObject endWin;
//    public GameObject endLose;

//    private float gameSpeedNum = 0f;
//    private float interval = 1f; // ��ʱ���ڣ��룩
//    private float timer = 0f;   // �ۼ�ʱ��
//    private bool isStartBattle = false;
//    private Animation ani;

//    void Start()
//    {
//        endWin.SetActive(false);
//        endLose.SetActive(false);
//        RefreshBattle();
//        ani = GetComponent<Animation>();
//        EventCenter.Instance.AddEventListener<BattleResult>(EventConfig.OVERBATTLE, BattleOver);
//    }
//    private void OnDestroy()
//    {
//        EventCenter.Instance.RemoveEventListener<BattleResult>(EventConfig.OVERBATTLE, BattleOver);
//    }

//    public void startBattle() {
//        isStartBattle = true;
//    }
//    public void endBattle()
//    {
//        isStartBattle = false;
//    }

//    void RefreshBattle() {
//        List<BattleRoleModule> heroList = BattleModule.Instance.heroList;
//        List<BattleRoleModule> monsterList = BattleModule.Instance.monsterList;

//        for (int i = 0; i < selfHeros.Length; i++)
//        {

//            BattleRoleModule data = Until.GetValueOrNull(heroList, i);

//            GameObject selfHero = selfHeros[i];
//            BattleSlotItem srcipt = selfHero.GetComponent<BattleSlotItem>();
//            if (data != null && data.state == BattleRoleState.alive)
//            {
//                selfHero.SetActive(true);
//                srcipt.refreshCard(data);
//            }
//            else
//            {
//                selfHero.SetActive(false);
//            }

//        }

//        for (int j = 0; j < otherHeros.Length; j++)
//        {
//            BattleRoleModule data = Until.GetValueOrNull(monsterList, j); ;
//            GameObject otherHero = otherHeros[j];
//            BattleSlotItem srcipt = otherHero.GetComponent<BattleSlotItem>();
//            if (data != null && data.state == BattleRoleState.alive)
//            {
//                otherHero.SetActive(true);
//                srcipt.refreshCard(data);
//            }
//            else
//            {
//                otherHero.SetActive(false);
//            }
//        }
//    }
//    void UpdateAttack() {
//        BattleModule.Instance.UpdateSkill();
//        RefreshBattle();
//    }

//    public void OnClickSpeedBtn()
//    {
//        gameSpeedNum++;
//        gameSpeedNum %= 3;
//        speedBtnImage.sprite = speedBtnSpr[(int)gameSpeedNum];
//        speedBtnImage.SetNativeSize();
//    }

//    public void OnClickRunAawayBtn()
//    {
//        //BattleOver(BattleResult.monsterWin);
//        EventCenter.Instance.EventTrigger<BattleResult>(EventConfig.OVERBATTLE, BattleResult.monsterWin);
//    }

//    void BattleOver(BattleResult result) {
//        if (!isStartBattle) return;
//        endBattle();
//        if (result == BattleResult.heroWin)
//        {
//            ani.Play("endBannerWin");
//        }
//        else 
//        {
//            ani.Play("endBannerLoss");
//        }
//    }
//    public void BattleOverAniCallBack() {

        
//        UIManager.Instance.ShowPanel(PathName.battleResultPanel,UILayer.top);
//    }

//    void UpdateBattle() {
//        if (!isStartBattle) return;
//        // �ۼ�֡ʱ�䣨Time.deltaTime Ϊ��һ֡����ǰ֡��ʱ��
//        timer += Time.deltaTime;
//        // �ﵽ�趨ʱ��
//        if (timer >= interval / (gameSpeedNum + 1))
//        {
//            // ִ�ж�ʱ�߼�
//            UpdateAttack();
//            // ���ö�ʱ��������ѭ��ִ�У������˾䣻��ֻ��ִ��һ�Σ�ע�ʹ˾䣩
//            timer = 0f;
//        }
//    }
//    // Update is called once per frame
//    void Update()
//    {

//        UpdateBattle();
       
//    }
//}
