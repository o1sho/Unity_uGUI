using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class OptionToggleRow : OptionRowBase, IMoveHandler
{
    [Header("Toggle Settings")]
    [SerializeField] private bool defaultIsYes = true;

    [Header("References")]
    [SerializeField] private Button rowButton;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;
    [SerializeField] private CanvasGroup yesActiveVisual;
    [SerializeField] private CanvasGroup noActiveVisual;
    [SerializeField] private TMP_Text yesLabel;
    [SerializeField] private TMP_Text noLabel;

    [Header("Choice Style")]
    [SerializeField] private Color inactiveChoiceColor = new Color(0.7f, 0.7f, 0.7f, 1f);
    [SerializeField] private Color activeChoiceColor = Color.white;
    [SerializeField] private float switchDuration = 0.14f;

    private bool isYes;

    protected override void Awake()
    {
        base.Awake();

        if (rowButton != null) rowButton.onClick.AddListener(() => SetValue(!isYes, instant: false));
        if (yesButton != null) yesButton.onClick.AddListener(() => SelectAndSet(true));
        if (noButton != null) noButton.onClick.AddListener(() => SelectAndSet(false));

        SetValue(defaultIsYes, instant: true);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        yesActiveVisual?.DOKill();
        noActiveVisual?.DOKill();
        yesLabel?.DOKill();
        noLabel?.DOKill();
    }

    public void OnMove(AxisEventData eventData)
    {
        if (eventData.moveDir == MoveDirection.Left)
            SetValue(true, instant: false);
        else if (eventData.moveDir == MoveDirection.Right)
            SetValue(false, instant: false);
    }

    public override void ResetToDefault()
    {
        SetValue(defaultIsYes, instant: false);
    }

    private void SelectAndSet(bool value)
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
            EventSystem.current.SetSelectedGameObject(gameObject);

        SetValue(value, instant: false);
    }

    private void SetValue(bool value, bool instant)
    {
        isYes = value;

        yesActiveVisual?.DOKill();
        noActiveVisual?.DOKill();
        yesLabel?.DOKill();
        noLabel?.DOKill();

        ApplyFont(yesLabel, isYes);
        ApplyFont(noLabel, !isYes);

        float yesAlpha = isYes ? 1f : 0f;
        float noAlpha = isYes ? 0f : 1f;
        Color yesColor = isYes ? activeChoiceColor : inactiveChoiceColor;
        Color noColor = isYes ? inactiveChoiceColor : activeChoiceColor;

        if (instant)
        {
            if (yesActiveVisual != null) yesActiveVisual.alpha = yesAlpha;
            if (noActiveVisual != null) noActiveVisual.alpha = noAlpha;
            if (yesLabel != null) yesLabel.color = yesColor;
            if (noLabel != null) noLabel.color = noColor;
            return;
        }

        if (yesActiveVisual != null) yesActiveVisual.DOFade(yesAlpha, switchDuration).SetUpdate(true);
        if (noActiveVisual != null) noActiveVisual.DOFade(noAlpha, switchDuration).SetUpdate(true);
        if (yesLabel != null) yesLabel.DOColor(yesColor, switchDuration).SetUpdate(true);
        if (noLabel != null) noLabel.DOColor(noColor, switchDuration).SetUpdate(true);
    }
}
