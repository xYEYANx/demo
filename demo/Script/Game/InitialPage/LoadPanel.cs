using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadPanel : UIBase
{
    public List<Button> saveList;
    public List<bool> canLoadData = new List<bool>();
    public GameObject loadButtonShade;//按钮遮挡
    private int saveNumber = 1;

    public GameObject loadSliderPanel;
    public Slider loadeSlider;
    public TextMeshProUGUI loadText;

    private void Start()
    {
        RefreshWindow();
    }
    public void SaveListClick(int number)
    {
        saveNumber = number;
        RefreshWindow();
    }
    public void ClickLoad()
    {
        if (!canLoadData[saveNumber - 1])
        {
            Debug.Log("不可读取空存档！");
            return;
        }
        SaveManager.Instance.Load(saveNumber);
        LoadScene();
        EventCenter.Instance.EventTrigger(EventConfig.SIDEEVENTDOWN);
    }
    public void ClosePanel()
    {
        gameObject.SetActive(false);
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
                saveList[i - 1].GetComponent<Image>().color = Color.green;
                Debug.Log("刷新了存档颜色" + i);
            }
        }
        //设置按钮遮罩
        if (!canLoadData[saveNumber - 1])
        {
            loadButtonShade.SetActive(true);
        }
        else
        {
            loadButtonShade.SetActive(false);
        }
    }

    public void LoadScene()
    {
        loadSliderPanel.SetActive(true);
        LoadManager.Instance.LoadSceneAsync("Main", LoadSceneMode.Single, onLoaded: this.LoadEnd, onProgress: this.OnLoading);
    }
    //回调加载中进度
    public void OnLoading(float loadRate)
    {
        loadeSlider.value = loadRate;
        loadText.text = "加载中：" + (int)(loadRate * 100) + "%";
    }

    //回调加载结束
    public void LoadEnd()
    {

    }
}
