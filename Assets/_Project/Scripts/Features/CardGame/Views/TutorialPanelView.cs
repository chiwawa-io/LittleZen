using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPanelView : MonoBehaviour
{
    [Header("Ui elements")] 
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button navRightButton;
    [SerializeField] private Button navLeftButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private TextMeshProUGUI currentPageIndexText;

    [Header("Pages")] 
    [SerializeField] private List<GameObject> pages;

    private int _currentPageIndex;
    
    private void Awake()
    {
        navRightButton.onClick.AddListener(() => SwitchPage(1));
        navLeftButton.onClick.AddListener(() => SwitchPage(-1));
        closeButton.onClick.AddListener(Close);
    }

    public void Show()
    {
        panelRoot.SetActive(true);
        _currentPageIndex = 0;
        UpdateUI();
    }

    private void SwitchPage(int direction)
    {
        var newIndex = _currentPageIndex + direction;

        if (newIndex < 0 || newIndex >= pages.Count) return;

        _currentPageIndex = newIndex;
        UpdateUI();
    }

    private void UpdateUI()
    {
        for (var i = 0; i < pages.Count; i++)
        {
            pages[i].SetActive(i == _currentPageIndex);
        }

        navLeftButton.interactable = _currentPageIndex > 0;
        navRightButton.interactable = _currentPageIndex < pages.Count - 1;

        currentPageIndexText.text = (_currentPageIndex+1).ToString();
    }

    private void Close()
    {
        panelRoot.SetActive(false);
    }
}