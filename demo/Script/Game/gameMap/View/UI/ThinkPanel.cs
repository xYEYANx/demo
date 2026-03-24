using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ThinkPanel : MonoBehaviour, IPointerDownHandler
{
    public RectTransform contentPanel;
    public Transform CardSlotLayout;
    public TextMeshProUGUI textInfo;
    public ThinkModule thinkMoudle;

    void Start()
    {
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT,CardSlotAddCard);
        thinkMoudle = GameMoudle.Instance.think;
    }
    private void OnDestroy()
    {
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, CardSlotAddCard);
    }

    public void OnConfirmClick()
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("NormalClick");

        List<int> cardsId = new List<int>();

        for (int i = 0; i < thinkMoudle.slotMoudles.Count; i++)
        {
            if (thinkMoudle.slotMoudles[i] .cardUUID != "")
            {
                //Debug.Log("当前思考页面持有卡牌为：" + thinkMoudle.slotMoudles[i].cardUUID);
                CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(thinkMoudle.slotMoudles[i].cardUUID);
                if(cardMoudle != null)
                    cardsId.Add(cardMoudle.id);
            }  
        }
        if (cardsId.Count > 0)
        {
            int outConfigId = GameMoudle.Instance.think.GetThinkIdByInput(cardsId);
            if (outConfigId != 0)
            {
                GameMoudle.Instance.think.ConfirmByThinkID(outConfigId);
            }
        }
        //关闭弹窗
        OnCancelClick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 检查点击是否在内容区域外
        if (!RectTransformUtility.RectangleContainsScreenPoint(contentPanel, eventData.position, eventData.pressEventCamera))
        {
            OnCancelClick();
            UIManager.Instance.ClosePanel(PathName.thinkPanel);
        }
    }

    public void OnCancelClick()
    {
        for (int i = 0; i < thinkMoudle.slotMoudles.Count; i++)
        {
            if (thinkMoudle.slotMoudles[i].cardUUID != "")
            {
                CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(thinkMoudle.slotMoudles[i].cardUUID);
                if (cardMoudle != null)
                {
                    cardMoudle.SetIsShowHand(true);
                }
            }
        }
        UIManager.Instance.ClosePanel(PathName.thinkPanel);
    }

    void CardSlotAddCard()
    {
        List<int> cardsId = new List<int>();

        for (int i = 0; i < thinkMoudle.slotMoudles.Count; i++)
        {
            if (thinkMoudle.slotMoudles[i].cardUUID != "")
            {
                //Debug.Log("当前思考页面持有卡牌为：" + thinkMoudle.slotMoudles[i].cardUUID);
                CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(thinkMoudle.slotMoudles[i].cardUUID);
                if (cardMoudle != null)
                    cardsId.Add(cardMoudle.id);
            }
        }
        if (cardsId.Count > 0)
        {
            int outConfigId = GameMoudle.Instance.think.GetThinkIdByInput(cardsId);
            if (outConfigId != 0)
            {
                textInfo.text = GameMoudle.Instance.think.GetThinkInfo(outConfigId);
            }
            else
            {
                textInfo.text = "这样的搭配下什么也不会发生";
            }
        }
        else
        {
            textInfo.text = "这样的搭配下什么也不会发生";
        }
    }
}
