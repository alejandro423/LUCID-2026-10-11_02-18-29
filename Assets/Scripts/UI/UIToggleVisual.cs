using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Moves and recolours the knob of a custom pill toggle.
/// The Toggle component still owns the value; this only handles the visual.
/// </summary>
[RequireComponent(typeof(Toggle))]
public class UIToggleVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Toggle toggle;
    [SerializeField] private RectTransform knob;
    [SerializeField] private Image track;

    [Header("Sprites")]
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;

    [Header("Knob travel")]
    [SerializeField] private float offX = -24f;
    [SerializeField] private float onX = 24f;
    [SerializeField] private float speed = 12f;

    private float targetX;
    private bool lastValue;

    private void Awake()
    {
        if (toggle == null)
            toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        if (toggle == null)
            return;

        toggle.onValueChanged.AddListener(OnValueChanged);
        Apply(toggle.isOn, true);
    }

    private void OnDisable()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(OnValueChanged);
    }

    private void Update()
    {
        if (toggle != null && toggle.isOn != lastValue)
            Apply(toggle.isOn, false);

        if (knob == null)
            return;

        Vector2 position = knob.anchoredPosition;
        position.x = Mathf.Lerp(position.x, targetX, speed * Time.unscaledDeltaTime);
        knob.anchoredPosition = position;
    }

    private void OnValueChanged(bool value)
    {
        Apply(value, false);
    }

    private void Apply(bool value, bool instant)
    {
        lastValue = value;
        targetX = value ? onX : offX;

        if (track != null)
        {
            Sprite sprite = value ? onSprite : offSprite;
            if (sprite != null)
                track.sprite = sprite;
        }

        if (instant && knob != null)
        {
            Vector2 position = knob.anchoredPosition;
            position.x = targetX;
            knob.anchoredPosition = position;
        }
    }
}
