using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TipsLayout : MonoBehaviour
{
    public GameObject tips;
    public List<string> tipsList = new List<string>();
    public float timer = 0;
    // Start is called before the first frame update
    void Awake()
    {
        EventCenter.Instance.AddEventListener<string>(EventConfig.SHOWTIPSPANEL, ShowTips);
    }
    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener<string>(EventConfig.SHOWTIPSPANEL, ShowTips);
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if (tipsList.Count > 0 && timer > 1.5f)
        {
            GameObject TipsPanel = Instantiate(tips, transform);
            TipsPanel.GetComponent<TipsPanel>().SetTips(tipsList[0]);
            tipsList.RemoveAt(0);
            timer = 0;
        }
    }

    public void ShowTips(string text)
    {
        tipsList.Add(text);
    }
}
