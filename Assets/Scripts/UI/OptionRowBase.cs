using System;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public abstract class OptionRowBase : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    [Header("Info")]
    [SerializeField] private string settingTitle = "FOV";
    [TextArea(2, 5)]
    [SerializeField] private string description = "Adjusts how wide the game world appears on your screen.";

    [Header("Fonts")]
    [SerializeField] protected TMP_FontAsset normalFont;
    [SerializeField] protected TMP_FontAsset boldFont;

    [Header("Row Visuals")]
    [SerializeField] private CanvasGroup focusHighlight;
    [SerializeField] private CanvasGroup additionalFocusVisual;
    [SerializeField] private TMP_Text titleLabel;
    [SerializeField] protected Color normalTextColor = new Color(0.76f, 0.76f, 0.76f, 1f);
    [SerializeField] protected Color selectedTextColor = Color.white;
    [SerializeField] protected float fadeDuration = 0.14f;

    public string Description => description;
    public event Action<OptionRowBase> OnRowFocused;

    protected virtual void Awake()
    {
        if (titleLabel != null && !string.IsNullOrEmpty(settingTitle))
            titleLabel.text = settingTitle;

        SetInstantFocus(false);
    }

    protected virtual void OnDisable()
    {
        KillRowTweens();
        SetInstantFocus(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        AnimateFocus(true);
        OnRowFocused?.Invoke(this);
    }

    public void OnDeselect(BaseEventData eventData) => AnimateFocus(false);

    public abstract void ResetToDefault();

    private void AnimateFocus(bool selected)
    {
        KillRowTweens();
        ApplyFont(titleLabel, selected);

        if (focusHighlight != null)
            focusHighlight.DOFade(selected ? 1f : 0f, fadeDuration).SetUpdate(true);

        if (additionalFocusVisual != null)
            additionalFocusVisual.DOFade(selected ? 1f : 0f, fadeDuration).SetUpdate(true);

        if (titleLabel != null)
            titleLabel.DOColor(selected ? selectedTextColor : normalTextColor, fadeDuration).SetUpdate(true);

        OnFocusChanged(selected, instant: false);
    }

    public void SetInstantFocus(bool selected)
    {
        KillRowTweens();
        ApplyFont(titleLabel, selected);

        if (focusHighlight != null)
            focusHighlight.alpha = selected ? 1f : 0f;

        if (additionalFocusVisual != null)
            additionalFocusVisual.alpha = selected ? 1f : 0f;

        if (titleLabel != null)
            titleLabel.color = selected ? selectedTextColor : normalTextColor;

        OnFocusChanged(selected, instant: true);
    }

    protected void ApplyFont(TMP_Text label, bool useBold)
    {
        if (label == null) return;

        TMP_FontAsset targetFont = useBold ? boldFont : normalFont;
        if (targetFont != null)
            label.font = targetFont;
    }

    protected virtual void OnFocusChanged(bool selected, bool instant) { }

    protected virtual void KillRowTweens()
    {
        focusHighlight?.DOKill();
        additionalFocusVisual?.DOKill();
        titleLabel?.DOKill();
    }
}
