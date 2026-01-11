using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
public class GameResultView : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject panelRoot; 
    [SerializeField] private TextMeshProUGUI gameNameText;
    [SerializeField] private TextMeshProUGUI scoreText; 
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        panelRoot.SetActive(false); 
    }

    private void OnEnable()
    {
        closeButton.onClick.AddListener(HandleClose);
    }
    private void OnDisable()
    {
        closeButton.onClick.RemoveListener(HandleClose);  
    }

    public void Show(GameType gameType, int score)
    {
        panelRoot.SetActive(true);
        panelRoot.transform.localScale = Vector3.zero;

        gameNameText.text = gameType.ToString();
        scoreText.text = $"Score: {score}";

        panelRoot.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
    }

    private void HandleClose() => panelRoot.SetActive(false);
    
}