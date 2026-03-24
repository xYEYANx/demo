using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EventRollPanel : UIBase, IPointerClickHandler
{
    public Animator anim { get; private set; }
    public TextMeshPro diceNumber;
    public TextMeshProUGUI rateInfo;
    public TextMeshProUGUI roolInfo;
    public SideEventMoudle sideEventMoudle;
    bool clicked = false;
    bool isAnimEnd = false;

    public override void SetData<T>(T data)
    {
        sideEventMoudle = data as SideEventMoudle;
        sideEventMoudle.DealAtOnce();//执行方法
        SetEventRollPanel();
    }
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("clicked = " + clicked);
        if (clicked == false) {
            Debug.Log("开始动画");

            //播放音效
            SoundManager.instance.PlayButtonClick("NormalClick");

            //GameMoudle.Instance.SideEventDealAtOnce(sideEventMoudle.id);
            //sideEventMoudle.DealAtOnce();//执行方法
            SetEventRollPanel();//重设数据
            StartCoroutine(SetAnim());//播放动画
            clicked = true;
        }

        if(isAnimEnd)
        {
            //播放音效
            SoundManager.instance.PlayButtonClick("NormalClick");
            DoNextThing();
        }
    }

    public void SetEventRollPanel()
    {
        diceNumber.text = sideEventMoudle.roolNumber.ToString();//设置骰子数字
        rateInfo.text = "当前成功率：" + sideEventMoudle.rate + "%";
        if (sideEventMoudle.rollResult == RollResult.bigSuccess)
            roolInfo.text = "当前成果：\n" + sideEventMoudle.rate.ToString() + " > 3 × " + sideEventMoudle.roolNumber.ToString();
        else if(sideEventMoudle.rollResult == RollResult.success)
        {
            roolInfo.text = "当前成果：\n" + sideEventMoudle.rate.ToString() + " > 2 × " + sideEventMoudle.roolNumber.ToString();
        }
        else if (sideEventMoudle.rollResult == RollResult.littleSuccess)
        {
            roolInfo.text = "当前成果：\n" + sideEventMoudle.rate.ToString() + " > " + sideEventMoudle.roolNumber.ToString();
        }
        else if (sideEventMoudle.rollResult == RollResult.fail)
        {
            roolInfo.text = "当前成果：\n" + sideEventMoudle.rate.ToString() + " < " + sideEventMoudle.roolNumber.ToString();
        }
    }
    public IEnumerator SetAnim()
    {
        yield return new WaitForSeconds(0.2f);
        Debug.Log("播放动画");
        if(sideEventMoudle.rollResult == RollResult.bigSuccess)
        {
            anim.SetBool("bigSuccess",true);
            anim.SetBool("success", false);
            anim.SetBool("littlesuccess", false);
            anim.SetBool("fail", false);
        }
        else if (sideEventMoudle.rollResult == RollResult.success)
        {
            anim.SetBool("bigSuccess", false);
            anim.SetBool("success", true);
            anim.SetBool("littlesuccess", false);
            anim.SetBool("fail", false);
        }
        else if (sideEventMoudle.rollResult == RollResult.littleSuccess)
        {
            anim.SetBool("bigSuccess", false);
            anim.SetBool("success", false);
            anim.SetBool("littlesuccess", true);
            anim.SetBool("fail", false);
        }
        else
        {
            anim.SetBool("bigSuccess", false);
            anim.SetBool("success", false);
            anim.SetBool("littlesuccess", false);
            anim.SetBool("fail", true);
        }
    }
    public void AnimEnd()
    {
        isAnimEnd = true;
    }
    public void DoNextThing()
    {
        GameMoudle.Instance.DoNextAction();
        UIManager.Instance.ClosePanel(PathName.eventRollPanel);
    }
}
