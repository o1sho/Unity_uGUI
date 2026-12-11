using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using DG.Tweening;

public class MenuFlowController : MonoBehaviour
{
    private enum ActiveScreen { MainMenu, LoadGame, NewGame, Options }

    [Header("Main Menu")]
    [SerializeField] private CanvasGroup mainMenuScreen;
    [SerializeField] private Button mainMenuLoadButton;
    [SerializeField] private Button mainMenuNewGameButton;
    [SerializeField] private Button mainMenuOptionsButton;

    [Header("Load Game")]
    [SerializeField] private CanvasGroup loadGameScreen;
    [SerializeField] private CanvasGroup loadGameContentGroup;
    [SerializeField] private List<SaveSlotItem> saveSlots;

    [Header("New Game")]
    [SerializeField] private CanvasGroup newGameScreen;
    [SerializeField] private CanvasGroup newGameContentGroup;
    [SerializeField] private NewGameScreenView newGameView;

    [Header("Options")]
    [SerializeField] private CanvasGroup optionsScreen;
    [SerializeField] private CanvasGroup optionsContentGroup;
    [SerializeField] private OptionsScreenView optionsView;

    [Header("Shared Modals")]
    [SerializeField] private ConfirmPopupView confirmPopup;

    [Header("Transition")]
    [SerializeField] private float screenFadeDuration = 0.22f;

    private SaveSlotItem currentSelectedSlot;
    private ActiveScreen activeScreen = ActiveScreen.MainMenu;

    private void Awake()
    {
        if (mainMenuLoadButton != null) mainMenuLoadButton.onClick.AddListener(OpenLoadGame);
        if (mainMenuNewGameButton != null) mainMenuNewGameButton.onClick.AddListener(OpenNewGame);
        if (mainMenuOptionsButton != null) mainMenuOptionsButton.onClick.AddListener(OpenOptions);

        foreach (SaveSlotItem slot in saveSlots)
        {
            slot.OnSlotClicked += HandleSlotLoadRequest;
            slot.OnSlotSelected += s => currentSelectedSlot = s;
        }

        if (newGameView != null)
            newGameView.OnPathConfirmed += HandleNewGamePathSelected;

        SetScreenActive(mainMenuScreen, true);
        SetScreenActive(loadGameScreen, false);
        SetScreenActive(newGameScreen, false);
        SetScreenActive(optionsScreen, false);
    }

    private void Update()
    {
        if (activeScreen == ActiveScreen.MainMenu || confirmPopup.IsBusy) return;

        bool backPressed = (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
                        || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame);

        if (backPressed)
        {
            if (activeScreen == ActiveScreen.LoadGame) BackToMainMenu(loadGameScreen, mainMenuLoadButton);
            else if (activeScreen == ActiveScreen.NewGame) BackToMainMenu(newGameScreen, mainMenuNewGameButton);
            else if (activeScreen == ActiveScreen.Options) BackToMainMenu(optionsScreen, mainMenuOptionsButton);
            return;
        }

        if (activeScreen == ActiveScreen.LoadGame)
        {
            bool deletePressed = (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame)
                              || (Keyboard.current != null && Keyboard.current.deleteKey.wasPressedThisFrame);

            if (deletePressed && currentSelectedSlot != null && !currentSelectedSlot.IsEmpty)
                HandleSlotDeleteRequest(currentSelectedSlot);
        }
        else if (activeScreen == ActiveScreen.NewGame)
        {
            bool toggleDisplay = (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame)
                              || (Keyboard.current != null && (Keyboard.current.tabKey.wasPressedThisFrame || Keyboard.current.yKey.wasPressedThisFrame));

            if (toggleDisplay && newGameView != null)
                newGameView.ToggleDisplayMode();
        }
        else if (activeScreen == ActiveScreen.Options && optionsView != null)
        {
            bool prevTab = (Gamepad.current != null && Gamepad.current.leftShoulder.wasPressedThisFrame)
                        || (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame);

            bool nextTab = (Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame)
                        || (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame);

            if (prevTab) optionsView.SwitchTab(-1);
            else if (nextTab) optionsView.SwitchTab(1);

            bool resetPressed = (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame)
                             || (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame);

            if (resetPressed)
            {
                confirmPopup.Show("Reset settings to default?", optionsContentGroup, () =>
                {
                    optionsView.ResetCurrentTab();
                });
            }
        }
    }

    public void OpenLoadGame()
    {
        activeScreen = ActiveScreen.LoadGame;
        SwitchScreens(mainMenuScreen, loadGameScreen, SelectFirstFilledSlot);
    }

    public void OpenNewGame()
    {
        activeScreen = ActiveScreen.NewGame;
        SwitchScreens(mainMenuScreen, newGameScreen, () => newGameView.PrepareAndFocusDefault());
    }

    public void OpenOptions()
    {
        activeScreen = ActiveScreen.Options;
        SwitchScreens(mainMenuScreen, optionsScreen, () => optionsView.PrepareAndFocusDefault());
    }

    private void BackToMainMenu(CanvasGroup currentScreen, Button returnButton)
    {
        activeScreen = ActiveScreen.MainMenu;
        SwitchScreens(currentScreen, mainMenuScreen, () =>
        {
            if (returnButton != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(returnButton.gameObject);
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

    private void HandleNewGamePathSelected(CombatPathCard card)
    {
        if (confirmPopup.IsOpen) return;

        confirmPopup.Show($"Begin {card.PathTitle}?", newGameContentGroup, () =>
        {
            Debug.Log($"[Void Reign] Starting New Game as: {card.PathTitle}");
        });
    }

    private void SelectFirstFilledSlot()
    {
        SaveSlotItem firstFilled = saveSlots.Find(s => !s.IsEmpty);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstFilled != null ? firstFilled.gameObject : null);
    }

    private void SetScreenActive(CanvasGroup group, bool active)
    {
        if (group == null) return;
        group.gameObject.SetActive(active);
        group.alpha = active ? 1f : 0f;
        group.interactable = active;
        group.blocksRaycasts = active;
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
