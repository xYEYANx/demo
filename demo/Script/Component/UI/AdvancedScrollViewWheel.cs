using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class AdvancedScrollViewWheel : MonoBehaviour, IScrollHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("组件引用")]
    public ScrollRect scrollRect;
    public Scrollbar verticalScrollbar;
    public Scrollbar horizontalScrollbar;

    [Header("滚轮设置")]
    public float wheelSensitivity = 0.05f;
    public float pageScrollSensitivity = 0.3f;

    [Header("滚动条行为")]
    public bool autoHideScrollbars = true;
    public float scrollbarHideDelay = 2f;
    public bool smoothScrollbarHiding = true;

    private bool isMouseOver = false;
    private Coroutine hideScrollbarsCoroutine;

    private RectTransform Batton;

    void Start()
    {
        Batton = scrollRect.content.GetChild(0).GetComponent<RectTransform>();
        InitializeComponents();
        UpdateScrollbarVisibility(false);
    }
    private void FixedUpdate()
    {
        if (Batton != null)
        {
            scrollRect.content.sizeDelta = new Vector2(0, Batton.rect.height * scrollRect.content.childCount);
            //Debug.Log(Batton.rect.height + "  " + scrollRect.content.childCount);
        }
    }
    void InitializeComponents()
    {
        if (scrollRect == null)
            scrollRect = GetComponent<ScrollRect>();

        if (verticalScrollbar == null && scrollRect.verticalScrollbar != null)
            verticalScrollbar = scrollRect.verticalScrollbar;

        if (horizontalScrollbar == null && scrollRect.horizontalScrollbar != null)
            horizontalScrollbar = scrollRect.horizontalScrollbar;
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (!isMouseOver || scrollRect == null) return;

        float scrollDelta = eventData.scrollDelta.y;

        // 检测是否按住Ctrl键进行页面滚动
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
        {
            scrollDelta *= pageScrollSensitivity;
        }
        else
        {
            scrollDelta *= wheelSensitivity;
        }

        ApplyScroll(scrollDelta);
        ShowScrollbarsTemporarily();
    }

    private void ApplyScroll(float delta)
    {
        if (scrollRect.vertical)
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition + delta
            );
        }

        if (scrollRect.horizontal)
        {
            scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(
                scrollRect.horizontalNormalizedPosition + delta
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isMouseOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMouseOver = false;
    }

    void ShowScrollbarsTemporarily()
    {
        if (!autoHideScrollbars) return;

        UpdateScrollbarVisibility(true);

        if (hideScrollbarsCoroutine != null)
            StopCoroutine(hideScrollbarsCoroutine);

        hideScrollbarsCoroutine = StartCoroutine(HideScrollbarsAfterDelay());
    }

    IEnumerator HideScrollbarsAfterDelay()
    {
        yield return new WaitForSeconds(scrollbarHideDelay);

        if (smoothScrollbarHiding)
        {
            yield return StartCoroutine(FadeOutScrollbars());
        }
        else
        {
            UpdateScrollbarVisibility(false);
        }
    }

    IEnumerator FadeOutScrollbars()
    {
        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            SetScrollbarsAlpha(alpha);
            yield return null;
        }

        UpdateScrollbarVisibility(false);
    }

    void UpdateScrollbarVisibility(bool visible)
    {
        if (verticalScrollbar != null)
        {
            verticalScrollbar.gameObject.SetActive(visible);
            if (visible) SetScrollbarsAlpha(1f);
        }

        if (horizontalScrollbar != null)
        {
            horizontalScrollbar.gameObject.SetActive(visible);
            if (visible) SetScrollbarsAlpha(1f);
        }
    }

    void SetScrollbarsAlpha(float alpha)
    {
        if (verticalScrollbar != null)
        {
            Image[] images = verticalScrollbar.GetComponentsInChildren<Image>();
            foreach (Image img in images)
            {
                Color color = img.color;
                color.a = alpha;
                img.color = color;
            }
        }

        if (horizontalScrollbar != null)
        {
            Image[] images = horizontalScrollbar.GetComponentsInChildren<Image>();
            foreach (Image img in images)
            {
                Color color = img.color;
                color.a = alpha;
                img.color = color;
            }
        }
    }

}