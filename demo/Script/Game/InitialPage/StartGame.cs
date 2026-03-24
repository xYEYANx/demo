using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartGame : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject newGameNamePanel;
    public TMP_InputField newName;
    public Animation tips;
    public TextMeshProUGUI tipsText;
    public GameObject loadPanel;

    public GameObject loadSliderPanel;
    public Slider loadeSlider;
    public TextMeshProUGUI loadText;


    void Start()
    {
        //数据初始化
        ConfigManager.Instance.init();
        SoundManager.instance.PlayBGM("BGM_Next");
        loadPanel.SetActive(false);
        loadSliderPanel.SetActive(false);
        LoadSetting();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void NewGame()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        newGameNamePanel.SetActive(true);
        //GameMoudle.Instance.InitGameData();
        ////SceneManager.LoadScene("Main");
        //LoadScene();
    }
    public void ClickSureName()
    {
        if(newName.text.Length>0 &&newName.text.Length < 6)
        {
            GameMoudle.Instance.YourName = newName.text;
            GameMoudle.Instance.InitGameData();
            LoadScene();
        }
        else
        {
            tips.gameObject.SetActive (true);
            tipsText.text = "请符合输入规范";
            tips.Play("startGameTip");
        }
    }
    public void LoadGame()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
        loadPanel.SetActive(true);
    }
    public void ExitGame()
    {
        SoundManager.instance.PlayButtonClick("NormalClick");
#if UNITY_EDITOR
        // 在编辑器中停止运行
        UnityEditor.EditorApplication.isPlaying = false;
#else
            // 在打包后的游戏中退出
            Application.Quit();
#endif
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

    public void LoadSetting()
    {
        SettingModel settingModel = SaveManager.Instance.LoadSetting();
        //分辨率
        int res_w = 1920;
        int res_h = 1080;
        if (settingModel.res == 0) { res_w = 1920; res_h = 1080; }
        if (settingModel.res == 1) { res_w = 2560; res_h = 1440; }
        if (settingModel.res == 2) { res_w = 3440; res_h = 1440; }
        if (settingModel.res == 3) { res_w = 3840; res_h = 2160; }

        //帧数
        int fps = 60;
        if (settingModel.fps == 0) { fps = 30; }
        if (settingModel.fps == 1) { fps = 60; }
        if (settingModel.fps == 2) { fps = 120; }
        if (settingModel.fps == 3) { fps = -1; }

        //窗口模式
        var window = FullScreenMode.Windowed;
        if (settingModel.windowModle == 0) { window = FullScreenMode.Windowed; }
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
}
