using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class MatchCardView : MonoBehaviour
{
    [SerializeField] private Image _iconImage; // The Face (Panda)
    [SerializeField] private Image _backImage; // The Back (Question Mark)
    [SerializeField] private Button _button;

    public int ID { get; private set; } 
    private int _typeId; 

    public event Action<MatchCardView> OnCardClicked;

    public void Setup(int id, int typeId, Sprite icon, Sprite back)
    {
        ID = id;
        _typeId = typeId;
        _iconImage.sprite = icon;
        _backImage.sprite = back;
        
        _iconImage.gameObject.SetActive(false); 
        _backImage.gameObject.SetActive(true);  
        _button.interactable = true;
        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(() => OnCardClicked?.Invoke(this));
        
        transform.localScale = Vector3.one;
    }

    public int GetTypeId() => _typeId;

    public void FlipOpen()
    {
        transform.DOScaleX(0f, 0.2f).OnComplete(() =>
        {
            _backImage.gameObject.SetActive(false);
            _iconImage.gameObject.SetActive(true);
            transform.DOScaleX(1f, 0.2f);
        });
        
        _button.interactable = false; 
    }

    public void FlipClosed()
    {
        transform.DOScaleX(0f, 0.2f).OnComplete(() =>
        {
            _backImage.gameObject.SetActive(true);
            _iconImage.gameObject.SetActive(false);
            transform.DOScaleX(1f, 0.2f);
        });
        _button.interactable = true;
    }

    public void SetMatched()
    {
        _button.interactable = false;
        transform.DOPunchScale(Vector3.one * 0.2f, 0.3f);
        _iconImage.DOFade(0.5f, 0.5f);
    }
}