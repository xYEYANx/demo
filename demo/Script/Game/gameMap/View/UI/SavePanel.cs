using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SavePanel : UIBase
{
    public List<Button> saveList;
    public List<bool> canLoadData = new List<bool>();
    private int saveNumber = 1;

    private void Start()
    {
        RefreshWindow();
    }
    public void SaveListClick(int number)
    {
        saveNumber = number;
        RefreshWindow();
    }
    public void ClickSave()
    {
        SaveManager.Instance.Save(saveNumber);
        UIManager.Instance.ShowTips("存档成功");
        RefreshWindow();
    }
    public void ClickLoad()
    {
        if (!canLoadData[saveNumber - 1])
        {
            UIManager.Instance.ShowTips("不可读取空存档！");
            return;
        }
        SaveManager.Instance.Load(saveNumber);
        UIManager.Instance.ShowTips("读档成功");
        EventCenter.Instance.EventTrigger(EventConfig.SIDEEVENTDOWN);
        UIManager.Instance.ClosePanel(PathName.savePanel);
    }
    public void ClosePanel()
    {
        UIManager.Instance.ClosePanel(PathName.savePanel);
    }

    public void RefreshWindow()
    {
        canLoadData.Clear();
        for (int i = 1; i <= saveList.Count; i++)
        {
            saveList[i - 1].GetComponent<Image>().color = Color.white;
            SaveDate data = SaveManager.Instance.LoadInfo(i);
            if (data != null)
            {
                saveList[i - 1].GetComponentInChildren<TextMeshProUGUI>().text = "名称" + data.userName + " \n游戏时间：" + data.gameTimeData + "秒\n" + data.saveTime;
                canLoadData.Add(true);
            }
            else
            {
                saveList[i - 1].GetComponentInChildren<TextMeshProUGUI>().text = "空存档";
                canLoadData.Add(false);
            }
            if (i == saveNumber)
            {
                saveList[i - 1].GetComponent<Image>().color = Color.blue;
                Debug.Log("刷新了存档颜色" + i);
            }
        }
    }
}
