using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class NewGameScreenView : MonoBehaviour
{
    [Header("Cards")]
    [SerializeField] private List<CombatPathCard> cards;
    [SerializeField] private CombatPathCard defaultSelectedCard;

    [Header("Sun Crown")]
    [SerializeField] private RectTransform crownRect;
    [SerializeField] private float crownMoveDuration = 0.24f;

    private bool showingStats;

    public event Action<CombatPathCard> OnPathConfirmed;

    private void Awake()
    {
        foreach (CombatPathCard card in cards)
        {
            card.OnCardSelected += cardSelected => MoveCrownTo(cardSelected, instant: false);
            card.OnCardClicked += cardClicked => OnPathConfirmed?.Invoke(cardClicked);
        }
    }

    private void OnDisable()
    {
        crownRect?.DOKill();
    }

    public void PrepareAndFocusDefault()
    {
        showingStats = false;
        foreach (CombatPathCard card in cards)
        {
            card.SetInstantFocus(false);
            card.SetStatsVisible(false, instant: true);
        }

        CombatPathCard startCard = defaultSelectedCard != null ? defaultSelectedCard : (cards.Count > 0 ? cards[0] : null);
        if (startCard == null) return;

        // Пересчитываем Layout, чтобы координаты Crown_Anchor были точными уже в первый кадр
        Canvas.ForceUpdateCanvases();
        MoveCrownTo(startCard, instant: true);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(startCard.gameObject);
    }

    public void ToggleDisplayMode()
    {
        showingStats = !showingStats;
        foreach (CombatPathCard card in cards)
            card.SetStatsVisible(showingStats);
    }

    private void MoveCrownTo(CombatPathCard targetCard, bool instant)
    {
        if (crownRect == null || targetCard == null || targetCard.CrownAnchor == null) return;

        RectTransform parentRect = crownRect.parent as RectTransform;
        if (parentRect == null) return;

        Vector2 targetLocalPos = parentRect.InverseTransformPoint(targetCard.CrownAnchor.position);
        crownRect.DOKill();

        if (instant)
        {
            crownRect.anchoredPosition = targetLocalPos;
            crownRect.localScale = Vector3.one;
            return;
        }

        crownRect.DOAnchorPos(targetLocalPos, crownMoveDuration).SetEase(Ease.OutCubic).SetUpdate(true);
        crownRect.DOPunchScale(Vector3.one * 0.08f, crownMoveDuration, vibrato: 1, elasticity: 0.4f).SetUpdate(true);
    }
}
