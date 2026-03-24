using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardLayout : MonoBehaviour,IPointerExitHandler,IPointerMoveHandler
{
    public int childNumber;
    public GameObject content;
    public GameObject LeftContent;
    public GameObject RightContent;
    public GameObject leftSahde;
    public GameObject rightSahde;
    private List<CardWidth> cards = new List<CardWidth>();  // 卡牌列表

    //左右移动开关
    private bool toLeft = false;
    private bool toRight = false;
    private bool sortType = false;//true为左，false为右
    private int t = 1;//当前移动的卡牌
    private float timer = 0;//计时器
    private float timer2 = 0;//计时器2
    private float moveCardOldPositionX = 0f;

    public float moveSpeed = 1f;
    public int height;//子物体的统一高度
    public int moveCardNumber;//到达多少卡后开始移动
    public float defaultLeftCardPositionX = -740; 
    public float defaultRightCardPositionX = 740;
    public float oldContentL;
    void Start()
    {
        RefreshChild();
        if (cards.Count > 0)
            moveCardOldPositionX = cards[0].mainTransform.localPosition.x;
        ReSetWindow();
    }
    void ReSetWindow()
    {
        float contentWidth = content.GetComponent<RectTransform>().rect.width;
        defaultLeftCardPositionX = -contentWidth / 2;
        defaultRightCardPositionX = contentWidth / 2;
    }
    public void RefreshChild()
    {
        cards.Clear();
        int idx = 0;
        foreach (Transform child in content.transform)
        {
            CardWidth cardRect = child.GetComponent<CardWidth>();
            if (cardRect != null)
            {
                cards.Add(cardRect);
                idx++;
                // 设置默认锚点（中心点）
                cardRect.mainTransform.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.pivot = new Vector2(0.5f, 0.5f);
            }
        }
        foreach (Transform child in LeftContent.transform)
        {
            CardWidth cardRect = child.GetComponent<CardWidth>();
            if (cardRect != null)
            {
                cards.Add(cardRect);
                idx++;
                // 设置默认锚点（中心点）
                cardRect.mainTransform.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.pivot = new Vector2(0.5f, 0.5f);
            }
        }
        foreach (Transform child in RightContent.transform)
        {
            CardWidth cardRect = child.GetComponent<CardWidth>();
            if (cardRect != null)
            {
                cards.Insert(idx,cardRect);  
                // 设置默认锚点（中心点）
                cardRect.mainTransform.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.mainTransform.pivot = new Vector2(0.5f, 0.5f);
            }
        }
    }

    void Update()
    {
        RefreshChild();
        //锁定高度
        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].mainTransform.localPosition = new Vector2(cards[i].mainTransform.localPosition.x,height);
        }
        if (sortType)
        {
            LeftLockCardMaxDistance();
            LeftLockCardMinDistance();
        }
        else
        {
            RightLockCardMaxDistance();
            RightLockCardMinDistance();
        }
        if (toLeft)
        {
            if (timer2 >= 0.01f)
            {
                cards[t].mainTransform.localPosition = new Vector2(cards[t].mainTransform.localPosition.x - moveSpeed, height);
                timer2 = 0;
            }

            if (timer >= 0.02f)
            {
                timer = 0;
                if (moveCardOldPositionX == cards[t].mainTransform.localPosition.x)
                {
                    t++;
                    //Debug.Log("t++了" + t);
                    if (t >= cards.Count)
                    {
                        t = 1;
                        CloseMove();
                    }
                }
                moveCardOldPositionX = cards[t].mainTransform.localPosition.x;
            }
        }
        if(toRight)
        {
            if (timer2 >= 0.01f)
            {
                cards[t].mainTransform.localPosition = new Vector2(cards[t].mainTransform.localPosition.x + moveSpeed, height);
                timer2 = 0;
            }

            if (timer >= 0.02f)
            {
                timer = 0;
                if (moveCardOldPositionX == cards[t].mainTransform.localPosition.x)
                {
                    t--;
                    //Debug.Log("t--了" + t);
                    if (t <= 0)
                    {
                        t = 1;
                        CloseMove();
                    }
                }
                moveCardOldPositionX = cards[t].mainTransform.localPosition.x;
            }
        }
        SetCardLeftOrRight();
        timer += Time.deltaTime;
        timer2 += Time.deltaTime;
        if (sortType)
        {
            LeftLockCardMaxDistance();
            LeftLockCardMinDistance();
        }
        else
        {
            RightLockCardMaxDistance();
            RightLockCardMinDistance();
        }
        //约束左右边界
        if (cards.Count > moveCardNumber)
        {
            cards[0].mainTransform.localPosition = new Vector2(defaultLeftCardPositionX + cards[0].maxDistance,height);
            cards[cards.Count - 1].mainTransform.localPosition = new Vector2(defaultRightCardPositionX - cards[cards.Count - 1].maxDistance, height);
        }
        SetCardLeftOrRight();


        if(oldContentL != content.GetComponent<RectTransform>().rect.width)
        {
            ReSetWindow();
            oldContentL = content.GetComponent<RectTransform>().rect.width;
        }
    }
    public void ToLeft()
    {
        moveCardOldPositionX = -9999;
        sortType = true;
        toLeft = true;
        toRight = false;
        t = 1;
    }
    public void ToRight()
    {
        moveCardOldPositionX = -9999;
        sortType = false;
        toLeft = false;
        toRight = true;
        t = cards.Count - 2;
    }
    public void CloseMove()
    {
        moveCardOldPositionX = -9999;
        sortType = false;
        toLeft = false;
        toRight = false;
        t = 1;
    }
    //锁定卡牌间的最大距离
    public void LeftLockCardMaxDistance()
    {
        for(int i = 0;i < cards.Count;i++)
        {
            float leftCardPositionX = defaultLeftCardPositionX;
            if (i!=0) leftCardPositionX = cards[i - 1].mainTransform.localPosition.x;
            if (cards[i].mainTransform.localPosition.x - leftCardPositionX > cards[i].maxDistance)
            {
                cards[i].mainTransform.localPosition = new Vector2 (leftCardPositionX + cards[i].maxDistance,height);
            }
        }
        for (int i = cards.Count - 1; i >= 0; i--)
        {
            float rightCardPositionX = defaultRightCardPositionX;
            if (i != cards.Count - 1) rightCardPositionX = cards[i + 1].mainTransform.localPosition.x;
            if (rightCardPositionX - cards[i].mainTransform.localPosition.x > cards[i].maxDistance)
            {
                    cards[i].mainTransform.localPosition = new Vector2(rightCardPositionX - cards[i].maxDistance, height);
            }
        }
    }
    //锁定卡牌间的最小距离
    public void LeftLockCardMinDistance()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            float leftCardPositionX = defaultLeftCardPositionX;
            if (i != 0) leftCardPositionX = cards[i - 1].mainTransform.localPosition.x;
            if (cards[i].mainTransform.localPosition.x - leftCardPositionX < cards[i].minDistance)
            {
                cards[i].mainTransform.localPosition = new Vector2(leftCardPositionX + cards[i].minDistance, height);
            }
        }
        for (int i = cards.Count - 1; i >= 0; i--)
        {
            float rightCardPositionX = defaultRightCardPositionX;
            if (i != cards.Count - 1) rightCardPositionX = cards[i + 1].mainTransform.localPosition.x;
            if (rightCardPositionX - cards[i].mainTransform.localPosition.x < cards[i].minDistance)
            {
                cards[i].mainTransform.localPosition = new Vector2(rightCardPositionX - cards[i].minDistance, height);
            }
        }
    }
    public void RightLockCardMaxDistance()
    {
        for (int i = cards.Count - 1; i >= 0; i--)
        {
            float rightCardPositionX = defaultRightCardPositionX;
            if (i != cards.Count - 1) rightCardPositionX = cards[i + 1].mainTransform.localPosition.x;
            if (rightCardPositionX - cards[i].mainTransform.localPosition.x > cards[i].maxDistance)
            {
                cards[i].mainTransform.localPosition = new Vector2(rightCardPositionX - cards[i].maxDistance, height);
            }
        }
        for (int i = 0; i < cards.Count; i++)
        {
            float leftCardPositionX = defaultLeftCardPositionX;
            if (i != 0) leftCardPositionX = cards[i - 1].mainTransform.localPosition.x;
            if (cards[i].mainTransform.localPosition.x - leftCardPositionX > cards[i].maxDistance)
            {
                cards[i].mainTransform.localPosition = new Vector2(leftCardPositionX + cards[i].maxDistance, height);
            }
        }
    }
    public void RightLockCardMinDistance()
    {
        for (int i = cards.Count - 1; i >= 0; i--)
        {
            float rightCardPositionX = defaultRightCardPositionX;
            if (i != cards.Count - 1) rightCardPositionX = cards[i + 1].mainTransform.localPosition.x;
            if (rightCardPositionX - cards[i].mainTransform.localPosition.x < cards[i].minDistance)
            {
                //Debug.Log(cards[i].gameObject.name + "的最小距离为" + cards[i].minDistance);
                cards[i].mainTransform.localPosition = new Vector2(rightCardPositionX - cards[i].minDistance, height);
            }
            if (cards[i].minDistance > 100)
            {
                if(i + 1 <= cards.Count - 1)
                {
                    cards[i+1].mainTransform.localPosition = new Vector2(cards[i + 1].mainTransform.localPosition.x + cards[i].minDistance, height);
                    Debug.Log(cards[i + 1].gameObject.name + "强制位移到了" + cards[i + 1].mainTransform.localPosition.x + cards[i].minDistance);
                    cards[i].minDistance = cards[i].targetMinDistance;
                }
            }
        }
        for (int i = 0; i < cards.Count; i++)
        {
            float leftCardPositionX = defaultLeftCardPositionX;
            if (i != 0) leftCardPositionX = cards[i - 1].mainTransform.localPosition.x;
            if (cards[i].mainTransform.localPosition.x - leftCardPositionX < cards[i].minDistance)
            {
                //Debug.Log(cards[i].gameObject.name + "的最小距离为" + cards[i].minDistance);
                cards[i].mainTransform.localPosition = new Vector2(leftCardPositionX + cards[i].minDistance, height);
            }
        }
    }

    public void SetCardLeftOrRight()
    {
        for(int i= 0; i < cards.Count; i++)
        {
            if (cards[i].mainTransform.localPosition.x < 0 && cards[i].mainTransform.parent != LeftContent.transform)
            {
                cards[i].mainTransform.SetParent(LeftContent.transform);
                //Debug.Log("成功设置为左，当前位置为：" + i + " " + cards[i].mainTransform.localPosition.x);
            }
            else if (cards[i].mainTransform.localPosition.x > 0 && cards[i].mainTransform.parent != RightContent.transform)
            {
                cards[i].mainTransform.SetParent(RightContent.transform);
                //Debug.Log("成功设置为右，当前位置为：" + i + " " + cards[i].mainTransform.localPosition.x);
            }
        }
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        CloseMove();
    }
    void IPointerMoveHandler.OnPointerMove(PointerEventData eventData)
    {
        // 存储射线检测结果
        List<RaycastResult> results = new List<RaycastResult>();

        // 执行射线检测
        EventSystem.current.RaycastAll(eventData, results);

        int moveType = 0;//0关闭移动，1向左移动，2向右移动
        foreach (RaycastResult result in results)
        {
            if(result.gameObject == leftSahde)
            {
                moveType = 1;
            }
            if(result.gameObject == rightSahde)
            {
                moveType = 2;
            }
        }
        if (moveType == 1 && moveCardNumber < cards.Count)
        {
            if(!toLeft)
            {
                ToLeft();
            }
        }
        if (moveType == 2 && moveCardNumber < cards.Count)
        {
            if(!toRight)
            {
                ToRight();
            }
        }

        if (moveType == 0) { CloseMove(); }
        //Debug.Log(eventData.pointerEnter.name);
    }
}
