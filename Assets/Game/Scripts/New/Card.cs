using UnityEngine;

public abstract class Card : ScriptableObject
{   
    public string CardName;
    public string effectDescription;
    [SerializeField] private GameObject prefab;
    
    public virtual void Use()
    {
        /////// FAIT SPAWN LES CARD
    }

    public virtual void Effect()    
    {
       
    }

    public GameObject GetPrefab()
    {
        return prefab;
    }

   public void SetPrefabInstance(GameObject instance)
   {
       prefab = instance;
   }
    public string GetCardName()
    {
        return CardName;
    }
}



