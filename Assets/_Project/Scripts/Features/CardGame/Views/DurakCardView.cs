using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DurakCardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image frontImage;
    [SerializeField] private Image backImage;
    [SerializeField] private CanvasGroup canvasGroup;
    
    public CardModel Model { get; private set; }
    public bool IsFaceUp { get; private set; }
    
    private Transform _previousParent;
    private int _previousIndex;
    private Canvas _canvasRoot;

    private void Start()
    {
        _canvasRoot = GetComponentInParent<Canvas>();
    }

    public void Init(CardModel cardModel, Sprite front, Sprite back)
    {
        Model = cardModel;
        frontImage.sprite = front;
        backImage.sprite = back;
        
        SetFaceUp(false);
    }

    public void SetFaceUp(bool isFaceUp)
    {
        IsFaceUp = isFaceUp;
        frontImage.gameObject.SetActive(IsFaceUp);
        backImage.gameObject.SetActive(!IsFaceUp);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!IsFaceUp) 
        {
            eventData.pointerDrag = null; 
            return;
        }

        transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutBack);
        
        _previousParent = transform.parent;
        canvasGroup.blocksRaycasts = false;
        
        transform.SetParent(_canvasRoot.transform);
        _previousIndex = transform.GetSiblingIndex();
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
        
        if (transform.parent == _canvasRoot.transform || transform.parent == _previousParent) 
        {
            canvasGroup.blocksRaycasts = true;
            ResetToHand();
        }
    }

    public void ResetToHand()
    {
        transform.SetParent(_previousParent);
        transform.SetSiblingIndex(_previousIndex);
    }

    public void MoveTo(Transform transformToMove)
    {
        transform.SetParent(transformToMove);
    
        transform.DOLocalMove(Vector3.zero, 0.5f).SetEase(Ease.OutBack);
    
        transform.DOScale(Vector3.one, 0.5f);
    }
}
