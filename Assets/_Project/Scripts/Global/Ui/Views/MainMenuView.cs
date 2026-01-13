using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening; 
using System;

public class MainMenuView : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button mathGameButton;
    [SerializeField] private Button matchGameButton;
    [SerializeField] private Button durakGameButton;
    [SerializeField] private Button editUsernameButton;
    [SerializeField] private Button resultsButton;

    [Header("Profile")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TextMeshProUGUI username;

    public event Action OnMathGameClicked;
    public event Action OnMatchGameClicked;
    public event Action OnDurakGameClicked;
    public event Action OnEditUsernameClicked;
    public event Action OnResultsClicked;
    public event Action OnQuitClicked;
    public event Action<string> OnNameChanged;
    
    private void Start()
    {
        nameInputField.interactable = false;
        
        mathGameButton.onClick.AddListener(() => OnMathGameClicked?.Invoke());
        matchGameButton.onClick.AddListener(() => OnMatchGameClicked?.Invoke());
        durakGameButton.onClick.AddListener(() => OnDurakGameClicked?.Invoke());
        resultsButton.onClick.AddListener(() => OnResultsClicked?.Invoke());
        
        editUsernameButton.onClick.AddListener(() => 
        {
            ActivateInputField(); 
            OnEditUsernameClicked?.Invoke();
        });
        
        nameInputField.onEndEdit.AddListener((val) => 
        {
            DeactivateInputField(); 
            OnNameChanged?.Invoke(val);
        });

        AnimateEntrance();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H) && !nameInputField.IsInteractable()) OnQuitClicked?.Invoke();
    }
    
    public void UpdateNameDisplay(string name)
    {
        if (nameInputField.text != name) 
            nameInputField.text = name;
            
        username.text = name;
    }

    private void ActivateInputField() => nameInputField.interactable = true;
    private void DeactivateInputField() => nameInputField.interactable = false;

    private void AnimateEntrance()
    {
        // Reset scale to 0
        mathGameButton.transform.localScale = Vector3.zero;
        matchGameButton.transform.localScale = Vector3.zero;
        durakGameButton.transform.localScale = Vector3.zero;

        Sequence seq = DOTween.Sequence();
        seq.Append(mathGameButton.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        seq.Append(matchGameButton.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        seq.Append(durakGameButton.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
    }
}