using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum OftenEventType
{
    TieJiangPu,
    ShuZhai,
    YiGuan
}
public enum PageType
{
    BuyPage,
    SellPage,
    ForgePage,
    CurePage
}
[Serializable]
public class Commodity
{
    public int cardId;
    public int price;
}
public class OftenEvent : MissionPanel
{
    public GameObject cardPrefab;
    public List<Commodity> commodityList;
    public OftenEventType oftenEventType;
    public PageType pageType = PageType.BuyPage;

    public GameObject buyPage;//购买页面
    public GameObject sellPage;//售卖页面
    public GameObject forgePage;//锻造页面
    public GameObject curePage;//治疗页面
    public GameObject buyButtonShade;//购买按钮遮罩
    public GameObject sellButtonShade;//售卖按钮遮罩
    public GameObject forgeButtonShade;//锻造按钮遮罩
    public GameObject cureButtonShade;//治疗按钮遮罩

    #region 购买相关参数
    private int maxBuyPage;
    private int nowBuyPage = 1;
    public TextMeshProUGUI pageNumber;
    public List<GameObject> commodityCardSlots;
    public List<TextMeshProUGUI> commodityPrices;
    #endregion

    #region 售卖相关
    public List<TextMeshProUGUI> sellMoneyText;
    #endregion

    #region 锻造相关
    public List<GameObject> propertySlotShades;
    public List<TextMeshProUGUI> propertyText;
    private int blueTagetCardId = 0;
    #endregion

    #region 治疗相关
    private int sumCurePrice = 0;
    public List<TextMeshProUGUI> curePriceText;
    private List<int> curePriceAlone = new List<int>{0, 0, 0, 0};
    //要治疗的卡牌UUID和标签
    private Dictionary<string, List<int>> cardUUID_And_CureTags = new Dictionary<string, List<int>>();
    #endregion
    public override void Start()
    {
        base.Start();
        //EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshBuyWindow);
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshBlueWindow);
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshSellWindow);
        EventCenter.Instance.AddEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshCureWindow);
        //EventCenter.Instance.AddEventListener(EventConfig.REFRESHHANDCARD, RefreshBuyWindow);
        EventCenter.Instance.AddEventListener(EventConfig.REFRESHHANDCARD, RefreshBlueWindow);
        EventCenter.Instance.AddEventListener(EventConfig.REFRESHHANDCARD, RefreshSellWindow);
        EventCenter.Instance.AddEventListener(EventConfig.REFRESHHANDCARD, RefreshCureWindow);
        RefreshWindow();

        //将卡槽信息挂载到GameMoudle中
        GameMoudle.Instance.oftenCardSlotDic.Clear();
        if(oftenEventType == OftenEventType.TieJiangPu )
            GameMoudle.Instance.oftenCardSlotDic.Add(OftenEventType.TieJiangPu,oftenEventCardSlots);
        else if (oftenEventType == OftenEventType.YiGuan)
            GameMoudle.Instance.oftenCardSlotDic.Add(OftenEventType.YiGuan, oftenEventCardSlots);
        else if(oftenEventType == OftenEventType.ShuZhai)
            GameMoudle.Instance.oftenCardSlotDic.Add(OftenEventType.ShuZhai, oftenEventCardSlots);
    }
    public override void OnDestroy()
    {
        base.OnDestroy();
        //EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshBuyWindow);
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshBlueWindow);
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshSellWindow);
        EventCenter.Instance.RemoveEventListener(EventConfig.CARDMOVEONCARDSLOT, RefreshCureWindow);
        //EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHHANDCARD, RefreshBuyWindow);
        EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHHANDCARD, RefreshBlueWindow);
        EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHHANDCARD, RefreshSellWindow);
        EventCenter.Instance.RemoveEventListener(EventConfig.REFRESHHANDCARD, RefreshCureWindow);
    }

    #region 功能分页按钮
    public void ClickBuyButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        pageType = PageType.BuyPage;
        RefreshWindow();
    }
    public void ClickSellButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        pageType = PageType.SellPage;
        RefreshWindow();
    }
    public void ClickForgeButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        pageType = PageType.ForgePage;
        RefreshWindow();
    }
    public void ClickCureButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        pageType = PageType.CurePage;
        RefreshWindow();
    }
    #endregion

    #region 购买页面换页点击效果
    public void BuyPageToLeftButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        if (nowBuyPage > 1)
        {
            nowBuyPage--;
            RefreshWindow();
        }
    }
    public void BuyPageToRightButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        if (nowBuyPage < maxBuyPage)
        {
            nowBuyPage++;
            RefreshWindow();
        }
    }
    public void ClickCardButton(int x)
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        //根据分页计算的物品编号
        int t = x - 1 + (nowBuyPage - 1) * 4;
        if (t < commodityList.Count)
        {
            UIManager.Instance.ShowPanel(PathName.cardDetail, UILayer.panel, new CardMoudle(commodityList[t].cardId));
        }
    }
    #endregion

    #region 购买，出售，锻造按钮点击
    //点击购买按钮
    public void ClickBuyAllButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        bool isBuy = false;//判定是否成功购买
        ReturnCardByNumber(0, 4);
        for (int i = 0;i < 4;i++)
        {
            //根据分页计算的物品编号
            int t = i + (nowBuyPage - 1) * 4;
            //根据uuid获取钱卡牌的数据
            CardMoudle monneyCardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(oftenEventCardSlots[i].cardSlotMoudle.cardUUID);
            if (monneyCardMoudle != null && commodityList.Count > t)
            {
                if (monneyCardMoudle.stackSize >= commodityList[t].price)
                {
                    GameMoudle.Instance.ReduceCard(monneyCardMoudle.uuid, commodityList[t].price);
                    GameMoudle.Instance.AddNewCard(commodityList[t].cardId);
                    isBuy = true;
                    //commodityList.RemoveAt(t);
                }
                else
                {
                    UIManager.Instance.ShowTips("部分商品金额不足");
                }
            }
            oftenEventCardSlots[i].ChengeUUIDto0();
        }
        if(isBuy)
        {
            UIManager.Instance.ShowTips("购买成功");
        }
        RefreshWindow();
    }

    //点击出售按钮
    public void ClickSellAllButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        UIManager.Instance.ShowTips("出售成功");
        ReturnCardByNumber(4, 12);
        int sumMoney = 0;
        for(int i = 4; i < 12; i++)
        {
            if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
            {
                sumMoney += oftenEventCardSlots[i].price;
                GameMoudle.Instance.DestroyHandCardByUUID(oftenEventCardSlots[i].cardSlotMoudle.cardUUID);
            }
            oftenEventCardSlots[i].ChengeUUIDto0();
        }
        if (sumMoney > 0)
        {
            GameMoudle.Instance.AddMoreCard(GameMoudle.Instance.moneyCardId, sumMoney);
        }
        RefreshWindow();
    }

    //点击锻造按钮
    public void ClickForgeAllButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        ReturnCardByNumber(12, 17);
        //销毁蓝图
        GameMoudle.Instance.DestroyHandCardByUUID(oftenEventCardSlots[12].cardSlotMoudle.cardUUID);
        //减少材料
        for(int i = 13; i < 17; i++)
        {
            if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
            {
                GameMoudle.Instance.ReduceCard(oftenEventCardSlots[i].cardSlotMoudle.cardUUID, oftenEventCardSlots[i].mustStackNumber);
            }
            oftenEventCardSlots[i].ChengeUUIDto0();
        }
        oftenEventCardSlots[12].ChengeUUIDto0();
        //添加新卡
        GameMoudle.Instance.AddNewCard(blueTagetCardId);
        UIManager.Instance.ShowTips("锻造成功");
        RefreshWindow();
    }

    //点击治疗按钮
    public void ClickCureAllButton()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        ReturnCardByNumber(17, 25);
        bool isCure = false;
        for(int i = 0;i< 4; i++)
        {
            if (oftenEventCardSlots[i+17].cardSlotMoudle.cardUUID != null)
            {

                CardMoudle moneyCard = GameMoudle.Instance.GetCardMoudleByUUID(oftenEventCardSlots[i + 21].cardSlotMoudle.cardUUID);
                if(moneyCard!= null)
                {
                    if(moneyCard.stackSize >= curePriceAlone[i])
                    {
                        GameMoudle.Instance.ReduceCard(moneyCard.uuid, curePriceAlone[i]);
                        cardUUID_And_CureTags.TryGetValue(oftenEventCardSlots[i + 17].cardSlotMoudle.cardUUID, out var v);
                        GameMoudle.Instance.RemoveCardTags(oftenEventCardSlots[i + 17].cardSlotMoudle.cardUUID, v);
                        if(v != null)
                            if(v.Count > 0)
                            {
                                isCure = true;
                            }
                    }
                }
            }
        }
        for (int i = 17; i < 25; i++)
        {
            oftenEventCardSlots[i].ChengeUUIDto0();
        }
        if(isCure)
        {
            UIManager.Instance.ShowTips("治疗成功");
        }
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        RefreshWindow();
    }
    #endregion

    #region 页面刷新
    public void RefreshWindow()
    {
        if(oftenEventType == OftenEventType.TieJiangPu)
        {
            commodityList = GameMoudle.Instance.GetShopCommodity("TieJiangPu");
        }
        else if(oftenEventType == OftenEventType.ShuZhai) 
        {
            commodityList = GameMoudle.Instance.GetShopCommodity("ShuZhai");
        }
        else if (oftenEventType == OftenEventType.YiGuan)
        {
            commodityList = GameMoudle.Instance.GetShopCommodity("YiGuan");
        }

            maxBuyPage = (int)Math.Ceiling((double)commodityList.Count / 4);
        //显示购买页面，关闭其他页面
        buyPage.SetActive(pageType == PageType.BuyPage);
        sellPage.SetActive(pageType == PageType.SellPage);
        forgePage.SetActive(pageType == PageType.ForgePage);
        curePage.SetActive(pageType == PageType.CurePage);
        //显示购买按钮遮罩，关闭其他按钮遮罩
        buyButtonShade.SetActive(pageType == PageType.BuyPage);
        sellButtonShade.SetActive(pageType == PageType.SellPage);
        forgeButtonShade.SetActive(pageType == PageType.ForgePage);
        cureButtonShade.SetActive(pageType == PageType.CurePage);

        //购买页面刷新
        if (pageType == PageType.BuyPage)
        {
            RefreshBuyWindow();
        }
        else if(pageType == PageType.SellPage)
        {
            RefreshSellWindow();
        }
        else if (pageType == PageType.ForgePage)
        {
            RefreshBlueWindow();
        }
        else if (pageType ==PageType.CurePage)
        {
            RefreshCureWindow();
        }
        EventCenter.Instance.EventTrigger(EventConfig.CARDMOVEONCARDSLOT);
        EventCenter.Instance.EventTrigger(EventConfig.REFRESHHANDCARD);
        CheckCardSlotShade();
    }
    public void RefreshBuyWindow()
    {
        for (int i = 0; i < 4; i++)
        {
            //根据分页计算的物品编号
            int t = i + (nowBuyPage - 1) * 4;

            if (t <= commodityList.Count - 1)
            {
                CardMoudle cardMoudle = new CardMoudle(commodityList[t].cardId);
                GameObject cardPanel;
                if (commodityCardSlots[i].transform.GetComponentInChildren<Card>() == null)
                {
                    cardPanel = Instantiate(cardPrefab, commodityCardSlots[i].transform);
                }
                else
                {
                    cardPanel = commodityCardSlots[i].transform.GetComponentInChildren<Card>().gameObject;
                }
                cardPanel.GetComponent<Card>().Refresh(cardMoudle);
                (cardPanel.transform as RectTransform).anchoredPosition = new Vector2(73.4f, -109f);
                cardPanel.transform.SetAsFirstSibling();
                commodityPrices[i].GetComponentInChildren<TextMeshProUGUI>().text = commodityList[t].price.ToString() + "x铜钱";
            }
            else
            {
                if (commodityCardSlots[i].transform.GetComponentInChildren<Card>() != null)
                    Destroy(commodityCardSlots[i].transform.GetComponentInChildren<Card>().gameObject);
                commodityPrices[i].GetComponentInChildren<TextMeshProUGUI>().text = "";
            }
        }
        pageNumber.text = nowBuyPage.ToString() + "/" + maxBuyPage.ToString();
    }

    public void RefreshSellWindow()
    {
        StartCoroutine(RefreshSell());
    }
    public IEnumerator RefreshSell()
    {
        yield return new WaitForSeconds(0.05f);
        if (pageType == PageType.SellPage)
        {
            for (int i = 4; i < 12; i++)
            {
                Debug.Log("当前售卖页面卡槽uuid为：" + (i - 3) + " " + oftenEventCardSlots[i].cardSlotMoudle.cardUUID);
                if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
                {
                    sellMoneyText[i - 4].text = "铜钱 x" + oftenEventCardSlots[i].price.ToString();
                }
                else
                {
                    sellMoneyText[i - 4].text = "";
                }
            }
        }
    }
    public void RefreshBlueWindow()
    {
        StartCoroutine(RefreshBluePrint());
    }
    public IEnumerator RefreshBluePrint()
    {
        yield return new WaitForSeconds(0.01f);

        if(pageType != PageType.ForgePage)
            yield break;

        CardMoudle blueCard = GameMoudle.Instance.GetCardMoudleByUUID(oftenEventCardSlots[12].cardSlotMoudle.cardUUID);

        if (blueCard == null)
        {
            for (int i = 0; i < 4; i++)
            {
                propertySlotShades[i].SetActive(true);
                propertyText[i].text = "";
                oftenEventCardSlots[i + 13].mustCardId = 0;
                oftenEventCardSlots[i + 13].mustStackNumber = 0;
            }
            ReturnCardByNumber(13, 17);
            oftenEventCardSlots[13].cardSlotMoudle.ResetCardUUID();
            oftenEventCardSlots[14].cardSlotMoudle.ResetCardUUID();
            oftenEventCardSlots[15].cardSlotMoudle.ResetCardUUID();
            oftenEventCardSlots[16].cardSlotMoudle.ResetCardUUID();
            blueTagetCardId = 0;
            yield break;
        }
        else if (!(blueCard.type == CardType.bluePrintEquip || blueCard.type == CardType.bluePrintMedicine))
        {
            yield break;
        }
        else
        {

            JObject bluePrint = ConfigManager.Instance.GetJsonByID("BluePrint", blueCard.otherData[0]);
            blueTagetCardId = (int)bluePrint["target"];
            Dictionary<int, int> item = new Dictionary<int, int>();
            JArray item1Array = (JArray)bluePrint["item1"];
            JArray item2Array = (JArray)bluePrint["item2"];
            JArray item3Array = (JArray)bluePrint["item3"];
            JArray item4Array = (JArray)bluePrint["item4"];
            JArray propertyNameArray = (JArray)bluePrint["propertyName"];
            item.Add((int)item1Array[0], (int)item1Array[1]);
            item.Add((int)item2Array[0], (int)item2Array[1]);
            item.Add((int)item3Array[0], (int)item3Array[1]);
            item.Add((int)item4Array[0], (int)item4Array[1]);
            //阴影开关
            //卡槽赋值
            int i = 0;
            foreach(var v in item)
            {
                
                if(v.Key < 10)
                {
                    propertySlotShades[i].SetActive(true);
                    propertyText[i].text = "";
                }
                else
                {
                    propertySlotShades[i].SetActive(false);
                    oftenEventCardSlots[i+13].mustCardId = v.Key;
                    oftenEventCardSlots[i+13].mustStackNumber = v.Value;
                    propertyText[i].text = propertyNameArray[i] + "x" + v.Value.ToString();
                }
                    i++;
            }

        }

    }
    public void RefreshCureWindow()
    {
        StartCoroutine(RefreshCure());
    }
    public IEnumerator RefreshCure()
    {
        yield return new WaitForSeconds(0.01f);
        if (pageType == PageType.CurePage)
        {
            sumCurePrice = 0;
            cardUUID_And_CureTags.Clear();
            for (int i = 17; i < 21; i++)
            {
                int curePrice = 0;
                curePriceAlone[i-17] = 0;
                if(oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
                {
                    CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(oftenEventCardSlots[i].cardSlotMoudle.cardUUID);
                    if (cardMoudle != null)
                    {
                        for (int j = 0; j < cardMoudle.tags.Count; j++)
                        {
                            curePrice += cardMoudle.tags[j].curePrice;
                            if (cardMoudle.tags[j].curePrice > 0)
                            {
                                if (!cardUUID_And_CureTags.TryGetValue(oftenEventCardSlots[i].cardSlotMoudle.cardUUID,out var KeyAndValue))
                                {
                                    cardUUID_And_CureTags.Add(oftenEventCardSlots[i].cardSlotMoudle.cardUUID, new List<int>());
                                }
                                cardUUID_And_CureTags[oftenEventCardSlots[i].cardSlotMoudle.cardUUID].Add(cardMoudle.tags[j].id);
                            }
                        }
                    }
                    curePriceAlone[i - 17]  =  curePrice;
                    curePriceText[i - 17].text = "铜钱 x" + curePrice.ToString();
                }
                else
                {
                    curePriceText[i - 17].text = "";
                }
                    sumCurePrice += curePrice;
            }
        }
    }
    #endregion

    public override void OnCancelBtn()
    {
        base.OnCancelBtn();
        if (oftenEventType == OftenEventType.TieJiangPu)
        {
            UIManager.Instance.ClosePanel(PathName.tieJiangPu);
        }
        else if(oftenEventType == OftenEventType.ShuZhai)
        {
            UIManager.Instance.ClosePanel(PathName.shuZhai);
        }
        else if(oftenEventType == OftenEventType.YiGuan)
        {
            UIManager.Instance.ClosePanel(PathName.yiGuan);
        }
    }
    public override IEnumerator SetShade()
    {
        yield return new WaitForSeconds(0.05f);
        cannotClickShade.SetActive(true);
        
        if(pageType == PageType.BuyPage)
        {
            cannotClickShadeText.text = "全部购买";
            for (int i = 0; i < 4; i++)
            {
                if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
                {
                    cannotClickShade.SetActive(false);
                }
            }
        }
        else if(pageType == PageType.SellPage)
        {
            cannotClickShadeText.text = "全部出售";
            for (int i = 4; i < 12; i++)
            {
                if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
                {
                    cannotClickShade.SetActive(false);
                }
            }
        }
        else if(pageType == PageType.ForgePage)
        {
            if(oftenEventType == OftenEventType.TieJiangPu)
                cannotClickShadeText.text = "开始锻造";
            else if(oftenEventType == OftenEventType.YiGuan)
            {
                cannotClickShadeText.text = "开始制造";
            }
            if (oftenEventCardSlots[12].cardSlotMoudle.cardUUID == "")
            {
                yield break;
            }
            int t = 0;
            for(int i = 13;i < 17; i++)
            {
                if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "" || oftenEventCardSlots[i].mustCardId == 0)
                {
                    //Debug.Log("当前卡槽mustCardId" + i + " " + oftenEventCardSlots[i].mustCardId);
                    t++;
                }
            }
            if(t == 4)
            {
                cannotClickShade.SetActive(false);
            }
        }
        else if (pageType == PageType.CurePage)
        {
            cannotClickShadeText.text = "全部治疗";
            for (int i = 17; i < 21; i++)
            {
                if (oftenEventCardSlots[i].cardSlotMoudle.cardUUID != "")
                {
                    cannotClickShade.SetActive(false);
                    yield break;
                }
            }
        }
    }

    //测试
    public void DebugLog()
    {
        for (int i = 0; i < oftenEventCardSlots.Count; i++)
        {
            Debug.Log("当前卡槽id为：" + oftenEventCardSlots[i].cardSlotId + "当前uuid为：" + oftenEventCardSlots[i].cardSlotMoudle.cardUUID);
        }
        //for (int i = 13; i < 17; i++)
        //{
        //    if (oftenEventCardSlots[i].cardSlotMoudle.uuid != "" || oftenEventCardSlots[i].mustCardId == 0)
        //    {
        //        Debug.Log("当前卡槽mustCardId" + i + " " + oftenEventCardSlots[i].mustCardId);
        //    }
        //}
        //Debug.Log(blueTagetCardId);
    }
}
