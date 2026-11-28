using UnityEngine;

[CreateAssetMenu(fileName = "MoveCard", menuName = "Scriptable Objects/Card/MoveCard")]
public class MoveCard : Card
{
    private SerializeField Color; 
   
    
    public override void Use()
    {
        GeneralManager.Instance.EventManager.TestPlayMove(effectDescription);    
    }
}
