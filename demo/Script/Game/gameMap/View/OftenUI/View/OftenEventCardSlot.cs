using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum OftenSlotType
{
    onlyPeople = 1,
    onlyProperty = 2,
    onlyEquips = 3,
    onlyMoney = 4,
    onlyCanSellItem = 5,
    onlyBluePrintEquip = 6,
    onlyBlueProperty = 7,
    onlyBluePrintMedicine = 8
}

public class CardAndCardSlotUUID
{
    public string cardUUID;
    public string slotUUID;

    public CardAndCardSlotUUID(string cardUUID, string slotUUID)
    {
        this.cardUUID = cardUUID;
        this.slotUUID = slotUUID;
    }
}

public class OftenEventCardSlot : MonoBehaviour, IDropHandler, IPointerExitHandler, IPointerMoveHandler
{

    #region 特殊效果
    public int price = 0;//存储物品价格
    public int curePrice = 0;//治疗价格
    public int mustCardId = 0;//如果是限定某个卡牌使用该变量
    public int mustStackNumber = 0;//限定数量
    #endregion
    public CardSlotMoudle cardSlotMoudle;
    private Canvas Canvas;

    public int cardSlotId = 0;
    public OftenSlotType slotType;
    public GameObject cardPrefab;
    public Image slotTypeImage;
    public Transform mainSlot;
    public string message;
    void Start()
    {
        cardSlotMoudle = new CardSlotMoudle(cardSlotId, message);
        EventCenter.Instance.AddEventListener<CardAndCardSlotUUID>(EventConfig.CARDMOVEONOFTENTCARDSLOT, CheckSlotCardUUID);
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshCardSlot);
    }
    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener<CardAndCardSlotUUID>(EventConfig.CARDMOVEONOFTENTCARDSLOT, CheckSlotCardUUID);
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshCardSlot);
    }

    #region UI控制
    public void OnPointerMove(PointerEventData eventData)
    {
        //获取鼠标的世界坐标
        //Vector2 mouseWorldPos = Input.mousePosition;
        Vector2 mouseWorldPos = UIManager.Instance.GetMousePosition();
        // 获取当前鼠标悬停的UI物体
        GameObject hoveredObject = UIManager.GetHoveredUIObject();
        if (hoveredObject == this.gameObject)
        {
            KeyValuePair<string, Vector2> keyValue = new KeyValuePair<string, Vector2>(this.cardSlotMoudle.message, mouseWorldPos);
            EventCenter.Instance.EventTrigger(EventConfig.SHOWDIALOGBOX, keyValue);
            //Debug.Log("我动了");
        }
        else
        {
            EventCenter.Instance.EventTrigger(EventConfig.CLOSEDIALOGBOX);
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        EventCenter.Instance.EventTrigger(EventConfig.CLOSEDIALOGBOX);
    }
    public void OnDrop(PointerEventData eventData)
    {
        GameObject draggedItem = eventData.pointerDrag;
        if (draggedItem == null) return;

        Card card = draggedItem.GetComponent<Card>();
        if (card == null) return;

        CardMoudle dropCardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(GameMoudle.Instance.dragingCardUUID);
        if(dropCardMoudle == null) return;


        if (cardSlotMoudle.cardUUID == "" && CheckCardDrop(dropCardMoudle))
        {
            //播放音频
            SoundManager.instance.PlayButtonClick(dropCardMoudle.slotSoundName);

            Debug.Log("卡牌执行了放入常驻事件卡槽");
            PushCardInOftenSlot(dropCardMoudle);
            CardAndCardSlotUUID cardAndCardSlotUUID = new CardAndCardSlotUUID(dropCardMoudle.uuid,cardSlotMoudle.slotUUID);
            EventCenter.Instance.EventTrigger(EventConfig.ENDDRAGCARD);
            EventCenter.Instance.EventTrigger(EventConfig.CARDMOVEONCARDSLOT);
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
            EventCenter.Instance.EventTrigger(EventConfig.CARDMOVEONOFTENTCARDSLOT,cardAndCardSlotUUID);
        }
    }
    public bool CheckCardDrop(CardMoudle card)
    {
        switch(slotType)
        {
            case OftenSlotType.onlyPeople:
                return (int)card.type == (int)slotType;
            case OftenSlotType.onlyProperty:
                return (int)card.type == (int)slotType;
            case OftenSlotType.onlyEquips:
                return (int)card.type == (int)slotType;
            case OftenSlotType.onlyMoney:
                if (card.id == GameMoudle.Instance.moneyCardId)
                    return true;
                else
                    return false;
            case OftenSlotType.onlyCanSellItem:
                if(card.type == CardType.property || card.type == CardType.equip || card.type == CardType.bluePrintEquip)
                {
                    return true;
                }
                else return false;
            case OftenSlotType.onlyBluePrintEquip:
                if(card.type == CardType.bluePrintEquip)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            case OftenSlotType.onlyBlueProperty:
                if(card.id == mustCardId && card.stackSize >= mustStackNumber)
                {
                    return true ;
                }
                else 
                {
                    return false;
                }
            case OftenSlotType.onlyBluePrintMedicine:
                if (card.type == CardType.bluePrintMedicine)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            default: return false;
        }
    }
    #endregion

    public void PushCardInOftenSlot(CardMoudle cardMoudle)
    {
        cardMoudle.isShowHand = false;
        cardSlotMoudle.cardUUID = cardMoudle.uuid;
        price = cardMoudle.price * cardMoudle.stackSize ;

        //Debug.Log("当前卡槽id为："+cardSlotId+"当前uuid为："+cardSlotMoudle.uuid);
    }
    public void CheckSlotCardUUID(CardAndCardSlotUUID cardAndCardSlotUUID)
    {
        if(cardAndCardSlotUUID.cardUUID == cardSlotMoudle.cardUUID)
        {
            if(cardAndCardSlotUUID.slotUUID != cardSlotMoudle.slotUUID)
            {
                ChengeUUIDto0();
                RefreshCardSlot();
            }
        }
    }
    public void ChengeUUIDto0()
    {
        cardSlotMoudle.cardUUID = "";
        price = 0;
        mustCardId = 0;
        mustStackNumber = 0;
        //Debug.Log("当前卡槽id为：" + cardSlotId + "当前uuid为：" + cardSlotMoudle.uuid);
    }

    public void RefreshCardSlot()
    {
        Debug.Log("刷新了拖动卡槽");
        UIManager.DestroyAllChildren(mainSlot);
        CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardSlotMoudle.cardUUID);
        if (cardMoudle != null)
        {
            GameObject cardPanel = Instantiate(cardPrefab, mainSlot);
            cardPanel.GetComponent<Card>().Refresh(cardSlotMoudle.cardUUID);
            (cardPanel.transform as RectTransform).anchoredPosition = new Vector2(50f, -52.8f);
        }
        else
        {
            ChengeUUIDto0();
            UIManager.DestroyAllChildren(mainSlot);
        }
    }
}
