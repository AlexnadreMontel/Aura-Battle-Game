using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DraggableItem : MonoBehaviour,IBeginDragHandler, IDragHandler,IEndDragHandler
{
    [SerializeField] private bool OnHand = false;
    public bool inGame;
    public Vector2 startPosition;
    public Card myCard;
    
    public void SetOnHand()
    {
        OnHand = true;
    }
    
    //  Transform parentAfterDrag;
    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(!OnHand)
            return;
        
        if (Pointer.current == null)
            return;   // pas de souris ni d'écran tactile détecté
        
        transform.position = Pointer.current.position.ReadValue();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
       if (!inGame)
            return;
        
        if (transform.position.y > GeneralManager.Instance.gameFlow.currentPlayer.playerUI.GetPlayingSpaceY().x
           &&  transform.position.y < GeneralManager.Instance.gameFlow.currentPlayer.playerUI.GetPlayingSpaceY().y )
            GeneralManager.Instance.EventManager.TestPlayMove("aaa");
        
        else
            transform.position = startPosition;
    }
}
