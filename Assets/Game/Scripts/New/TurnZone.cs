using UnityEngine;
using UnityEngine.EventSystems;

public class TurnZone : MonoBehaviour, IDropHandler
{
    [SerializeField] private DraggableItem cardForThisTurn;    
    [SerializeField] private ChoregraphyPreparation chorePreparation;
    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;
        Debug.Log(droppedObject);
        
        cardForThisTurn =  droppedObject.GetComponent<DraggableItem>();
        droppedObject.transform.SetParent(transform);
        droppedObject.transform.position = transform.position;
        chorePreparation.SetACard(this,cardForThisTurn.myCard);

    }
    
    
    
}
