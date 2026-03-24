using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class CardDetailPanel : UIBase, IPointerClickHandler, IPointerExitHandler, IPointerMoveHandler
{
    #region 图像
    public Image bodyImage;//人物图像组件
    public GameObject weaponLayout;
    public Image weaponImage;//武器图像组件
    public Image clothesImage;//装备图像组件
    public Image jewelryImage;//首饰图像组件
    #endregion

    #region 文本与属性
    public TextMeshProUGUI textName;//卡名
    public TextMeshProUGUI textIntroduce;//卡牌简介绍
    public List<TextMeshProUGUI> attrList;//属性列表
    #endregion
    public CardMoudle cardMoudle;

    #region 标签
    //标签预制件
    public GameObject tagPrefab;
    public RectTransform tagsLayout;
    #endregion

    void Start()
    {
        EventCenter.Instance.AddEventListener<string>(EventConfig.CARDANDEQUIP, RefreshCardDetailPanel);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("NormalClick");

        //Debug.Log(eventData.pointerEnter.transform.parent);
        if (eventData.pointerEnter.transform.parent.name == "Shade") { 
            UIManager.Instance.ClosePanel(PathName.cardDetail);
            return;
        }
        else if(eventData.pointerEnter.transform.name == "Weapon")
        {
            if(cardMoudle.equips.TryGetValue(EquipType.weapon, out var equip))
            {
                cardMoudle.RemoveEquipment(EquipType.weapon);
            }
        }
        else if (eventData.pointerEnter.transform.name == "Clothes")
        {
            if (cardMoudle.equips.TryGetValue(EquipType.clothes, out var body))
            {
                cardMoudle.RemoveEquipment(EquipType.clothes);
            }
        }
        else if (eventData.pointerEnter.transform.name == "Jewelry")
        {
            if (cardMoudle.equips.TryGetValue(EquipType.jewelry, out var jewelry))
            {
                cardMoudle.RemoveEquipment(EquipType.jewelry);
            }
        }
    }
    public void OnPointerMove(PointerEventData eventData)
    {
        //获取鼠标的世界坐标
        //Vector2 mouseWorldPos = Input.mousePosition;
        Vector2 mouseWorldPos = UIManager.Instance.GetMousePosition();
        // 获取当前鼠标悬停的UI物体
        GameObject hoveredObject = UIManager.GetHoveredUIObject();
        if (hoveredObject == weaponImage.transform.parent.gameObject && cardMoudle.equips.TryGetValue(EquipType.weapon, out var equip))
        {
            string message = "已装备：" + equip.name;
            KeyValuePair<string, Vector2> keyValue = new KeyValuePair<string, Vector2>(message, mouseWorldPos);
            EventCenter.Instance.EventTrigger(EventConfig.SHOWDIALOGBOX, keyValue);
            //Debug.Log("我动了");
        }
        else if (hoveredObject == clothesImage.transform.parent.gameObject && cardMoudle.equips.TryGetValue(EquipType.clothes, out var clothes))
        {
            string message = "已装备：" + clothes.name;
            KeyValuePair<string, Vector2> keyValue = new KeyValuePair<string, Vector2>(message, mouseWorldPos);
            EventCenter.Instance.EventTrigger(EventConfig.SHOWDIALOGBOX, keyValue);
            //Debug.Log("我动了");
        }
        else if (hoveredObject == jewelryImage.transform.parent.gameObject && cardMoudle.equips.TryGetValue(EquipType.jewelry, out var jewelry))
        {
            string message = "已装备：" + jewelry.name;
            KeyValuePair<string, Vector2> keyValue = new KeyValuePair<string, Vector2>(message, mouseWorldPos);
            EventCenter.Instance.EventTrigger(EventConfig.SHOWDIALOGBOX, keyValue);
            //Debug.Log("我动了");
        }
        else if (hoveredObject.name == "Tag" || hoveredObject.name == "countDown")
        {
            //DoNoting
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


    // Start is called before the first frame update

    public override void SetData<T>(T data)
    {
        if (data is string)
        {
            string uuid = data as string;
            RefreshCardDetailPanel(uuid);
        }
        else
        {
            RefreshCardDetailPanelByCardMoudle(data as CardMoudle);
        }
    }
    public void RefreshCardDetailPanel(string uuid)
    {
        CardMoudle newCardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(uuid);
        Refresh(newCardMoudle);
    }
    public void RefreshCardDetailPanelByCardMoudle(CardMoudle _cardMoudle)
    {
        Refresh(_cardMoudle);
    }
    public void Refresh(CardMoudle _cardMoudle)
    {
        cardMoudle = _cardMoudle;
        #region 图片设置
        bodyImage.sprite = Resources.Load<Sprite>(cardMoudle.imageUrl);
        //Sprite body = Resources.Load<Sprite>("Path");
        //bodyImage.sprite = body;
        //Sprite weapon = Resources.Load<Sprite>("Path");
        //weaponImage.sprite = weapon;
        //Sprite clothes = Resources.Load<Sprite>("Path");
        //weaponImage.sprite = clothes;
        //Sprite jewelry = Resources.Load<Sprite>("Path");
        //jewelryImage.sprite = jewelry;
        //只有人会展示装备槽
        if(cardMoudle.type != CardType.person)
        {
            weaponLayout.SetActive(false);
        }
        else
        {
            weaponLayout.SetActive(true);
        }
        weaponImage.color = Color.white;
        clothesImage.color = Color.white;
        jewelryImage.color = Color.white;
        if (cardMoudle.equips.TryGetValue(EquipType.weapon, out var equip))
        {
            weaponImage.color = Color.yellow;
        }
        if (cardMoudle.equips.TryGetValue(EquipType.clothes, out var body))
        {
            clothesImage.color = Color.yellow;
        }
        if (cardMoudle.equips.TryGetValue(EquipType.jewelry, out var jewelry))
        {
            jewelryImage.color = Color.yellow;
        }
        #endregion

        #region 文本设置
        textName.text = cardMoudle.name.ToString();
        textIntroduce.text = cardMoudle.text.ToString();
        #endregion

        #region 属性设置
        for (int i = 0; i < attrList.Count; i++)
        {
            attrList[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < GameMoudle.AttrMes.Count; i++)
        {
            if (cardMoudle.GetAttrValue(GameMoudle.AttrMes[i]) != 0)
            {
                attrList[i].gameObject.SetActive(true);
                attrList[i].text = cardMoudle.GetAttrValue(GameMoudle.AttrMes[i]).ToString();
                attrList[i].transform.Find("name").GetComponent<TextMeshProUGUI>().text = GameMoudle.AttrMesLang[i];
            }
            else
                attrList[i].gameObject.SetActive(false);
        }
        #endregion

        //标签设置
        PushToObjectPool(tagsLayout);
        foreach (TagsMoudle tagMoudle in cardMoudle.tags)
        {
            GameObject TagPanel = ObjectPool.Instance.GetInstantiate(tagPrefab, tagsLayout);
            TagPanel.GetComponent<TagPanel>().Refresh(cardMoudle.uuid, tagMoudle.id);
        }
    }
    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener<string>(EventConfig.CARDANDEQUIP,RefreshCardDetailPanel);
    }
    void PushToObjectPool(Transform _transform)
    {
        TagPanel[] objects = _transform.GetComponentsInChildren<TagPanel>();
        for (int i = 0; i < objects.Length; i++)
        {
            ObjectPool.Instance.PushDestroy(objects[i].gameObject);
        }

    }
}
