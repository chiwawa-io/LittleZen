using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DurakCardDropZone : MonoBehaviour, IDropHandler
{

    public event Action<DurakCardView> OnCardDrop;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag.TryGetComponent<DurakCardView>(out DurakCardView _cardview))
        {
            OnCardDrop?.Invoke(_cardview);
        }
    }
}
