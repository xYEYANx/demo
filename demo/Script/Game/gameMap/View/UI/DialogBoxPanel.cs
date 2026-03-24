using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogBoxPanel : UIBase
{
    public DialogBox dialogBox;
    private string textLoad = "";//缓存文本
    void Start()
    {
        dialogBox.gameObject.SetActive(false);
        EventCenter.Instance.AddEventListener<KeyValuePair<string,Vector2>>(EventConfig.SHOWDIALOGBOX, ShowDialogBox);
        EventCenter.Instance.AddEventListener(EventConfig.CLOSEDIALOGBOX, CloseDialogBox);
    }
    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener<KeyValuePair<string, Vector2>>(EventConfig.SHOWDIALOGBOX, ShowDialogBox);
        EventCenter.Instance.RemoveEventListener(EventConfig.CLOSEDIALOGBOX, CloseDialogBox);
    }

    public void ShowDialogBox(KeyValuePair<string,Vector2> _keyValuePair)
    {
        dialogBox.gameObject.SetActive(true);
        if (textLoad != _keyValuePair.Key)
        {
            textLoad = _keyValuePair.Key;
            dialogBox.SetText(textLoad);
        }
        Vector2 newPosition = new Vector2(_keyValuePair.Value.x + 10, _keyValuePair.Value.y + 10);
        (this.transform as RectTransform).anchoredPosition = newPosition;
        //Debug.Log(newPosition);
    }
    public void CloseDialogBox()
    {
        dialogBox.gameObject.SetActive(false);
        //Debug.Log("我关闭了");
    }
}
