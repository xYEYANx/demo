using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingPanel : UIBase
{
    private SettingModel settingModel;

    public GameObject HuaMian;
    public GameObject YinLiang;
    public GameObject CunDang;
    public GameObject TuiChu;

    public Button ToHuaMian;
    public Button ToYinLiang;
    public Button ToCunDang;
    public Button ToTuiChu;
    public Sprite buttonSprite;
    public Sprite buttonSpriteSelect;

    public TMP_Dropdown resDropdown;
    public TMP_Dropdown fpsDropdown;
    public TMP_Dropdown windowDropdown;

    public Slider effectSlider;
    public Slider bgmSlider;
    public Slider allVolumeSilider;

    //存档页面相关
    public List<Button> saveList;
    public List<bool> canLoadData = new List<bool>();
    private int saveNumber = 1;

    public void Start()
    {
        SetData();
    }
    public override void SetData()
    {
        SettingModel settingData = SaveManager.Instance.LoadSetting();
        if(settingData != null )
        {
            settingModel = settingData;
        }
        else
        {
            settingModel = new SettingModel();
            Debug.LogWarning("未查找到配置文件，以按默认设置");
        }
        RefreshSetting();
    }
    public void RefreshSetting()
    {
        resDropdown.value = settingModel.res;
        fpsDropdown.value = settingModel.fps;
        windowDropdown.value = settingModel.windowModle;

        effectSlider.value = settingModel.effectVolume;
        bgmSlider.value = settingModel.bgm;
        allVolumeSilider.value = settingModel.AllVolume;

        RefreshSaveWindow();
        ToHuaMian.image.sprite = buttonSpriteSelect;
        HuaMian.SetActive(true);
        YinLiang.SetActive(false);
        CunDang.SetActive(false);
        TuiChu.SetActive(false);

    }

    #region 存档
    public void SaveListClick(int number)
    {
        saveNumber = number;
        RefreshSaveWindow();
    }
    public void ClickSave()
    {
        SaveManager.Instance.Save(saveNumber);
        UIManager.Instance.ShowTips("存档成功");
        RefreshSaveWindow();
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
        UIManager.Instance.ClosePanel(PathName.settingPanel);
    }
    public void RefreshSaveWindow()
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
    }
    #endregion

    public void ClickChangeWindowButton(int idx)
    {
        HuaMian.SetActive(idx == 0);
        YinLiang.SetActive(idx == 1);
        CunDang.SetActive(idx == 2);
        TuiChu.SetActive(idx == 3);

        if(idx == 0)
        {
            ToHuaMian.image.sprite = buttonSpriteSelect;
            ToYinLiang.image.sprite = buttonSprite;
            ToCunDang.image.sprite = buttonSprite;
            ToTuiChu.image.sprite = buttonSprite;
        }
        else if(idx == 1)
        {
            ToHuaMian.image.sprite = buttonSprite;
            ToYinLiang.image.sprite = buttonSpriteSelect;
            ToCunDang.image.sprite = buttonSprite;
            ToTuiChu.image.sprite = buttonSprite;
        }
        else if( idx == 2)
        {
            ToHuaMian.image.sprite = buttonSprite;
            ToYinLiang.image.sprite = buttonSprite;
            ToCunDang.image.sprite = buttonSpriteSelect;
            ToTuiChu.image.sprite = buttonSprite;
        }
        else
        {
            ToHuaMian.image.sprite = buttonSprite;
            ToYinLiang.image.sprite = buttonSprite;
            ToCunDang.image.sprite = buttonSprite;
            ToTuiChu.image.sprite = buttonSpriteSelect;
        }
    }

    public void ClickSureButton()
    {
        settingModel.res = resDropdown.value;
        settingModel.fps = fpsDropdown.value;
        settingModel.windowModle = windowDropdown.value;
        settingModel.effectVolume = effectSlider.value;
        settingModel.bgm = bgmSlider.value;
        settingModel.AllVolume = allVolumeSilider.value;

        SaveManager.Instance.SaveSetting(settingModel);
        StartSetting();
    }
    public void ClosePanel()
    {
        UIManager.Instance.ClosePanel(PathName.settingPanel);
    }

    public void StartSetting()
    {
        //分辨率
        int res_w = 1920;
        int res_h = 1080;
        if (settingModel.res == 0) { res_w = 1920; res_h = 1080; }
        if (settingModel.res == 1) { res_w = 2560; res_h = 1440; }
        if (settingModel.res == 2) { res_w = 3440; res_h = 1440; }
        if (settingModel.res == 3) { res_w = 3840; res_h = 2160; }

        //帧数
        int fps = 60;
        if(settingModel.fps == 0) { fps = 30; }
        if (settingModel.fps == 1) { fps = 60; }
        if (settingModel.fps == 2) { fps = 120; }
        if (settingModel.fps == 3) { fps = -1; }

        //窗口模式
        var window = FullScreenMode.Windowed;
        if(settingModel.windowModle == 0) { window = FullScreenMode.Windowed; }
        if (settingModel.windowModle == 1) { window = FullScreenMode.FullScreenWindow; }
        if (settingModel.windowModle == 2) { window = FullScreenMode.ExclusiveFullScreen; }

        //设置窗口
        Debug.Log(res_w + " " + res_h);
        Screen.SetResolution(res_w, res_h, window);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fps;

        //音量
        SoundManager.instance.SettingVolume(settingModel.effectVolume, settingModel.bgm, settingModel.AllVolume);
    }

    public void ExitGame()
    {
        SoundManager.instance.PlayBGM("BGM_Next");
        UIManager.Instance.CloseAllPanel();
        ObjectPool.Instance.ClearObjectPool();
        SceneManager.LoadScene("Start");
    }
}
