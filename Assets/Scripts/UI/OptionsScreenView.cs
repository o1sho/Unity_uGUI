using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class OptionsScreenView : MonoBehaviour
{
    [Serializable]
    public class OptionTabData
    {
        public string tabName;
        public Button tabButton;
        public CanvasGroup activeVisual;
        public TMP_Text tabLabel;
        public GameObject contentPanel;
    }

    [Header("Tabs")]
    [SerializeField] private List<OptionTabData> tabs = new List<OptionTabData>();
    [SerializeField] private int defaultTabIndex = 1; // 1 = Camera tab

    [Header("Description Panel")]
    [SerializeField] private TMP_Text descriptionText;

    [Header("Tab Style")]
    [SerializeField] private Color inactiveTabColor = new Color(0.7f, 0.7f, 0.7f, 1f);
    [SerializeField] private Color activeTabColor = Color.white;
    [SerializeField] private float tabFadeDuration = 0.16f;

    private int currentTabIndex;
    private bool initialized;

    private void Awake()
    {
        EnsureInitialized();
    }

    private void EnsureInitialized()
    {
        if (initialized) return;
        initialized = true;

        for (int i = 0; i < tabs.Count; i++)
        {
            int index = i;
            if (tabs[i].tabButton != null)
                tabs[i].tabButton.onClick.AddListener(() => OpenTab(index, instant: false));

            if (tabs[i].contentPanel != null)
            {
                OptionRowBase[] rows = tabs[i].contentPanel.GetComponentsInChildren<OptionRowBase>(true);
                foreach (OptionRowBase row in rows)
                    row.OnRowFocused += HandleRowFocused;
            }
        }
    }

    public void PrepareAndFocusDefault()
    {
        EnsureInitialized();
        int startTab = Mathf.Clamp(defaultTabIndex, 0, Mathf.Max(0, tabs.Count - 1));
        OpenTab(startTab, instant: true);
    }

    public void SwitchTab(int direction)
    {
        if (tabs.Count == 0) return;
        int nextIndex = (currentTabIndex + direction + tabs.Count) % tabs.Count;
        OpenTab(nextIndex, instant: false);
    }

    public void ResetCurrentTab()
    {
        if (currentTabIndex < 0 || currentTabIndex >= tabs.Count) return;
        GameObject panel = tabs[currentTabIndex].contentPanel;
        if (panel == null) return;

        OptionRowBase[] rows = panel.GetComponentsInChildren<OptionRowBase>(true);
        foreach (OptionRowBase row in rows)
            row.ResetToDefault();
    }

    private void OpenTab(int index, bool instant)
    {
        currentTabIndex = index;

        for (int i = 0; i < tabs.Count; i++)
        {
            bool isActive = (i == index);
            OptionTabData tab = tabs[i];

            if (tab.contentPanel != null)
                tab.contentPanel.SetActive(isActive);

            tab.activeVisual?.DOKill();
            tab.tabLabel?.DOKill();

            if (instant)
            {
                if (tab.activeVisual != null) tab.activeVisual.alpha = isActive ? 1f : 0f;
                if (tab.tabLabel != null) tab.tabLabel.color = isActive ? activeTabColor : inactiveTabColor;
            }
            else
            {
                if (tab.activeVisual != null) tab.activeVisual.DOFade(isActive ? 1f : 0f, tabFadeDuration).SetUpdate(true);
                if (tab.tabLabel != null) tab.tabLabel.DOColor(isActive ? activeTabColor : inactiveTabColor, tabFadeDuration).SetUpdate(true);
            }
        }

        FocusFirstRowInCurrentTab();
    }

    private void FocusFirstRowInCurrentTab()
    {
        if (currentTabIndex < 0 || currentTabIndex >= tabs.Count) return;
        GameObject panel = tabs[currentTabIndex].contentPanel;
        if (panel == null) return;

        OptionRowBase firstRow = panel.GetComponentInChildren<OptionRowBase>(false);
        if (firstRow != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(firstRow.gameObject);
            HandleRowFocused(firstRow);
        }
        else if (descriptionText != null)
        {
            descriptionText.text = string.Empty;
        }
    }

    private void HandleRowFocused(OptionRowBase row)
    {
        if (descriptionText != null && row != null)
            descriptionText.text = row.Description;
    }
}
