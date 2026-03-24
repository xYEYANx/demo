//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;

//public class EvenBattlePanel : UIBase,IPointerClickHandler
//{
//    public SideEventMoudle sideEventMoudle;
//    public Image image;
//    public bool isClick = false;

//    void Start()
//    {
//        EventCenter.Instance.AddEventListener(EventConfig.OVERBATTLERESULT, OverBattle);
//    }
//    void OnDestroy()
//    {
//        EventCenter.Instance.RemoveEventListener(EventConfig.OVERBATTLERESULT, OverBattle);
//    }
//    public override void SetData(dynamic data)
//    {
//        sideEventMoudle = data as SideEventMoudle;
//        SetEventRollPanel();
//    }



//    public void OnPointerClick(PointerEventData eventData)
//    {
//        if(isClick == false)
//        {
//            DoNextThing();
//            isClick = true;
//        }
//    }

//    public void SetEventRollPanel()
//    {

//    }
//    public void DoNextThing()
//    {
//        //GameMoudle.Instance.SideEventDealAtOnce(sideEventMoudle.id);
//        sideEventMoudle.DealAtOnce();
//    }
//    public void OverBattle()
//    {
//        Debug.Log("’Ω∂∑Ω·À„¡À");
//        if(BattleModule.Instance.lastResult == BattleResult.heroWin)
//        {
//            GameMoudle.Instance.AddSideStoryNow(sideEventMoudle.winSideStoryId,sideEventMoudle.cardsUUID);
//        }
//        else
//        {
//            GameMoudle.Instance.AddSideStoryNow(sideEventMoudle.failSideStoryId, sideEventMoudle.cardsUUID);
//        }
//        UIManager.Instance.ClosePanel(PathName.eventStartBattlePanel);
//    }
//}
