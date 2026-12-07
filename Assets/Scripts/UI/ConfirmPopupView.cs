using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;
using DG.Tweening;

public class ConfirmPopupView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup popupGroup;
    [SerializeField] private RectTransform windowRect;
    [SerializeField] private TMP_Text promptText;

    [Header("Animation")]
    [SerializeField] private float duration = 0.18f;

    private Action onConfirmCallback;
    private GameObject returnFocusTarget;
    private CanvasGroup blockedBackgroundGroup;
    private int openedFrame;
    private int closedFrame = -1;

    public bool IsOpen { get; private set; }
    public bool IsBusy => IsOpen || Time.frameCount == closedFrame;

    private void Awake()
    {
        if (!IsOpen)
            gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!IsOpen || Time.frameCount == openedFrame) return;

        bool confirmPressed = (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
                           || (Keyboard.current != null && (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame));

        if (confirmPressed)
        {
            Confirm();
            return;
        }

        bool cancelPressed = (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
                          || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame);

        if (cancelPressed)
            Cancel();
    }

    public void Show(string message, CanvasGroup backgroundToLock, Action onConfirm)
    {
        IsOpen = true;
        openedFrame = Time.frameCount;
        onConfirmCallback = onConfirm;
        blockedBackgroundGroup = backgroundToLock;
        returnFocusTarget = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;

        // Снимаем фокус и блокируем слоты сзади, чтобы нажатие A/стиков не улетало на фон
        if (blockedBackgroundGroup != null)
            blockedBackgroundGroup.interactable = false;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        promptText.text = message;
        gameObject.SetActive(true);

        popupGroup.DOKill();
        windowRect.DOKill();

        popupGroup.alpha = 0f;
        windowRect.localScale = Vector3.one * 0.94f;

        popupGroup.DOFade(1f, duration).SetUpdate(true);
        windowRect.DOScale(1f, duration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void Confirm()
    {
        if (!IsOpen || Time.frameCount == openedFrame) return;
        Action callback = onConfirmCallback;
        Close(callback);
    }

    public void Cancel()
    {
        if (!IsOpen || Time.frameCount == openedFrame) return;
        Close(null);
    }

    private void Close(Action onClosed)
    {
        IsOpen = false;
        closedFrame = Time.frameCount;
        onConfirmCallback = null;

        popupGroup.DOKill();
        windowRect.DOKill();

        popupGroup.DOFade(0f, duration * 0.8f).SetUpdate(true).OnComplete(() =>
        {
            gameObject.SetActive(false);

            if (blockedBackgroundGroup != null)
                blockedBackgroundGroup.interactable = true;

            if (returnFocusTarget != null && returnFocusTarget.activeInHierarchy && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(returnFocusTarget);

            onClosed?.Invoke();
        });
    }
}
