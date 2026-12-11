using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class OptionSliderRow : OptionRowBase, IMoveHandler
{
    [Header("Slider Settings")]
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text valueLabel;
    [SerializeField] private float defaultValue = 75f;
    [SerializeField] private float gamepadStep = 1f;
    [SerializeField] private bool showDecimal = false;

    [Header("Slider Handle Focus (Optional)")]
    [SerializeField] private Image handleImage;
    [SerializeField] private Sprite normalHandleSprite;
    [SerializeField] private Sprite focusHandleSprite;

    protected override void Awake()
    {
        base.Awake();

        if (slider != null)
        {
            slider.onValueChanged.AddListener(HandleSliderChanged);
            slider.value = defaultValue;
            UpdateValueText(slider.value);
        }
    }

    public void OnMove(AxisEventData eventData)
    {
        if (slider == null) return;

        if (eventData.moveDir == MoveDirection.Left)
            slider.value = Mathf.Clamp(slider.value - gamepadStep, slider.minValue, slider.maxValue);
        else if (eventData.moveDir == MoveDirection.Right)
            slider.value = Mathf.Clamp(slider.value + gamepadStep, slider.minValue, slider.maxValue);
    }

    public override void ResetToDefault()
    {
        if (slider != null)
            slider.value = defaultValue;
    }

    protected override void OnFocusChanged(bool selected, bool instant)
    {
        ApplyFont(valueLabel, selected);

        if (valueLabel != null)
        {
            valueLabel.DOKill();
            Color targetColor = selected ? selectedTextColor : normalTextColor;

            if (instant)
                valueLabel.color = targetColor;
            else
                valueLabel.DOColor(targetColor, fadeDuration).SetUpdate(true);
        }

        if (handleImage != null)
        {
            Sprite targetSprite = selected && focusHandleSprite != null ? focusHandleSprite : normalHandleSprite;
            if (targetSprite != null)
                handleImage.sprite = targetSprite;
        }
    }

    protected override void KillRowTweens()
    {
        base.KillRowTweens();
        valueLabel?.DOKill();
    }

    private void HandleSliderChanged(float newValue)
    {
        UpdateValueText(newValue);

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    private void UpdateValueText(float value)
    {
        if (valueLabel == null) return;
        valueLabel.text = showDecimal ? value.ToString("0.0") : Mathf.RoundToInt(value).ToString();
    }
}
