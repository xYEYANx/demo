using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableBackgroundWithBounds : MonoBehaviour, IDragHandler, IScrollHandler, IPointerDownHandler
{
    private RectTransform rectTransform;
    private Canvas parentCanvas;
    private Vector2 originalPosition;
    private Vector3 originalScale;
    private Vector2 canvasSize;

    [Header("拖动设置")]
    public bool enableDrag = true;
    public float dragSensitivity = 1f;

    [Header("缩放设置")]
    public bool enableZoom = true;
    public float minScale = 1f;
    public float maxScale = 3f;
    public float zoomSensitivity = 0.1f;

    [Header("边界限制")]
    public bool enableBoundaries = true;
    public float boundaryPadding = 50f; // 边界内边距

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
        originalPosition = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;

        // 获取Canvas尺寸
        canvasSize = parentCanvas.GetComponent<RectTransform>().sizeDelta;
    }

    void Update()
    {
        
    }

    // 拖动处理
    public void OnDrag(PointerEventData eventData)
    {
        if (!enableDrag) return;

        Vector2 delta = eventData.delta / parentCanvas.scaleFactor;
        rectTransform.anchoredPosition += delta * dragSensitivity;

        if (enableBoundaries)
        {
            ClampToBoundariesImmediate();
        }
    }

    // 滚轮缩放处理
    public void OnScroll(PointerEventData eventData)
    {
        if (!enableZoom) return;

        // 保存缩放前的状态
        Vector3 oldScale = rectTransform.localScale;
        Vector2 oldPivot = rectTransform.pivot;
        Vector2 oldPosition = rectTransform.anchoredPosition;

        // 获取鼠标在背景板上的局部坐标
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            // 计算缩放中心点
            Vector2 pivotPosition = new Vector2(
                (localPoint.x / rectTransform.rect.width) + 0.5f,
                (localPoint.y / rectTransform.rect.height) + 0.5f);

            rectTransform.pivot = pivotPosition;

            float zoomFactor = 1 + eventData.scrollDelta.y * zoomSensitivity;
            Vector3 newScale = oldScale * zoomFactor;
            newScale.x = Mathf.Clamp(newScale.x, minScale, maxScale);
            newScale.y = Mathf.Clamp(newScale.y, minScale, maxScale);

            rectTransform.localScale = newScale;

            // 恢复原始中心点
            rectTransform.pivot = oldPivot;
        }

        if (enableBoundaries)
        {
            ClampToBoundariesImmediate();
        }
    }

    // 立即边界限制
    private void ClampToBoundariesImmediate()
    {
        Vector2 backgroundSize = GetScaledBackgroundSize();
        Vector2 currentPosition = rectTransform.anchoredPosition;

        // 计算边界限制
        float minX = -(backgroundSize.x - canvasSize.x) / 2 - boundaryPadding;
        float maxX = (backgroundSize.x - canvasSize.x) / 2 + boundaryPadding;
        float minY = -(backgroundSize.y - canvasSize.y) / 2 - boundaryPadding;
        float maxY = (backgroundSize.y - canvasSize.y) / 2 + boundaryPadding;

        // 如果背景小于画布，则居中显示
        if (backgroundSize.x <= canvasSize.x)
        {
            minX = maxX = 0;
        }
        if (backgroundSize.y <= canvasSize.y)
        {
            minY = maxY = 0;
        }

        currentPosition.x = Mathf.Clamp(currentPosition.x, minX, maxX);
        currentPosition.y = Mathf.Clamp(currentPosition.y, minY, maxY);

        rectTransform.anchoredPosition = currentPosition;
    }

    // 获取缩放后的背景板尺寸
    private Vector2 GetScaledBackgroundSize()
    {
        Vector2 originalSize = rectTransform.sizeDelta;
        Vector3 scale = rectTransform.localScale;
        return new Vector2(originalSize.x * scale.x, originalSize.y * scale.y);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        eventData.Use();
    }

    // 重置背景板
    public void ResetBackground()
    {
        rectTransform.anchoredPosition = originalPosition;
        rectTransform.localScale = originalScale;
    }

    // 检查是否在边界内
    public bool IsWithinBounds()
    {
        Vector2 backgroundSize = GetScaledBackgroundSize();
        Vector2 currentPosition = rectTransform.anchoredPosition;

        float minX = -(backgroundSize.x - canvasSize.x) / 2;
        float maxX = (backgroundSize.x - canvasSize.x) / 2;
        float minY = -(backgroundSize.y - canvasSize.y) / 2;
        float maxY = (backgroundSize.y - canvasSize.y) / 2;

        return currentPosition.x >= minX && currentPosition.x <= maxX &&
               currentPosition.y >= minY && currentPosition.y <= maxY;
    }

    // 强制移动到边界内
    public void ForceToBounds()
    {
        ClampToBoundariesImmediate();
    }
}