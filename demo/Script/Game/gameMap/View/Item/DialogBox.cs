using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogBox : MonoBehaviour
{
    [Header("组件引用")]
    [SerializeField] private TextMeshProUGUI bubbleText;
    [SerializeField] private Image bubbleBackground;

    [Header("尺寸设置")]
    [SerializeField] private Vector2 padding = new Vector2(20, 15);
    [SerializeField] private float maxWidth = 300f;

    public RectTransform rectTransform;
    private ContentSizeFitter sizeFitter;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        sizeFitter = GetComponent<ContentSizeFitter>();

        // 设置左下角锚点
        rectTransform.anchorMin = new Vector2(0, 0);
        rectTransform.anchorMax = new Vector2(0, 0);
        rectTransform.pivot = new Vector2(0, 0);
    }

    // 设置显示文本
    public void SetText(string text)
    {
        if (bubbleText != null)
        {
            bubbleText.text = text;
            UpdateBubbleSize();
            UpdateBubbleSize();
        }
    }

    // 设置位置（左下角为基准）
    public void SetPosition(Vector2 position)
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = position;
        }
    }

    // 更新气泡尺寸
    void UpdateBubbleSize()
    {
        if (bubbleText == null) return;

        // 强制布局更新
        LayoutRebuilder.ForceRebuildLayoutImmediate(bubbleText.rectTransform);

        // 获取文本的理想尺寸
        Vector2 textSize = bubbleText.GetPreferredValues();

        // 计算气泡尺寸（添加内边距）
        float width = Mathf.Min(textSize.x + padding.x, maxWidth);
        float height = textSize.y + padding.y;

        // 设置气泡尺寸
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

        // 启用文本自动换行
        bubbleText.enableWordWrapping = true;
        bubbleText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width - padding.x);
    }
}