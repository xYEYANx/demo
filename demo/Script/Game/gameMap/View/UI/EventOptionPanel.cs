using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class EventOptionPanel : UIBase
{
    public SideEventMoudle sideEventMoudle;
    public TextMeshProUGUI textInfo;
    public Button[] childButtons;

    public RectTransform layout;//文本和按钮的布局
    public RectTransform image;//背景图
    void Start()
    {

        foreach (Button button in childButtons)
        {
            // 为每个按钮添加事件监听
            AddButtonHighlightEvents(button.gameObject);
        }
    }
    //todo 完成初始化功能**********************
    public override void SetData<T>(T data)
    {
        sideEventMoudle = data as SideEventMoudle;
        SetEventOptionPanel();
    }
    public void SetEventOptionPanel()
    {
        textInfo.text = sideEventMoudle.info;
        textInfo.color = new Color(1, 1, 1, 0);
        for (int i = 0;i<sideEventMoudle.optionsList.Count;i++)
        {
            childButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = sideEventMoudle.optionsList[i].text;
            childButtons[i].GetComponentInChildren<Image>().color = new Color(1,1,1,0);
            childButtons[i].GetComponentInChildren<TextMeshProUGUI>().color = new Color(1, 1, 1, 0);
            childButtons[i].name = (i+1).ToString();
            childButtons[i].gameObject.SetActive(true);
        }

        StartCoroutine(SetImageSize());
    }
    //******************************************

    IEnumerator SetImageSize()
    {
        yield return new WaitForSeconds(0.1f);
        textInfo.color = new Color(0, 0, 0, 1);
        for (int i = 0; i < sideEventMoudle.optionsList.Count; i++)
        {
            childButtons[i].GetComponentInChildren<TextMeshProUGUI>().color = new Color(1, 1, 1, 1);
            childButtons[i].GetComponentInChildren<Image>().color = new Color(1, 1, 1, 1);
        }
        image.sizeDelta = new Vector2(layout.rect.width, layout.rect.height + 150);
        image.gameObject.SetActive(true);
    }

    void AddButtonHighlightEvents(GameObject buttonObj)
    {
        // 确保按钮有EventTrigger组件
        EventTrigger trigger = buttonObj.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = buttonObj.AddComponent<EventTrigger>();

        // 鼠标进入事件
        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) => {
            OnChildButtonHighlight(buttonObj);
        });
        trigger.triggers.Add(entryEnter);

        // 鼠标离开事件
        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) => {
            OnChildButtonUnhighlight(buttonObj);
        });
        trigger.triggers.Add(entryExit);

        // 点击事件（可选）
        EventTrigger.Entry entryClick = new EventTrigger.Entry();
        entryClick.eventID = EventTriggerType.PointerClick;
        entryClick.callback.AddListener((data) => {
            OnChildButtonClick(buttonObj);
        });
        trigger.triggers.Add(entryClick);
    }

    void OnChildButtonHighlight(GameObject buttonObj)
    {
        //Debug.Log($"子按钮高亮: {buttonObj.name}");
        // 在这里处理高亮逻辑
        buttonObj.GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
    }

    void OnChildButtonUnhighlight(GameObject buttonObj)
    {
        //Debug.Log($"子按钮取消高亮: {buttonObj.name}");
        // 在这里处理取消高亮逻辑
        buttonObj.GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
    }

    void OnChildButtonClick(GameObject buttonObj)
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("NormalClick");

        //Debug.Log($"子按钮点击: {buttonObj.name}");
        // 在这里处理点击逻辑
        //GameMoudle.Instance.ClickSideEventOption(sideEventMoudle.id, int.Parse(buttonObj.name));
        ClickSideEventOption(int.Parse(buttonObj.name));
        UIManager.Instance.ClosePanel(PathName.eventOptionPanel);
        GameMoudle.Instance.DoNextAction();

    }

    public void ClickSideEventOption(int optionId)
    {
        sideEventMoudle.DealOption(optionId);
    }
}
