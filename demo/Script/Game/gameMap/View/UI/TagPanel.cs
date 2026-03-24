using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TagPanel : MonoBehaviour, IPointerExitHandler, IPointerMoveHandler
{
    public TagsMoudle tagMoudle;
    public TextMeshProUGUI tagNameText;
    public GameObject countDown;
    public TextMeshProUGUI countDownText;
    public TextMeshProUGUI stackSizeText;

    public Image mainImage;
    public List<Sprite> tagImageList;//0-3铁到金，4鬼
    public void Refresh(string _cardUUID,int _tagId)
    {

        CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(_cardUUID);
        if (cardMoudle == null)
        {
            tagMoudle = new TagsMoudle(_tagId);
        }
        else
        {
            tagMoudle = cardMoudle.GetTagMoudleById(_tagId);
        }

        tagNameText.text = tagMoudle.name;
        mainImage.sprite = tagImageList[tagMoudle.tagRank - 1];
        if(tagMoudle.countDown > 100)
        {
            countDown.SetActive(false);
            countDownText.gameObject.SetActive(false);
            tagNameText.alignment = TextAlignmentOptions.Center;
        }
        else
        {
            countDown.SetActive(true);
            countDownText.gameObject.SetActive(true);
            countDownText.text = tagMoudle.countDown.ToString();
            tagNameText.alignment = TextAlignmentOptions.Left;
        }

        if (tagMoudle.isStack)
        {
            stackSizeText.text = "×" + tagMoudle.stackSize.ToString();
            stackSizeText.gameObject.SetActive(true);
        }
        else
        {
            stackSizeText.gameObject.SetActive(false) ;
        }
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        //获取鼠标的世界坐标
        Vector2 mouseWorldPos = UIManager.Instance.GetMousePosition();
        // 获取当前鼠标悬停的UI物体
        GameObject hoveredObject = UIManager.GetHoveredUIObject();
        //Debug.Log(hoveredObject.name);
        if (hoveredObject == this.gameObject)
        {
            KeyValuePair<string, Vector2> keyValue = new KeyValuePair<string, Vector2>(tagMoudle.message, mouseWorldPos);
            EventCenter.Instance.EventTrigger(EventConfig.SHOWDIALOGBOX, keyValue);
        }
        else if (hoveredObject == countDown || hoveredObject == countDownText.gameObject)
        {
            KeyValuePair<string, Vector2> keyValue = new KeyValuePair<string, Vector2>(tagMoudle.countDownInfoShow, mouseWorldPos);
            EventCenter.Instance.EventTrigger(EventConfig.SHOWDIALOGBOX, keyValue);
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
}
