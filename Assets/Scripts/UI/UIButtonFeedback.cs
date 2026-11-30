using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Soft hover/press feedback for uGUI buttons: swaps the 9-slice sprite,
/// scales slightly and fades an optional glow. Uses unscaled time so it
/// still animates while the game is paused.
/// </summary>
[RequireComponent(typeof(Button))]
public class UIButtonFeedback : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler
{
    [Header("Visual")]
    [SerializeField] private Image target;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hoverSprite;
    [SerializeField] private Sprite pressedSprite;
    [SerializeField] private Sprite disabledSprite;
    [SerializeField] private Graphic glow;

    [Header("Motion")]
    [SerializeField] private float hoverScale = 1.025f;
    [SerializeField] private float pressScale = 0.985f;
    [SerializeField] private float speed = 14f;
    [SerializeField] private float glowAlpha = 0.22f;

    private Button button;
    private Selectable selectable;
    private Vector3 baseScale;
    private float targetScale = 1f;
    private bool hovering;
    private bool pressing;

    private void Awake()
    {
        button = GetComponent<Button>();
        selectable = GetComponent<Selectable>();

        if (target == null)
            target = GetComponent<Image>();

        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        baseScale = transform.localScale;
        targetScale = 1f;
        hovering = false;
        pressing = false;
        ApplySprite();
        ApplyGlow(0f);
    }

    private void OnDisable()
    {
        transform.localScale = baseScale;
        ApplyGlow(0f);
    }

    private void Update()
    {
        float scale = Mathf.Lerp(transform.localScale.x, targetScale, speed * Time.unscaledDeltaTime);
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
        Refresh();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        pressing = false;
        Refresh();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressing = true;
        Refresh();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressing = false;
        Refresh();
    }

    public void OnSelect(BaseEventData eventData)
    {
        hovering = true;
        Refresh();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        hovering = false;
        pressing = false;
        Refresh();
    }

    private void Refresh()
    {
        if (selectable != null && !selectable.interactable)
        {
            targetScale = 1f;
            ApplySprite();
            ApplyGlow(0f);
            return;
        }

        targetScale = pressing ? pressScale : hovering ? hoverScale : 1f;
        ApplySprite();
        ApplyGlow(hovering && !pressing ? glowAlpha : 0f);
    }

    private void ApplySprite()
    {
        if (target == null)
            return;

        bool enabled = selectable == null || selectable.interactable;
        Sprite sprite = normalSprite;

        if (!enabled)
            sprite = disabledSprite != null ? disabledSprite : normalSprite;
        else if (pressing)
            sprite = pressedSprite != null ? pressedSprite : normalSprite;
        else if (hovering)
            sprite = hoverSprite != null ? hoverSprite : normalSprite;

        if (sprite != null)
        {
            target.sprite = sprite;
            target.type = Image.Type.Sliced;
        }
    }

    private void ApplyGlow(float alpha)
    {
        if (glow == null)
            return;

        Color color = glow.color;
        color.a = alpha;
        glow.color = color;
    }
}
