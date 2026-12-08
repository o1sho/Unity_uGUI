using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class CombatPathCard : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    [Header("Data")]
    [SerializeField] private string pathTitle = "Path of the Balance";
    [TextArea(2, 4)]
    [SerializeField] private string description = "Versatile warrior blending steel, tactics, and adaptability.";
    [SerializeField] private int vitality = 5;
    [SerializeField] private int endurance = 5;
    [SerializeField] private int strength = 5;
    [SerializeField] private int dexterity = 5;
    [SerializeField] private int intelligence = 5;

    [Header("Portraits")]
    [SerializeField] private Sprite defaultPortrait;
    [SerializeField] private Sprite focusPortrait;

    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private RectTransform crownAnchor;
    [SerializeField] private CanvasGroup focusGlowGroup;
    [SerializeField] private CanvasGroup focusPortraitGroup;
    [SerializeField] private CanvasGroup statsOverlayGroup;
    [SerializeField] private Image defaultPortraitImage;
    [SerializeField] private Image focusPortraitImage;
    [SerializeField] private TMP_Text titleLabel;
    [SerializeField] private TMP_Text descriptionLabel;

    [Header("Stat Value Labels")]
    [SerializeField] private TMP_Text vitalityValue;
    [SerializeField] private TMP_Text enduranceValue;
    [SerializeField] private TMP_Text strengthValue;
    [SerializeField] private TMP_Text dexterityValue;
    [SerializeField] private TMP_Text intelligenceValue;

    [Header("Style")]
    [SerializeField] private Color normalTitleColor = new Color(0.62f, 0.62f, 0.62f, 1f);
    [SerializeField] private Color selectedTitleColor = Color.white;
    [SerializeField] private float focusDuration = 0.2f;
    [SerializeField] private float statsFadeDuration = 0.22f;

    public string PathTitle => pathTitle;
    public RectTransform CrownAnchor => crownAnchor;

    public event Action<CombatPathCard> OnCardSelected;
    public event Action<CombatPathCard> OnCardClicked;

    private void Awake()
    {
        button.onClick.AddListener(() => OnCardClicked?.Invoke(this));
        RefreshView();
        SetInstantFocus(false);
        SetStatsVisible(false, instant: true);
    }

    private void OnDisable()
    {
        KillTweens();
    }

    [ContextMenu("Refresh Preview")]
    public void RefreshView()
    {
        if (titleLabel != null) titleLabel.text = pathTitle;
        if (descriptionLabel != null) descriptionLabel.text = description;
        if (defaultPortraitImage != null && defaultPortrait != null) defaultPortraitImage.sprite = defaultPortrait;
        if (focusPortraitImage != null && focusPortrait != null) focusPortraitImage.sprite = focusPortrait;

        if (vitalityValue != null) vitalityValue.text = vitality.ToString();
        if (enduranceValue != null) enduranceValue.text = endurance.ToString();
        if (strengthValue != null) strengthValue.text = strength.ToString();
        if (dexterityValue != null) dexterityValue.text = dexterity.ToString();
        if (intelligenceValue != null) intelligenceValue.text = intelligence.ToString();
    }

    public void SetStatsVisible(bool visible, bool instant = false)
    {
        if (statsOverlayGroup == null) return;
        statsOverlayGroup.DOKill();

        if (instant)
            statsOverlayGroup.alpha = visible ? 1f : 0f;
        else
            statsOverlayGroup.DOFade(visible ? 1f : 0f, statsFadeDuration).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        AnimateFocus(true);
        OnCardSelected?.Invoke(this);
    }

    public void OnDeselect(BaseEventData eventData) => AnimateFocus(false);

    private void AnimateFocus(bool selected)
    {
        KillFocusTweens();

        if (focusGlowGroup != null)
            focusGlowGroup.DOFade(selected ? 1f : 0f, focusDuration).SetUpdate(true);

        if (focusPortraitGroup != null)
            focusPortraitGroup.DOFade(selected ? 1f : 0f, focusDuration).SetUpdate(true);

        if (titleLabel != null)
            titleLabel.DOColor(selected ? selectedTitleColor : normalTitleColor, focusDuration).SetUpdate(true);
    }

    public void SetInstantFocus(bool selected)
    {
        if (focusGlowGroup != null) focusGlowGroup.alpha = selected ? 1f : 0f;
        if (focusPortraitGroup != null) focusPortraitGroup.alpha = selected ? 1f : 0f;
        if (titleLabel != null) titleLabel.color = selected ? selectedTitleColor : normalTitleColor;
    }

    private void KillFocusTweens()
    {
        focusGlowGroup?.DOKill();
        focusPortraitGroup?.DOKill();
        titleLabel?.DOKill();
    }

    private void KillTweens()
    {
        KillFocusTweens();
        statsOverlayGroup?.DOKill();
    }
}
