using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingModel
{
    //当前画面
    public int nowWindow = 0;
    //界面设置
    public int res = 0;//分辨率0-1920，1-2560，2-3440，3-3840
    public int fps = 3;//帧数0-30,1-60,2-120,3-unlimited
    public int windowModle = 0;//窗口模式0-窗口，1-无边框窗口，2-全屏幕

    //音量设置
    public float effectVolume = 1;//效果音量
    public float bgm = 1;//背景音量
    public float AllVolume = 1;//全局音量


    public void ReLoad(SettingModel settingModel)
    {
        res = settingModel.res;
        fps = settingModel.fps;
        windowModle = settingModel.windowModle;
        effectVolume = settingModel.effectVolume;
        bgm = settingModel.bgm;
        AllVolume = settingModel.AllVolume;
    }
    public SettingModel() { }
}
