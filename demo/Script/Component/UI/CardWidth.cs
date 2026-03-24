using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;

public class CardWidth : MonoBehaviour
{
    public RectTransform mainTransform;
    public int maxDistance = 0;
    public int minDistance = 0;
    public int targetMinDistance = 0;

    public void Awake()
    {
        //StartCoroutine(CloseCreateDistance());
    }

    public IEnumerator CloseCreateDistance()
    {
        yield return new WaitForSeconds(0.5f);
        minDistance = targetMinDistance;
    }
}
