using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageNum : MonoBehaviour
{
    public TextMeshProUGUI text;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void DestroySelf()
    {
        // 销毁当前物体（延迟 0 秒，确保动画完全播放完）
        ObjectPool.Instance.PushDestroy(gameObject);
    }

    public void refreshDamage(float num) 
    {
        text.text = "-" + num;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
