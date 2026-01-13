using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class DurakGameView : MonoBehaviour
{
    [Header("Spawn Roots")]
    public Transform HumanHandRoot;
    public Transform BotLeftHandRoot;
    public Transform DeckPosition; 
    
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Image trumpCardImage; 
    [SerializeField] private Button actionButton;
    [SerializeField] private TextMeshProUGUI actionButtonText; 
    [SerializeField] private Button quitButton;
    [SerializeField] private Button tutorialButton;

    public event Action OnQuitClicked;
    public event Action OnActionButtonClicked;
    
    private void Awake()
    {
        if (statusText == null) Debug.LogWarning("DurakGameView: Status Text is missing!");
        quitButton.onClick.AddListener(() => OnQuitClicked?.Invoke());
        
        actionButton.onClick.AddListener(() => OnActionButtonClicked?.Invoke());
        actionButton.gameObject.SetActive(false);
        
    }

    public void UpdateStatus(string message)
    {
        statusText.text = message;
        
        statusText.transform.DOPunchScale(Vector3.one * 0.1f, 0.2f);
    }

    public void SetTrump(CardSuit suit, Sprite trumpCardSprite)
    {
        if (trumpCardImage != null)
        {
            trumpCardImage.sprite = trumpCardSprite;
            var c = trumpCardImage.color;
            c.a = 1f;
            trumpCardImage.color = c;
        }
    }
    
    public void ToggleActionButton(bool isActive, string text)
    {
        actionButton.gameObject.SetActive(isActive);
        actionButton.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack);
        if(isActive) actionButtonText.text = text;
    }

    public void AnimateTutorialButton()
    {
        tutorialButton.transform.DOPunchScale(Vector3.one * 0.1f, 0.5f);
    }

    private void OnDisable()
    {
        quitButton.onClick.RemoveAllListeners();
    }
}