using System.Collections.Generic;
using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public enum SlotType
{
    story,
    mind
}
public class CardSlot : MonoBehaviour, IDropHandler, IPointerExitHandler, IPointerMoveHandler
{
    
    public CardSlotMoudle cardSlotMoudle;
    public GameObject cardPrefab;
    public Image slotTypeImage;
    public Transform mainSlot;//正式存放卡牌的子物体
    public SlotType type = SlotType.mind;
    public int thinkSlotId = 0;
    private GameObject cardContainter;

    // Start is called before the first frame update
    void Start()
    {
        cardContainter = UIManager.Instance.GetPanelObejct(PathName.cardContainterPanel).panel;
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshCardSlot);

        if(type == SlotType.mind)
        {
            slotTypeImage.color = new Color(1, 1, 1, 0);
            cardSlotMoudle = GameMoudle.Instance.think.slotMoudles[thinkSlotId - 490001];
        }
    }
    public void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshCardSlot);
    }
    public void SetCardSlot(string cardSlotUUId)
    {
        cardSlotMoudle = GameMoudle.Instance.GetCardSlotMoudle(cardSlotUUId);
    }
    public void OnPointerMove(PointerEventData eventData)
    {
        //获取鼠标的世界坐标
        //Vector2 mouseWorldPos = Input.mousePosition;
        Vector2 mouseWorldPos = UIManager.Instance.GetMousePosition();
        // 获取当前鼠标悬停的UI物体
        GameObject hoveredObject = UIManager.GetHoveredUIObject();
        if (hoveredObject == this.gameObject || hoveredObject == slotTypeImage.gameObject)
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

        if (cardSlotMoudle.cardUUID == "" && GameMoudle.Instance.CanDragCardInSlot(dropCardMoudle.uuid, cardSlotMoudle.slotUUID))
        {
            //播放音频
            SoundManager.instance.PlayButtonClick(dropCardMoudle.slotSoundName);

            GameMoudle.Instance.PushCardInSlot(dropCardMoudle.uuid, cardSlotMoudle.slotUUID);
            Debug.Log("卡牌执行了放入卡槽");

            EventCenter.Instance.EventTrigger(EventConfig.ENDDRAGCARD);
            EventCenter.Instance.EventTrigger(EventConfig.CARDMOVEONCARDSLOT);
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        }
    }

    public void RefreshCardSlot()
    {
        Debug.Log("刷新了拖动卡槽");
        if (cardSlotMoudle != null)
        {
            slotTypeImage.sprite = Resources.Load<Sprite>(cardSlotMoudle.slotTypeURL);
        }
        UIManager.DestroyAllChildren(mainSlot);
        if (cardSlotMoudle.cardUUID != "" && GameMoudle.Instance.GetCardMoudleByUUID(cardSlotMoudle.cardUUID)!= null)
        {
            GameObject cardPanel = Instantiate(cardPrefab, mainSlot);
            cardPanel.GetComponent<Card>().Refresh(cardSlotMoudle.cardUUID);
            (cardPanel.transform as RectTransform).anchoredPosition = new Vector2(50f, -52.8f);
            Debug.Log("卡牌放入卡槽成功");
        }
        else
        {
            UIManager.DestroyAllChildren(mainSlot);
        }
    }
}
