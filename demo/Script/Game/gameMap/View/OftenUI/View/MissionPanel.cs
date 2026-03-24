using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MissionPanel : UIBase
{
    public List<OftenEventCardSlot> oftenEventCardSlots;
    public GameObject cannotClickShade;
    public TextMeshProUGUI cannotClickShadeText;

    public virtual void Start()
    {
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, CheckCardSlotShade);
    }
    public virtual void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, CheckCardSlotShade);
    }
    public virtual void OnClickConfirmBtn()
    {
        // MissionModule.Instance.StartBattle(80001);
        //BattleModule.Instance.StartBattle(80001, GetCardSlotDict());
    }

    public Dictionary<int, CardSlotMoudle> GetCardSlotDict()
    {
        Dictionary<int, CardSlotMoudle> cardSlotDict = new Dictionary<int, CardSlotMoudle>();
        for (int i = 0; i < oftenEventCardSlots.Count; i++)
        {
            OftenEventCardSlot item = oftenEventCardSlots[i];
            CardSlotMoudle cardSlot = item.cardSlotMoudle;
            cardSlotDict[cardSlot.id] = cardSlot;
            Debug.Log(cardSlot.id + " " + cardSlot);
        }
        return cardSlotDict;

    }
    public virtual void OnCancelBtn()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        ReturnCard();
    }
    public void ReturnCard()
    {
        for(int i = 0;i< oftenEventCardSlots.Count; i++)
        {
            Card card = oftenEventCardSlots[i].GetComponentInChildren<Card>();
            if(card != null)
            {
                Destroy(card.gameObject);
            }
        }
        for (int i = 0; i < oftenEventCardSlots.Count; i++)
        {
            if(oftenEventCardSlots[i].cardSlotMoudle != null)
            if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
            {
                    //Debug.Log("当前锻造的uuid = " + oftenEventCardSlots[i].cardSlotMoudle.uuid);
                CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(oftenEventCardSlots[i].cardSlotMoudle.cardUUID);
                    if (cardMoudle != null)
                    {
                        cardMoudle.isShowHand = true;
                    }
                    else
                    {
                        Debug.Log("无法通过uuid找到要返回的卡牌");
                    }
                }
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }
    public void ReturnCardByNumber(int start,int end)
    {
        for (int i = start; i < end; i++)
        {
            Card card = oftenEventCardSlots[i].GetComponentInChildren<Card>();
            if (card != null)
            {
                Destroy(card.gameObject);
            }
        }
        for (int i = start; i < end; i++)
        {
            if (oftenEventCardSlots[i].cardSlotMoudle != null)
            if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
            {
                CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(oftenEventCardSlots[i].cardSlotMoudle.cardUUID);
                    if (cardMoudle != null)
                    {
                        cardMoudle.isShowHand = true;
                    }
                    else
                    {
                        Debug.Log("无法通过uuid找到要返回的卡牌");
                    }
            }
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
    }

    #region 确认按钮是否能被点击
    public void CheckCardSlotShade()
    {
        StartCoroutine(SetShade());
    }
    public virtual IEnumerator SetShade()
    {
        yield return new WaitForSeconds(0.05f);
        cannotClickShade.SetActive(true);
        for (int i = 0; i < oftenEventCardSlots.Count; i++)
        {
            if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
            {
                cannotClickShade.SetActive(false);
            }
        }
    }
    #endregion
}
