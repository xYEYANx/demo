using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SingleSoundMoudle
{
    public string soundName;
    public AudioClip clip;
}

[Serializable]
public class ButtonSoundMoudle
{
    public AudioSource audioSource;
    public List<SingleSoundMoudle> clickSounds = new List<SingleSoundMoudle>();

    public void Setting()
    {
        audioSource.volume = 1.0f;      // 音量 0-1
        audioSource.pitch = 1.0f;       // 音调
        audioSource.loop = true;        // 循环播放
        audioSource.spatialBlend = 0f; // 3D音效混合（0=2D，1=3D）
    }
    public void SettingVolume(float V)
    {
        audioSource.volume = V;
    }
    public void PlayOneSound(string name)
    {
        SingleSoundMoudle item = clickSounds.Find(item => item.soundName == name);
        if (item == null)
        {
            Debug.Log("无法找到音频！");
            return;
        }
        audioSource.PlayOneShot(item.clip);
    }
}
[Serializable]
public class BGM_Moudle
{
    public AudioSource audioSource;
    public List<SingleSoundMoudle> BackGoundMusics = new List<SingleSoundMoudle>();

    public void Setting()
    {
        audioSource.volume = 1.0f;      // 音量 0-1
        audioSource.pitch = 1.0f;       // 音调
        audioSource.loop = true;        // 循环播放
        audioSource.spatialBlend = 0f; // 3D音效混合（0=2D，1=3D）
    }
    public void SettingVolume(float V)
    {
        audioSource.volume = V;
    }
    public void PlayMusic(string name)
    {
        SingleSoundMoudle item = BackGoundMusics.Find(item => item.soundName == name);
        if (item == null)
        {
            Debug.Log("无法找到音频！");
            return;
        }
        audioSource.clip = item.clip;
        audioSource.Play();
    }
}

[Serializable]
public class AnimSoundMoudle
{
    public AudioSource audioSource;
    public List<SingleSoundMoudle> animSounds = new List<SingleSoundMoudle>();

    public void Setting()
    {
        audioSource.volume = 1.0f;      // 音量 0-1
        audioSource.pitch = 1.0f;       // 音调
        audioSource.loop = true;        // 循环播放
        audioSource.spatialBlend = 0f; // 3D音效混合（0=2D，1=3D）
    }
    public void SettingVolume(float V)
    {
        audioSource.volume = V;
    }
    public void PlayOneSound(string name)
    {
        SingleSoundMoudle item = animSounds.Find(item => item.soundName == name);
        if (item == null)
        {
            Debug.Log("无法找到音频！" + name);
            return;
        }
        audioSource.PlayOneShot(item.clip);
    }
}

public class SoundManager : MonoBehaviour
{
    //#region 单例设置
    //public static SoundManager instance;
    //private void Awake()
    //{
    //    if (instance != null)
    //        Destroy(instance.gameObject);
    //    else
    //        instance = this;
    //}
    //#endregion
    #region MonoBehaviour单例
    private static SoundManager _instance;
    private static readonly object _lock = new object();
    // 外部访问入口（懒加载+线程安全）
    public static SoundManager instance
    {
        get
        {
            // 线程安全检查
            lock (_lock)
            {
                // 若实例为空，尝试在场景中查找
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SoundManager>();

                    // 若场景中未找到，自动创建一个挂载单例的 GameObject
                    if (_instance == null)
                    {
                        GameObject singletonObj = new GameObject(typeof(SoundManager).Name + "_Singleton");
                        _instance = singletonObj.AddComponent<SoundManager>();
                        Debug.Log($"场景中未找到 {typeof(SoundManager).Name}，已自动创建实例！");
                    }
                }
                return _instance;
            }
        }
    }
    void Awake()
    {
        // 若实例未初始化，当前对象作为实例
        if (_instance == null)
        {
            _instance = this as SoundManager;
            DontDestroyOnLoad(gameObject); // 可选：注释则随场景销毁，保留则跨场景持久化
        }
        else
        {
            // 若已存在实例，销毁当前重复对象
            Destroy(gameObject);
            Debug.LogWarning($"已存在 {typeof(SoundManager).Name} 实例，当前重复对象已销毁！");
        }
    }
    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
    #endregion

    public ButtonSoundMoudle buttonSoundMoudle = new ButtonSoundMoudle();
    public BGM_Moudle bgm_Moudle = new BGM_Moudle();
    public AnimSoundMoudle animSound = new AnimSoundMoudle();

    public void PlayBGM(string name)
    {
        bgm_Moudle.PlayMusic(name);
    }
    public void PlayButtonClick(string name)
    {
        buttonSoundMoudle.PlayOneSound(name);
    }

    public void PlayAnimSound(string name)
    {
        animSound.PlayOneSound(name);
    }

    public void SettingVolume(float effectV,float bgmV,float allV)
    {
        buttonSoundMoudle.SettingVolume(effectV * allV);
        bgm_Moudle.SettingVolume(bgmV * allV);
        animSound.SettingVolume(effectV * allV);
    }
}
