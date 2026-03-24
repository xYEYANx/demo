using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChengTianShanPanel : MissionPanel
{
    public override void OnClickConfirmBtn()
    {
        base.OnClickConfirmBtn();
        //BattleModule.Instance.StartBattle(80001, GetCardSlotDict());
    }
    public override void OnCancelBtn()
    {
        base.OnCancelBtn();
        UIManager.Instance.ClosePanel(PathName.chengTianShan);
    }
}
