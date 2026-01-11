using UnityEngine;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class SceneTransitionOverlay : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject); 
        _canvasGroup.alpha = 0f;       
        _canvasGroup.blocksRaycasts = false; 
    }

    public async UniTask FadeInAsync(float duration)
    {
        _canvasGroup.blocksRaycasts = true; 
        await _canvasGroup.DOFade(1f, duration).SetEase(Ease.OutQuad).AsyncWaitForCompletion();
    }

    public async UniTask FadeOutAsync(float duration)
    {
        await _canvasGroup.DOFade(0f, duration).SetEase(Ease.InQuad).AsyncWaitForCompletion();
        _canvasGroup.blocksRaycasts = false; 
    }
}