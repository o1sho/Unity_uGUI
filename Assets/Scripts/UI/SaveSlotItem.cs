using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class SaveSlotItem : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    [Header("Data")]
    [SerializeField] private bool isEmpty;
    [SerializeField] private string profileName = "Mr. Chefchalios";
    [SerializeField] private string levelText = "8 Level";
    [SerializeField] private string playTimeText = "3:05:41";

    [Header("Avatars")]
    [SerializeField] private Sprite defaultAvatar;
    [SerializeField] private Sprite focusAvatar;

    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private CanvasGroup rootGroup;
    [SerializeField] private CanvasGroup focusOverlay;
    [SerializeField] private GameObject filledContent;
    [SerializeField] private Image avatarImage;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private TMP_Text levelLabel;
    [SerializeField] private TMP_Text timeLabel;

    [Header("Style")]
    [SerializeField] private float fadeDuration = 0.16f;
    [SerializeField] [Range(0f, 1f)] private float emptyAlpha = 0.6f;

    public bool IsEmpty => isEmpty;
    public string ProfileName => profileName;

    public event Action<SaveSlotItem> OnSlotClicked;
    public event Action<SaveSlotItem> OnSlotSelected;

    private void Awake()
    {
        button.onClick.AddListener(() => OnSlotClicked?.Invoke(this));
        RefreshView();
        SetInstantFocus(false);
    }

    private void OnDisable()
    {
        KillTweens();
        SetInstantFocus(false);
    }

    [ContextMenu("Refresh Preview")]
    public void RefreshView()
    {
        filledContent.SetActive(!isEmpty);
        button.interactable = !isEmpty;
        rootGroup.alpha = isEmpty ? emptyAlpha : 1f;

        if (!isEmpty)
        {
            nameLabel.text = profileName;
            levelLabel.text = levelText;
            timeLabel.text = playTimeText;
            ApplyAvatar(false);
        }
    }

    public void ClearSlot()
    {
        isEmpty = true;
        SetInstantFocus(false);
        RefreshView();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isEmpty && EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (isEmpty) return;
        AnimateFocus(true);
        OnSlotSelected?.Invoke(this);
    }

    public void OnDeselect(BaseEventData eventData) => AnimateFocus(false);

    private void AnimateFocus(bool selected)
    {
        KillTweens();
        if (focusOverlay != null)
            focusOverlay.DOFade(selected ? 1f : 0f, fadeDuration).SetUpdate(true);

        ApplyAvatar(selected);
    }

    private void SetInstantFocus(bool selected)
    {
        if (focusOverlay != null)
            focusOverlay.alpha = selected ? 1f : 0f;

        ApplyAvatar(selected);
    }

    private void ApplyAvatar(bool selected)
    {
        if (isEmpty || avatarImage == null) return;

        Sprite targetSprite = selected && focusAvatar != null ? focusAvatar : defaultAvatar;
        if (targetSprite != null)
            avatarImage.sprite = targetSprite;
    }

    private void KillTweens()
    {
        if (focusOverlay != null)
            focusOverlay.DOKill();
    }
}
