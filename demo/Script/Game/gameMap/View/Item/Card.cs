using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Card : MonoBehaviour,IPointerExitHandler, IPointerEnterHandler, IPointerMoveHandler,IDragHandler, IEndDragHandler, IPointerClickHandler, IBeginDragHandler, IDropHandler
{
    private Animator anim;
    public RectTransform mainTransform;
    private Canvas Canvas;// ������
    private CanvasGroup canvasGroup;

    #region 手牌列表物体
    [Header("手牌列表")]
    public GameObject cardContainter;
    public GameObject LeftContent = null;
    public GameObject RightContent = null;
    public GameObject dragContent = null;
    #endregion  
    #region 外部挂载物体
    [Header("外部挂载物体")]
    public Image rankImage;
    public Image mainImage;
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textAmount;
    public TextMeshProUGUI textLifeTime;
    public TextMeshProUGUI testIndex;
    public GameObject textAmountParent;
    public GameObject textLifeTimeParent;
    public GameObject emptyCardPrefab;
    public List<GameObject> buffImageList;
    #endregion

    //克隆卡牌
    public GameObject cloneDrapCard;

    //存储rank图片
    public List<Sprite> rankImageList;
    private int cardId;
    public CardMoudle cardMoudle;

    //计时
    
    public float startTime = 0f;
    public float endTime = 0f;
    public PointerEventData pointerEventData;
    public bool cardToCard = false;//判断卡牌是否挪动到另一张卡牌一段时间

    void Awake()
    {
        Debug.Log("调用了CardAwake");
        mainTransform = GetComponent<RectTransform>();
        anim = GetComponent<Animator>();
        Canvas = UIManager.Instance.GetUICanvas();
        canvasGroup = GetComponent<CanvasGroup>();
        GetCardContainerPanel();
    }
    public void GetCardContainerPanel()
    {
        StartCoroutine(LoopLoadPanel());
    }
    public IEnumerator LoopLoadPanel()
    {
        yield return new WaitForSeconds(0.05f);
        cardContainter = UIManager.Instance.GetPanelObejct(PathName.cardContainterPanel).panel;
        LeftContent = UIManager.FindRecursive("LeftContent", cardContainter, 5);
        RightContent = UIManager.FindRecursive("RightContent", cardContainter, 5);
        dragContent = UIManager.FindRecursive("dragView", cardContainter, 5);
        if (LeftContent == null || RightContent == null || dragContent == null || LeftContent.IsDestroyed() || RightContent.IsDestroyed() || dragContent.IsDestroyed())
        {
            Debug.Log("进入循环");
            GetCardContainerPanel();
        }
        else
        {
            Debug.Log("走出循环");
            Debug.Log("走出循环" + LeftContent.name + RightContent.name + dragContent.name);
        }
    }

    void Update()
    {
        if(cardToCard)
        if (GameMoudle.Instance.gameTime > startTime + 0.5f && pointerEventData != null)
        {
            if (pointerEventData.pointerDrag != null)
            {
                Card dropCard = pointerEventData.pointerDrag.GetComponent<Card>();
                if (dropCard != null)
                {
                    CardMoudle trueCardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(GameMoudle.Instance.dragingCardUUID);
                    if (trueCardMoudle == null) return;
                    if ((transform.parent == LeftContent.transform||transform.parent == RightContent.transform) && trueCardMoudle.isShowHand)
                    {
                        //位置计算
                        GameMoudle.Instance.TakeOneCardToSomeIdx(cardMoudle.viewIdx, trueCardMoudle.viewIdx);
                    }
                }
                else
                {
                    Debug.Log("卡牌不存在");
                }
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!cardToCard && eventData.pointerDrag != null)
        {
            startTime = GameMoudle.Instance.gameTime;
            cardToCard = true;
        }
        if (eventData.pointerDrag != null)
        {
            pointerEventData = eventData;
            Card dropCard = eventData.pointerDrag.GetComponent<Card>();
            if (dropCard != null)
            {
                CardMoudle trueCardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(GameMoudle.Instance.dragingCardUUID);
                if(trueCardMoudle == null) return;
                if ((transform.parent == LeftContent.transform || transform.parent == RightContent.transform) && trueCardMoudle.isShowHand && trueCardMoudle.id != cardMoudle.id && !(trueCardMoudle.type == CardType.equip && cardMoudle.type == CardType.person))
                {
                    //位置计算
                    GameMoudle.Instance.TakeOneCardToSomeIdx(cardMoudle.viewIdx, trueCardMoudle.viewIdx);
                }
            }
            else
            {
                Debug.Log("卡牌不存在");
            }
        }
        anim.SetBool("Select", true);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cardToCard = false;
        startTime = 0f;
        anim.SetBool("Select", false);
    }
    #region 拖拽效果
    public void OnBeginDrag(PointerEventData eventData)
    {
        GetCardContainerPanel();
        // 清理已销毁的对象引用
        if (cloneDrapCard != null && !cloneDrapCard)
        {
            cloneDrapCard = null;
        }

        // 如果对象存在且有效，销毁它
        if (cloneDrapCard != null)
        {
            Destroy(cloneDrapCard);
            cloneDrapCard = null;
        }
        canvasGroup.blocksRaycasts = false;
        Debug.Log(dragContent.gameObject.name);
        cloneDrapCard = Instantiate(gameObject, dragContent.transform);//创建复制体
        Debug.Log("cloneDrapCard:"+cloneDrapCard.gameObject.name);
        cloneDrapCard.GetComponent<CanvasGroup>().blocksRaycasts = false;
        string newUUID = cardMoudle.uuid;
        GameMoudle.Instance.dragingCardUUID = newUUID;

        SetCardhiding();
    }
    public void OnDrag(PointerEventData eventData)
    {
        //new
        Vector2 localPointerPosition = new Vector2(0,0);
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragContent.GetComponent<RectTransform>(),
            eventData.position,
            eventData.pressEventCamera,
            out localPointerPosition))
        {
            cloneDrapCard.GetComponent<RectTransform>().localPosition = localPointerPosition;
        }
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        //播放音频
        SoundManager.instance.PlayButtonClick("CardMoveInHand");
        //Debug.Log("当前指针指向物体名称：" + UIManager.GetHoveredUIObject().name);
        if(UIManager.GetHoveredUIObject() != null)
        if (!UIManager.GetHoveredUIObject().name.Contains("CardSlot"))
        {
            GameMoudle.Instance.BackCardInHand(cardMoudle.uuid);
            Debug.Log("卡牌执行了返回下方卡槽");
        }
        Debug.Log("卡牌结束拖拽1");
        EventCenter.Instance.EventTrigger(EventConfig.ENDDRAGCARD);
        EventCenter.Instance.EventTrigger(EventConfig.CARDMOVEONCARDSLOT);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD); 
    }
    public void OnDrop(PointerEventData eventData)
    {
        GameObject draggedItem = eventData.pointerDrag;
        if (draggedItem == null) return;

        Card dropCard = draggedItem.GetComponent<Card>();
        if (dropCard == null) return;

        CardMoudle dropCardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(GameMoudle.Instance.dragingCardUUID);
        if (dropCardMoudle == null) return;

        //如果是人物卡，且拖动的卡为装备卡，则将人物卡装备到装备卡上
        if(cardMoudle.type == CardType.person &&  dropCardMoudle.type == CardType.equip && (transform.parent == LeftContent.transform || transform.parent == RightContent.transform) && dropCardMoudle.isShowHand)
        {
            //播放音频
            SoundManager.instance.PlayButtonClick("equipCard");
            cardMoudle.EquipEquipment(dropCardMoudle.uuid);
        }
        //如果是道具卡，且与拖动的卡为同一道具卡，则将两卡合并
        else if (cardMoudle.type == CardType.property && dropCardMoudle.id == cardId  && dropCardMoudle.uuid != cardMoudle.uuid && (transform.parent == LeftContent.transform || transform.parent == RightContent.transform) && dropCardMoudle.isShowHand)
        {
            //播放音频
            SoundManager.instance.PlayButtonClick("CardMoveInHand");

            Debug.Log("当前卡牌堆叠：" + cardMoudle.stackSize + "\n拖动手牌堆叠：" + dropCardMoudle.stackSize);
            cardMoudle.AddStack(dropCardMoudle.stackSize);
            GameMoudle.Instance.DestroyHandCardByUUID(dropCardMoudle.uuid);
        }
        else if((transform.parent == LeftContent.transform || transform.parent == RightContent.transform) && dropCardMoudle.isShowHand)
        {
            //位置计算
            //GameMoudle.Instance.TakeOneCardToSomeIdx(cardMoudle.viewIdx,dropCard.cardMoudle.viewIdx);
        }
        EventCenter.Instance.EventTrigger(EventConfig.ENDDRAGCARD);
        EventCenter.Instance.EventTrigger(EventConfig.CARDMOVEONCARDSLOT);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        Debug.Log("卡牌结束拖拽2");
        UpdateNumber();
    }
    #endregion
     
    #region ButtonClick
    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.instance.PlayButtonClick(cardMoudle.slotSoundName);
        OpenCardDetailPanel();
    }
    public void OpenCardDetailPanel()
    {
        UIManager.Instance.ShowPanel(PathName.cardDetail,UILayer.panel, cardMoudle.uuid);
    }
    public void NumberClick()
    {
        Debug.Log(transform.parent.name + " " + UIManager.Instance.GetPanelObejct(PathName.cardContainterPanel).panel.name);
        if(cardMoudle.type == CardType.property && cardMoudle.stackSize > 1 && (transform.parent == LeftContent.transform || transform.parent == RightContent.transform))
        {
            //播放音频
            SoundManager.instance.PlayButtonClick("CardMoveInHand");

            cardMoudle.RemoveStack();
            GameMoudle.Instance.AddNewCardByNumberClick(cardId, cardMoudle,1);
            //Debug.Log(cardMoudle.stackSize);
            EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        }
    }
    #endregion
    public void Refresh(string uuid)
    {
        CardMoudle handcardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(uuid);
        if(handcardMoudle == null)
        {
            Debug.LogWarning("不能找到要刷新的卡牌数据");
            return;
        }
        RefreshCardInfo(handcardMoudle);
    }
    public void Refresh(CardMoudle _cardMoudle)
    {
        if (_cardMoudle == null)
        {
            Debug.LogWarning("不能找到要刷新的卡牌数据");
            return;
        }
        RefreshCardInfo(_cardMoudle);
    }
    private void RefreshCardInfo(CardMoudle _cardMoudle)
    {
        if (!gameObject.activeInHierarchy)
            return;

        cardMoudle = _cardMoudle;
        cardId = cardMoudle.id;
        canvasGroup.blocksRaycasts = true;
        //cardMoudle = GameMoudle.Instance.GetCardMoudle(id);
        if (cardMoudle == null)
        {
            Debug.Log("id未找到" + cardId);
            return;
        }



            rankImage.sprite = rankImageList[cardMoudle.rank - 1];
        //详细显示
        mainImage.sprite = Resources.Load<Sprite>(cardMoudle.imageUrl);

        //名称和数量显示
        textName.text = cardMoudle.name.ToString();
        testIndex.text = cardMoudle.viewIdx.ToString();
        if (cardMoudle.type == CardType.property)
        {
            textAmountParent.SetActive(true);
            textAmount.text = cardMoudle.stackSize.ToString();
        }
        else
        {
            textAmountParent.SetActive(false);
            textAmount.text = "";
        }

        //倒计时显示
        if (cardMoudle.lifeTime > 0 && cardMoudle.lifeTime < 100)
        {
            textLifeTime.text = cardMoudle.lifeTime.ToString();
            textLifeTimeParent.SetActive(true);
        }
        else
        {
            textLifeTimeParent.SetActive(false);
        }

        //buff状态显示
        ShowBuffImage();
        //检测是否显示卡牌
        if(GameMoudle.Instance.dragingCardUUID == cardMoudle.uuid)
        {
            SetCardhiding();
        }
        else
        {
            SetCardShow();
        }
    }
    //触发场景中的关闭倒计时显示
    public void CloseLifeTime()
    {
        textLifeTimeParent.SetActive(false);
    }
    public void UpdateNumber()
    {
        if (cardMoudle.type == CardType.property)
        {
            textAmount.text = cardMoudle.stackSize.ToString();
        }
        else
        {
            textAmount.text = "";
        }
    }
    public void ShowBuffImage()
    {
        for (int i = 0; i < buffImageList.Count; i++)
        {
            buffImageList[i].SetActive(false);
        }
        for (int i = 0; i < cardMoudle.tags.Count; i++)
        {
            for (int j = 0; j < buffImageList.Count; j++)
            {
                //Debug.Log(cardMoudle.tags[i].name + " " + buffImageList[j].name);
                if ((int)cardMoudle.tags[i].type == int.Parse(buffImageList[j].name))
                {
                    //Debug.Log(cardMoudle.tags[i].name + " " + buffImageList[j].name);
                    buffImageList[j].SetActive(true);
                }
            }
        }
    }

    //设置卡牌隐身(在拖动时）
    private void SetCardhiding()
    {
        rankImage.color = new Color(1,1,1,0);
        mainImage.color = new Color(1,1,1,0);
        textName.color = new Color(1, 1, 1, 0);
        textAmount.color = new Color(1, 1, 1, 0);
        textLifeTime.color = new Color(1, 1, 1, 0);
        testIndex.color = new Color(1, 1, 1, 0);
        textAmountParent.GetComponent<Image>().color = new Color(1, 1, 1, 0);
        textLifeTimeParent.GetComponent<Image>().color = new Color(1, 1, 1, 0);
    }
    //设置卡牌显示
    private void SetCardShow()
    {
        rankImage.color = new Color(1, 1, 1, 1);
        mainImage.color = new Color(1, 1, 1, 1);
        textName.color = new Color(1, 1, 1, 1);
        textAmount.color = new Color(1, 1, 1, 1);
        textLifeTime.color = new Color(1, 1, 1, 1);
        testIndex.color = new Color(1, 1, 1, 1);
        textAmountParent.GetComponent<Image>().color = new Color(1, 1, 1, 1);
        textLifeTimeParent.GetComponent<Image>().color = new Color(1, 1, 1, 1);
    }
}
