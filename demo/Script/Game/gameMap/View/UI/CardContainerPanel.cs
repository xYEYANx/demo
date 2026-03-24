using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardContainerPanel : UIBase
{
    public GameObject cardPrefab;
    private List<Card> cards = new List<Card>();
    private List<CardMoudle> cardMoudles = new List<CardMoudle>();

    public Transform LeftContent;
    public Transform RightContent;
    public Transform dragContent;
    // Start is called before the first frame update
    void Start()
    {
        EventCenter.Instance.AddEventListener(EventConfig.REFRESHHANDCARD,RefreshHandCard);
        EventCenter.Instance.AddEventListener(EventConfig.ENDDRAGCARD, EndDragCard);
        RefreshHandCard();
    }

    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHHANDCARD,RefreshHandCard);
        EventCenter.Instance.RemoveEventListener(EventConfig.ENDDRAGCARD, EndDragCard);
    }

    //void BugRefresh()
    //{
    //    PushToObjectPool();
    //    //UIManager.DestroyAllChildren(transform);
    //    List<CardMoudle> cardMoudleList = GameMoudle.Instance.GetHandCardsByViewIdx();


    //    foreach (CardMoudle card in cardMoudleList)
    //    {
    //        if (!card.isShowHand) continue;
    //        GameObject cardPanel = ObjectPool.Instance.GetInstantiate(cardPrefab, transform);
    //        cardPanel.GetComponent<Card>().Refresh(card.uuid);
    //    }
    //}

    public void RefreshChild()
    {
        cards.Clear();
        cardMoudles.Clear();
        int idx = 0;
        foreach (Transform child in transform)
        {
            Card cardRect = child.GetComponent<Card>();
            if (cardRect != null)
            {
                cards.Add(cardRect);
                idx++;
                // 设置默认锚点（中心点）
                cardRect.mainTransform.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.pivot = new Vector2(0.5f, 0.5f);
            }
        }
        foreach (Transform child in LeftContent)
        {
            Card cardRect = child.GetComponent<Card>();
            if (cardRect != null)
            {
                cards.Add(cardRect);
                idx++;
                // 设置默认锚点（中心点）
                cardRect.mainTransform.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.pivot = new Vector2(0.5f, 0.5f);
            }
        }
        foreach (Transform child in RightContent)
        {
            Card cardRect = child.GetComponent<Card>();
            if (cardRect != null)
            {
                cards.Insert(idx,cardRect);
                // 设置默认锚点（中心点）
                cardRect.mainTransform.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.pivot = new Vector2(0.5f, 0.5f);
            }
        }
        List<CardMoudle> cardMoudleList = GameMoudle.Instance.GetHandCardsByViewIdx();
        foreach (CardMoudle cardMoudle in cardMoudleList)
        {
            if (!cardMoudle.isShowHand) continue;
            cardMoudles.Add(cardMoudle);
        }
    }
    void RefreshHandCard()
    {

        RefreshChild();
        if(cards.Count > cardMoudles.Count)
        {
            for (int i = 0; i < cardMoudles.Count; i++)
            {
                cards[i].Refresh(cardMoudles[i].uuid);
            }
            for(int j = cardMoudles.Count; j < cards.Count; j++)
            {
                PushOneToObjectPool(cards[j].gameObject);
            }
        }
        else
        {
            for (int i = 0; i < cards.Count; i++)
            {
                cards[i].Refresh(cardMoudles[i].uuid);
            }
            for (int j = cards.Count; j < cardMoudles.Count; j++)
            {
                GameObject cardPanel = ObjectPool.Instance.GetInstantiate(cardPrefab, RightContent);
                cardPanel.transform.SetAsFirstSibling();
                cardPanel.GetComponent<Card>().Refresh(cardMoudles[j].uuid);

            }
        }
        //UIManager.DestroyAllChildren(dragContent.transform);
        //Debug.Log("刷新了卡牌");
    }

    void EndDragCard()
    {
        GameMoudle.Instance.dragingCardUUID = "";
        UIManager.DestroyAllChildren(dragContent);
    }
    void PushToObjectPool()
    {
        Card[] objects = transform.GetComponentsInChildren<Card>();
        for(int i = 0;i<objects.Length;i++)
        {
            ObjectPool.Instance.PushDestroy(objects[i].gameObject);
        }
        UIManager.DestroyAllChildren(transform);
        UIManager.DestroyAllChildren(LeftContent);
        UIManager.DestroyAllChildren(RightContent);
    }
    void PushOneToObjectPool(GameObject _gameObject)
    {
        ObjectPool.Instance.PushDestroy(_gameObject);
    }




    //排序按钮
    public void SortCard()
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("NormalClick");
        //排序
        GameMoudle.Instance.SortCard();
    }

}
