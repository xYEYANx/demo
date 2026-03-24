using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class TypewriterEffect : MonoBehaviour
{

    public float charsPerSecond = 0.05f;//打字时间间隔
    public Scrollbar scrollbar;
    private string words;//保存需要显示的文字

    private bool isActive = false;
    private bool isFinished = false;
    private float timer;//计时器
    private TextMeshProUGUI myText;
    private int currentPos = 0;//当前打字位置

    // Use this for initialization
    void Start()
    {
        //timer = 0;
        //isActive = true;
        //charsPerSecond = Mathf.Max(0.05f, charsPerSecond);
        //myText = GetComponent<TextMeshProUGUI>();
        //words = myText.text;
        //myText.text = "";//获取Text的文本信息，保存到words中，然后动态更新文本显示内容，实现打字机的效果
    }

    public void ReStart()
    {
        timer = 0;
        isActive = true;
        charsPerSecond = Mathf.Max(0.05f, charsPerSecond);
        myText = GetComponent<TextMeshProUGUI>();
        words = myText.text;
        myText.text = "";//获取Text的文本信息，保存到words中，然后动态更新文本显示内容，实现打字机的效果
    }

    // Update is called once per frame
    void Update()
    {
        OnStartWriter();
        //Debug.Log (isActive);
        if (Input.GetMouseButton(0) && isActive == true)
        {
            OnFinish();
            StartCoroutine(ChengeScrollbarValueByTime());
        }
        FinishWrite();
    }

    public void StartEffect()
    {
        isActive = true;
    }
    /// <summary>
    /// 执行打字任务
    /// </summary>
    void OnStartWriter()
    {

        if (isActive)
        {
            timer += Time.deltaTime;
            if (timer >= charsPerSecond)
            {//判断计时器时间是否到达
                timer = 0;
                currentPos++;
                if (currentPos > words.Length)
                {
                    currentPos = words.Length;
                }
                myText.text = words.Substring(0, currentPos);//刷新文本显示内容
                ChangeScrollbarValue();

                if (currentPos >= words.Length)
                {
                    OnFinish();
                }
            }

        }
    }
    void FinishWrite()
    {
        if(isFinished)
        {
            timer += Time.deltaTime;
            if (timer >= charsPerSecond)
            {//判断计时器时间是否到达
                myText.text = myText.text + " ";
            }
        }
    }
    /// <summary>
    /// 结束打字，初始化数据
    /// </summary>
    void OnFinish()
    {
        isActive = false;
        isFinished = true;
        timer = 0;
        currentPos = 0;
        myText.text = words;
        EventCenter.Instance.EventTrigger(EventConfig.CLICKTEXTDOWN);
        StartCoroutine(ChengeFinish());//优化手段
    }

    public IEnumerator ChengeFinish()
    {
        yield return new WaitForSeconds(0.5f);
        isFinished = false;
    }

    public void ChangeScrollbarValue()
    {
        scrollbar.value = 0;
    }
    public IEnumerator ChengeScrollbarValueByTime()
    {
        yield return new WaitForSeconds(0.1f);
        scrollbar.value = 0;
    }
}
