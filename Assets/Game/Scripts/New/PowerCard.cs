using UnityEngine;

[CreateAssetMenu(fileName = "PowerCard", menuName = "Scriptable Objects/Cards/PowerCard")]
public class PowerCard : Card
{
    public override void Use()
    {
        GeneralManager.Instance.EventManager.TestPlayPower(CardName);    
    }
    
    
}
