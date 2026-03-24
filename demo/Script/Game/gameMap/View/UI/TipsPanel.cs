using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;

public class TipsPanel : MonoBehaviour
{
    public Animator anim;
    public TextMeshProUGUI tipsText;
    public RectTransform centerIMG;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(AnimationPlay());
        //SetTips("请输入文本");

        //播放音效
        SoundManager.instance.PlayButtonClick("TipsShowSound");
    }

    public void SetTips(string str)
    {
        Debug.Log(tipsText.name);
        if (tipsText != null)
        {
            tipsText.text = str;
        }
        else
        {
            tipsText.text = "Message Not Found!";
        }

        Vector2 textSize = tipsText.GetPreferredValues();
        centerIMG.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textSize.x+20);
    }

    public IEnumerator AnimationPlay()
    {
 
        yield return new WaitForSeconds(3f);
        anim.SetBool("Destory", true);
        yield return new WaitForSeconds(0.8f);
        DestroyTips();


    }
    void DestroyTips()
    {
        Destroy(gameObject);
    }
}
