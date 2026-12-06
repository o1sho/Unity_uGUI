using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class MenuButtonVisual : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    [Header("References")]
    [SerializeField] private CanvasGroup focusVisual;
    [SerializeField] private TMP_Text labelText;

    [Header("Fonts")]
    [SerializeField] private TMP_FontAsset normalFont;
    [SerializeField] private TMP_FontAsset boldFont;

    [Header("Style")]
    [SerializeField] private Color normalTextColor = new Color(0.75f, 0.75f, 0.75f, 1f);
    [SerializeField] private Color selectedTextColor = Color.white;
    [SerializeField] private float fadeDuration = 0.16f;
    [SerializeField] private float selectedScale = 1.04f;

    [Header("LabelText")]
    [SerializeField] private string textButton = "Continue";

    private void Awake()
    {
        SetInstantState(false);
        labelText.text = textButton;
    }

    private void Start()
    {
        // Страховка: если EventSystem уже выбрал эту кнопку при старте,
        // принудительно включаем её визуальное состояние фокуса.
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            SetInstantState(true);
    }

    private void OnDisable()
    {
        KillTweens();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData) => AnimateState(true);
    public void OnDeselect(BaseEventData eventData) => AnimateState(false);

    private void AnimateState(bool isSelected)
    {
        KillTweens();
        ApplyFont(isSelected);

        focusVisual.DOFade(isSelected ? 1f : 0f, fadeDuration).SetEase(Ease.OutQuad).SetUpdate(true);
        focusVisual.transform.DOScale(isSelected ? selectedScale : 1f, fadeDuration).SetEase(Ease.OutBack).SetUpdate(true);
        labelText.DOColor(isSelected ? selectedTextColor : normalTextColor, fadeDuration).SetUpdate(true);
    }

    private void SetInstantState(bool isSelected)
    {
        ApplyFont(isSelected);
        focusVisual.alpha = isSelected ? 1f : 0f;
        focusVisual.transform.localScale = Vector3.one * (isSelected ? selectedScale : 1f);
        labelText.color = isSelected ? selectedTextColor : normalTextColor;
    }

    private void ApplyFont(bool isSelected)
    {
        TMP_FontAsset targetFont = isSelected ? boldFont : normalFont;
        if (targetFont != null)
            labelText.font = targetFont;
    }

    private void KillTweens()
    {
        focusVisual.DOKill();
        focusVisual.transform.DOKill();
        labelText.DOKill();
    }
}