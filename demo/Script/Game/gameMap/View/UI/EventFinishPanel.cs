using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventFinishPanel : UIBase
{
    public SideEventMoudle sideEventMoudle;
    public int storyId = 0;

    #region 组件
    public GameObject eventButton;
    public GameObject textContent;
    public TextMeshProUGUI title;
    public TextMeshProUGUI label;
    public TextMeshProUGUI text;
    public Button ConfirmButton;
    public ScrollRect scrollRect;
    public GameObject clickShade;
    public GameObject animShade;

    public List<AnimCardPanel> animCardsPanel;//动画卡牌
    public List<AnimCardMoudle> animCardMoudles = new List<AnimCardMoudle>();
    
    #endregion

    public override void SetData<T>(T data)
    {
        sideEventMoudle = data as SideEventMoudle;
        SetEventFinishPanel();
    }
    void Start()
    {
        EventCenter.Instance.AddEventListener(EventConfig.CLICKTEXTDOWN,SetShade);
        EventCenter.Instance.AddEventListener<AnimCardMoudle>(EventConfig.ADDANIMCARDTOSHOW, AddAnim);
    }
    void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener(EventConfig.CLICKTEXTDOWN,SetShade);
        EventCenter.Instance.RemoveEventListener<AnimCardMoudle>(EventConfig.ADDANIMCARDTOSHOW, AddAnim);
    }
    private void Update()
    {
        if(GameMoudle.Instance.isDoingEventAnim)
        {
            animShade.SetActive(true);
        }
        else
        {
            animShade.SetActive(false);
        }
    }
    public void SetEventFinishPanel()
    {
        title.text = sideEventMoudle.storyName;
        clickShade.SetActive(true);
        //text.text = sideEventMoudle.info;
        if (storyId == sideEventMoudle.relevantStoryId)
        {
            GameObject newLabel = Instantiate(label.gameObject, textContent.transform);
            GameObject newText = Instantiate(text.gameObject, textContent.transform);
            if (sideEventMoudle.tile != null)
            {
                if (sideEventMoudle.tile.Length >= 2)
                {
                    newLabel.SetActive(true);
                    newLabel.GetComponent<TextMeshProUGUI>().text = sideEventMoudle.tile;
                }
            }
            else
            {
                newLabel.SetActive(false);
            }
            newText.SetActive(true);
            newText.GetComponent<TextMeshProUGUI>().text = sideEventMoudle.info;
            newText.GetComponent<TypewriterEffect>().ReStart();
        }
        else
        {
            UIManager.HideAllChildren(textContent.transform);
            GameObject newLabel = Instantiate(label.gameObject, textContent.transform);
            GameObject newText = Instantiate(text.gameObject, textContent.transform);
            if (sideEventMoudle.tile != null)
            {
                if (sideEventMoudle.tile.Length >= 2)
                {
                    newLabel.SetActive(true);
                    newLabel.GetComponent<TextMeshProUGUI>().text = sideEventMoudle.tile;
                }
            }
            else
            {
                newLabel.SetActive(false);
            }
            newText.SetActive(true);
            newText.GetComponent<TextMeshProUGUI>().text = sideEventMoudle.info;
            newText.GetComponent<TypewriterEffect>().ReStart();
        }
        storyId = sideEventMoudle.relevantStoryId;
    }
    public void ConfirmButtonClick()
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("NormalClick");

        //UIManager.Instance.ClosePanel(PathName.eventFinishPanel);
        //GameMoudle.Instance.SideEventDealAtOnce(sideEventMoudle.id);
        if (sideEventMoudle.isDeal == false)
        {
            Debug.Log("执行当前结算内容");
            sideEventMoudle.DealAtOnce();
        }
        //等待一段加载时间
        StartCoroutine(StopSomeTime(0.1f));
        if (animCardMoudles.Count > 0)
        {   
            //播放动画
            ShowAnim();
        }
        else
        {
            //关闭所有卡牌
            for (int i = 0; i < animCardsPanel.Count; i++)
            {
                animCardsPanel[i].gameObject.SetActive(false);
            }
            //做下一件事
            GameMoudle.Instance.DoNextAction();
        }
    }

    void SetShade()
    {
        clickShade.SetActive(false);
    }

    //添加动画组到队列
    public void AddAnim(AnimCardMoudle animCardMoudle)
    {
        animCardMoudles.Add(animCardMoudle);
        Debug.Log("添加了动画组"  + animCardMoudle.animType.ToString());
    }

    //todo顺序调用动画组，当所有动画组播放完毕关闭遮罩
    public void ShowAnim()
    {
        string animName = "";
        //关闭所有卡牌
        for (int i = 0; i< animCardsPanel.Count; i++)
        {
            animCardsPanel[i].gameObject.SetActive(false);
        }
        //获取第一个动画组数据
        AnimCardMoudle nowAnimCardMoudle = null;
        if (animCardMoudles.Count > 0)
            nowAnimCardMoudle = animCardMoudles[0];
        else
            return;

        //播放动画
        switch (nowAnimCardMoudle.animType)
        {
            case AnimType.AddCardMod:
                //创建新卡牌的数据
                for (int i = 0; i < nowAnimCardMoudle.addCardsId.Count; i++)
                {
                    if(i >= 3)
                        break;
                    CardMoudle newCardMoudle = new CardMoudle(nowAnimCardMoudle.addCardsId[i]);
                    string cardName = newCardMoudle.name;
                    int rank = newCardMoudle.rank;
                    int cardNumber = nowAnimCardMoudle.number[i];
                    string cardImage = newCardMoudle.imageUrl;
                    string tagInfo = nowAnimCardMoudle.tagInfo;
                    animName = "AddCard";
                    animCardsPanel[i].SetAnimCardInfo(cardName, cardImage,rank,cardNumber, tagInfo, animName);
                }
                SoundManager.instance.PlayAnimSound(animName);
                break;
            case AnimType.RemoveCardMod:
                //创建要删除的卡牌的数据
                for (int i = 0; i < nowAnimCardMoudle.addCardsId.Count; i++)
                {
                    if (i >= 3)
                        break;
                    CardMoudle newCardMoudle = new CardMoudle(nowAnimCardMoudle.addCardsId[i]);
                    string cardName = newCardMoudle.name;
                    int rank = newCardMoudle.rank;
                    int cardNumber = nowAnimCardMoudle.number[i];
                    string cardImage = newCardMoudle.imageUrl;
                    string tagInfo = nowAnimCardMoudle.tagInfo;
                    animName = "KillCard";
                    animCardsPanel[i].SetAnimCardInfo(cardName, cardImage, rank,cardNumber, tagInfo, animName);
                }
                SoundManager.instance.PlayAnimSound(animName);
                break;
            case AnimType.AddTagMod:
                for (int i = 0; i < nowAnimCardMoudle.cardsUUID.Count; i++)
                {
                    CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(nowAnimCardMoudle.cardsUUID[i]);
                    if (cardMoudle == null)
                        continue;
                    string cardName = cardMoudle.name;
                    int rank = cardMoudle.rank;
                    int cardNumber = nowAnimCardMoudle.number[i];
                    string cardImage = cardMoudle.imageUrl;
                    string tagInfo = "+" + nowAnimCardMoudle.tagInfo;
                    animName = "AddTag";
                    animCardsPanel[i].SetAnimCardInfo(cardName, cardImage,rank, cardNumber, tagInfo, animName);
                }
                SoundManager.instance.PlayAnimSound(animName);
                break;
            case AnimType.RemoveTagMod:
                for (int i = 0; i < nowAnimCardMoudle.cardsUUID.Count; i++)
                {
                    CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(nowAnimCardMoudle.cardsUUID[i]);
                    if (cardMoudle == null)
                        continue;
                    string cardName = cardMoudle.name;
                    int rank = cardMoudle.rank;
                    int cardNumber = nowAnimCardMoudle.number[i];
                    string cardImage = cardMoudle.imageUrl;
                    string tagInfo = "+" + nowAnimCardMoudle.tagInfo;
                    animName = "RemoveTag";
                    animCardsPanel[i].SetAnimCardInfo(cardName, cardImage, rank, cardNumber, tagInfo, animName);
                }
                SoundManager.instance.PlayAnimSound(animName);
                break;
            case AnimType.AddAttr:
                for (int i = 0; i < nowAnimCardMoudle.cardsUUID.Count; i++)
                {
                    CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(nowAnimCardMoudle.cardsUUID[i]);
                    if (cardMoudle == null)
                        continue;
                    string cardName = cardMoudle.name;
                    string cardImage = cardMoudle.imageUrl;
                    string attrName = nowAnimCardMoudle.attrName;
                    int rank = cardMoudle.rank;
                    int attrValue = nowAnimCardMoudle.attrValue;
                    animName = "AddAttr";
                    animCardsPanel[i].SetAddAttrAnim(cardName, cardImage,rank, attrName,attrValue, animName);
                }
                SoundManager.instance.PlayAnimSound(animName);
                break;
            case AnimType.ChangeGlobalAttr:
                for (int i = 0; i < nowAnimCardMoudle.globalAttrNumber.Count; i++)
                {
                    
                    animName = "changeGlobalAttr";
                    animCardsPanel[i].SetGlobalAttrAnim(nowAnimCardMoudle.globalAttrNumber[i], nowAnimCardMoudle.changeNumber[i],animName);
                }
                SoundManager.instance.PlayAnimSound("AddAttr");
                break;
            default:
                break;
        }
        animCardMoudles.RemoveAt(0);
    }
    public IEnumerator StopSomeTime(float time)
    {
        yield return new WaitForSeconds(time);
    }
}
