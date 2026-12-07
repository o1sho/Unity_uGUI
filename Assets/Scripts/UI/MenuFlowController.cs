using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using DG.Tweening;

public class MenuFlowController : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] private CanvasGroup mainMenuScreen;
    [SerializeField] private Button mainMenuLoadButton;

    [Header("Load Game")]
    [SerializeField] private CanvasGroup loadGameScreen;
    [SerializeField] private CanvasGroup loadGameContentGroup;
    [SerializeField] private List<SaveSlotItem> saveSlots;
    [SerializeField] private ConfirmPopupView confirmPopup;

    [Header("Transition")]
    [SerializeField] private float screenFadeDuration = 0.22f;

    private SaveSlotItem currentSelectedSlot;
    private bool isInLoadGame;

    private void Awake()
    {
        mainMenuLoadButton.onClick.AddListener(OpenLoadGame);

        foreach (SaveSlotItem slot in saveSlots)
        {
            slot.OnSlotClicked += HandleSlotLoadRequest;
            slot.OnSlotSelected += s => currentSelectedSlot = s;
        }

        mainMenuScreen.gameObject.SetActive(true);
        mainMenuScreen.alpha = 1f;
        mainMenuScreen.interactable = true;
        mainMenuScreen.blocksRaycasts = true;

        loadGameScreen.gameObject.SetActive(false);
        loadGameScreen.alpha = 0f;
    }

    private void Update()
        {
            if (!isInLoadGame || confirmPopup.IsBusy) return;

            bool backPressed = (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
                            || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame);

            if (backPressed)
            {
                BackToMainMenu();
                return;
            }

            bool deletePressed = (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame)
                            || (Keyboard.current != null && Keyboard.current.deleteKey.wasPressedThisFrame);

            if (deletePressed && currentSelectedSlot != null && !currentSelectedSlot.IsEmpty)
                HandleSlotDeleteRequest(currentSelectedSlot);
        }

    public void OpenLoadGame()
    {
        isInLoadGame = true;
        SwitchScreens(mainMenuScreen, loadGameScreen, SelectFirstFilledSlot);
    }

    public void BackToMainMenu()
    {
        isInLoadGame = false;
        SwitchScreens(loadGameScreen, mainMenuScreen, () =>
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(mainMenuLoadButton.gameObject);
        });
    }

    private void HandleSlotLoadRequest(SaveSlotItem slot)
    {
        if (slot.IsEmpty || confirmPopup.IsOpen) return;

        confirmPopup.Show("Load this profile?", loadGameContentGroup, () =>
        {
            Debug.Log($"[Void Reign] Loading profile: {slot.ProfileName}");
        });
    }

    private void HandleSlotDeleteRequest(SaveSlotItem slot)
    {
        confirmPopup.Show("Delete this profile?", loadGameContentGroup, () =>
        {
            slot.ClearSlot();
            SelectFirstFilledSlot();
        });
    }

    private void SelectFirstFilledSlot()
    {
        SaveSlotItem firstFilled = saveSlots.Find(s => !s.IsEmpty);
        if (firstFilled != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstFilled.gameObject);
    }

    private void SwitchScreens(CanvasGroup from, CanvasGroup to, Action onShown)
    {
        from.DOKill();
        to.DOKill();

        from.interactable = false;
        from.blocksRaycasts = false;

        from.DOFade(0f, screenFadeDuration).SetUpdate(true).OnComplete(() =>
        {
            from.gameObject.SetActive(false);

            to.gameObject.SetActive(true);
            to.alpha = 0f;
            to.interactable = true;
            to.blocksRaycasts = true;

            to.DOFade(1f, screenFadeDuration).SetUpdate(true);
            onShown?.Invoke();
        });
    }
}
