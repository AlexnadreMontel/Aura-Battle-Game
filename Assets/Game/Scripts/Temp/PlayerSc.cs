using UnityEngine;
using System.Collections.Generic;

public class PlayerSc : MonoBehaviour
{
    [SerializeField] private string playerName;
    [SerializeField] private ScriptablePlayer stats;
    
    public PlayerUI playerUI;
    
    public ScriptablePlayer GetPlayerStats()
    {
        return stats;
    }
    
    public string GetPlayerName()
    {   
        return playerName;
    }
    
    public void Init()
    {
        playerUI = GetComponent<PlayerUI>();
        playerUI?.Init();
        
    }
    
    public void ViewDraw(List<Card> cardToDraw)
    {
        foreach (var v in cardToDraw)
        {
            v.GetPrefab().transform.SetParent(playerUI.GetHandTransform());
        }
    }

    public void SpawnCard(Card cardToDraw)
    {
        cardToDraw.SetPrefabInstance(Instantiate(cardToDraw.GetPrefab(),playerUI.GetDeckTransform()));
    }
    
}
