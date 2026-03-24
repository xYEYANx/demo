using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinVfx : MonoBehaviour
{
    private float timer = 0;
    [Header("旋转1度的时间周期")]
    public float spinTime = 0.02f;
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spinTime)
        {
            timer = 0;
            transform.Rotate(0, 0, 1);
        }
    }
}
