using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System;
using Cysharp.Threading.Tasks;

public class MathGameView : MonoBehaviour
{
    [Header("Question UI")]
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private TextMeshProUGUI firstNumberText;
    [SerializeField] private TextMeshProUGUI secondNumberText;
    [SerializeField] private TextMeshProUGUI signText;
    [SerializeField] private TextMeshProUGUI numberOfQuestionsCompletedText;
    [SerializeField] private TextMeshProUGUI totalNumberOfQuestionsText;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button quitButton;

    [Header("Feedback UI")]
    [SerializeField] private TextMeshProUGUI feedbackText;

    public event Action<string> OnAnswerSubmitted;
    public event Action OnQuitClicked;

    private void Start()
    {
        inputField.onSubmit.AddListener(Submit);
        
        quitButton.onClick.AddListener(() => OnQuitClicked?.Invoke());

        feedbackText.text = "";
    }

    public void ShowProblem(MathProblemGenerator.Problem p)
    {
        inputField.text = "";

        switch (p.Operator)
        {
            case MathProblemGenerator.Operators.Add:
                questionText.text = "Please add these numbers:";
                signText.text = "+";
                break;
            case MathProblemGenerator.Operators.Sub:
                questionText.text = "Please subtract these numbers:";
                signText.text = "-";
                break;
            case MathProblemGenerator.Operators.Mul:
                questionText.text = "Please multiply these numbers:";
                signText.text = "x";
                break;
            case MathProblemGenerator.Operators.Div:
                questionText.text = "Please divide these numbers:";
                signText.text = "÷";
                break;
            default:
                questionText.text = "Please add these numbers:";
                signText.text = "+";
                break;
        }

        firstNumberText.text = p.NumberA.ToString();
        secondNumberText.text = p.NumberB.ToString();
        
        inputField.ActivateInputField();
        inputField.Select();
        
        questionText.transform.DOPunchScale(Vector3.one * 0.1f, 0.2f);
    }

    public void ShowCounter(int completedCount, int totalCount)
    {
        numberOfQuestionsCompletedText.text = completedCount.ToString();
        totalNumberOfQuestionsText.text = $"/{totalCount}";
    }

    public void AnimateSuccess()
    {
        feedbackText.text = "CORRECT!";
        feedbackText.transform.DOPunchScale(Vector3.one * 0.5f, 0.3f);
        ClearFeedback();
    }

    public void AnimateError()
    {
        feedbackText.text = "WRONG!";
        inputField.transform.DOShakePosition(0.5f, 20); 
        ClearFeedback();
    }

    private async void ClearFeedback()
    {
        await UniTask.Delay(500);
        feedbackText.text = "";
    }

    private void Submit(string input)
    {
        if (string.IsNullOrEmpty(input)) return;
        OnAnswerSubmitted?.Invoke(input);
    }
    
    private void OnDisable()
    {
        quitButton.onClick.RemoveAllListeners();
    }
}