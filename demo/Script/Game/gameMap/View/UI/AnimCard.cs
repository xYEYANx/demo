using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class AnimCardPanel : MonoBehaviour
{
    public RectTransform rectTransform;
    public Image cardRank;
    public List<Sprite> rankList;
    public List<Sprite> globalAttrList;
    public Image globalAttrImage;
    public Image mainCard;
    public GameObject killCard;
    public TextMeshProUGUI cardName;
    public GameObject cardNumberImage;
    public TextMeshProUGUI cardNumber;
    public GameObject newCardInfo;
    public GameObject addAttrInfo;
        public TextMeshProUGUI addAttrInfoText;
    public GameObject animTag;
        public TextMeshProUGUI tagText;
    public Animation anim;
    public GameObject addCardVfx;
    public GameObject killCardvfx;


    //初始化
    private void Init()
    {
        this.gameObject.SetActive(true);
        cardRank.gameObject.SetActive(true);
        mainCard.gameObject.SetActive(true);
        cardName.gameObject.SetActive(true);
        globalAttrImage.gameObject.SetActive(false);
        cardRank.color = new Color(1, 1, 1, 1);
        mainCard.color = new Color(1, 1, 1, 1);
        killCard.SetActive(false);
        cardNumberImage.SetActive(false);
        newCardInfo.SetActive(false);
        addAttrInfo.SetActive(false);
        rectTransform.localScale = Vector3.one;
        animTag.SetActive(false);
        addCardVfx.SetActive(false);
        killCardvfx.SetActive(false);

    }
    public void SetAnimCardInfo(string _cardName,string _cardImageURL,int rank, int _cardNumber,string _tagInfo,string _animName)
    {
        Init();
        //更新图片
        mainCard.sprite = Resources.Load<Sprite>(_cardImageURL);
        cardRank.sprite = rankList[rank - 1];
        //Debug.Log("当前卡牌图片路径：" + _cardImageURL);

        //更新文本
        cardName.text = _cardName;
        if (_cardNumber > 1)
        {
            Debug.Log("_cardNumber = " +  _cardNumber);
            cardNumberImage.SetActive(true);
            cardNumber.text = _cardNumber.ToString();
        }
        else
        {
            cardNumberImage.SetActive(false);
            cardNumber.text = "";
        }
        tagText.text = _tagInfo;
        anim.Play(_animName);
    }
    public void SetAddAttrAnim(string _cardName,string _cardImageURL,int rank, string _attrName,int attrValue,string _animName)
    {
        Init();
        //更新图片
        mainCard.sprite = Resources.Load<Sprite>(_cardImageURL);
        cardRank.sprite = rankList[rank - 1];

        //更新文本
        cardName.text = _cardName;
        cardNumberImage.SetActive(false);
        cardNumber.text = "";
        string attrName = "";
        for(int i =0;i< GameMoudle.AttrMes.Count;i++)
        {
            if(GameMoudle.AttrMes[i] == _attrName)
            {
                attrName = GameMoudle.AttrMesLang[i];
            }
        }
        addAttrInfoText.text = attrName + "+" +attrValue.ToString();
        anim.Play(_animName);
    }
    public void SetGlobalAttrAnim(int globalAttrNumber, int changeNumber,string animName)
    {
        Init();
        cardRank.gameObject.SetActive(false);
        mainCard.gameObject.SetActive(false);
        cardName.gameObject.SetActive(false);
        string globalAttrName = "";
        switch (globalAttrNumber)
        {
            case 0:globalAttrName = "人伦";break;
            case 1: globalAttrName = "鬼气"; break;
            case 2: globalAttrName = "权势"; break;
            case 3: globalAttrName = "民心"; break;
        }
        globalAttrImage.sprite = globalAttrList[globalAttrNumber];
        if(changeNumber > 0)
            addAttrInfoText.text = globalAttrName + "+" + changeNumber.ToString();
        else 
            addAttrInfoText.text = globalAttrName + "" + changeNumber.ToString();
        anim.Play(animName);
    }
    private void AnimStart()
    {
        GameMoudle.Instance.isDoingEventAnim = true;
    }
    private void AnimStop()
    {
        GameMoudle.Instance.isDoingEventAnim = false;
    }
}
