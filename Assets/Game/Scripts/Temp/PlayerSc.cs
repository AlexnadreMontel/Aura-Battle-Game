using UnityEngine;
using System.Collections.Generic;

public class PlayerSc : MonoBehaviour
{
    private int playerAura;
    [SerializeField] private string playerName;
    [SerializeField] private ScriptablePlayer stats;
    [SerializeField] List<Card> cardHand, cardDeck;
    [SerializeField] PlayerUI playerUI;
    
    // public PlayerSc(string name = "No Name")
    // {
    //     playerName = name;
    // }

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
        
        cardDeck = new();
        cardHand = new List<Card>();
        
        foreach (var card in stats.getCardDeck())
        {
            Card copy = Instantiate(card);   // nouvelle instance en mémoire
            cardDeck.Add(copy);          // sinon Unity ajoute "(Clone)"
        }

        foreach (var card in cardDeck)
            card.SetPrefabInstance(Instantiate(card.GetPrefab(), playerUI.GetDeckTransform()));
        
        Debug.Log(("deckHave ") + cardDeck.Count);
    }
    
    public void DrawCard(int nbToDraw)
    {
        for (int i = 0; i < nbToDraw; i++)
        {
            cardHand.Add(cardDeck[0]);
            cardDeck.RemoveAt(0);
        }
    }

    public void DrawFromDeck(int nbToDraw = 1)
    {
        for (int i = nbToDraw; i > 0; i--)
        {
            Card cardToDraw = cardDeck[^1];
            cardHand.Add(cardToDraw);
            cardDeck.Remove(cardToDraw);
            cardToDraw.GetPrefab().transform.SetParent(playerUI.GetHandTransform());
        }
    }
    
    public void AddAura(int  nbToAdd)
    {
        playerAura = +nbToAdd;
    }
    public void RemoveAura(int   nbToRemove)
    {
        playerAura=-nbToRemove;
    }
}
