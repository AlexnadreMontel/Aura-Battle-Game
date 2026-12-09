using UnityEngine;

public abstract class Card : ScriptableObject
{   
    public string CardName;
    public string effectDescription;
    [SerializeField] private DraggableItem prefab;
    
    public virtual void Use()
    {
        /////// FAIT SPAWN LES CARD
    }

    public virtual void Effect()    
    {
       
    }

    public DraggableItem GetPrefab()
    {
        return prefab;
    }

   public void SetPrefabInstance(DraggableItem instance)
   {
       prefab = instance;
       instance.myCard = this;
   }
   
    public string GetCardName()
    {
        return CardName;
    }

    public void Draw() => prefab.SetOnHand();

    
    
}



