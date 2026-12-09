using UnityEngine;
using System.Collections.Generic;

public class PlayerSc : MonoBehaviour
{
    [SerializeField] private string playerName;
    [SerializeField] private ScriptablePlayer stats;
    public PlayerUI playerUI;
    public bool readyToPlay = false;
    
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
            v.Draw();
        }
        
    }

    public void SpawnCard(Card cardToDraw)
    {
        cardToDraw.SetPrefabInstance(Instantiate(cardToDraw.GetPrefab(),playerUI.GetDeckTransformInChoreprep()));
        //cardToDraw.SetPrefabInstance(Instantiate(cardToDraw.GetPrefab(),playerUI.GetDeckTransform()));
    }

    public void UpdatePoint(ManPoint.PlayerPoint point) => playerUI.UpdatePoint(point);

    public void SetPregame()
    {
        playerUI.SetGameView(false);
        playerUI.SetChorePrepView(true);
    }
    
    public void SetGame()
    {
        playerUI.SetChorePrepView(false);
        playerUI.SetGameView(true);
    }
    
    
}
