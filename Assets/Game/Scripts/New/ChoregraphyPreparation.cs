using System;
using UnityEngine;
using System.Collections.Generic;

public class ChoregraphyPreparation : MonoBehaviour
{
    public List<TurnZone>  turnZones;
    public Dictionary<TurnZone,Card>  cards = new ();
    [SerializeField] private PlayerSc myPlayer;

    public void Awake()
    {
        foreach (var TZ in turnZones)
        {
            cards.Add(TZ, null);
        }

        Debug.Log("TurnZone Setted" + cards.Count);
    }

    public void SetChoregraphy()
    {
        List<Card> mychoregraphy = new List<Card>();

        foreach (var card in cards)
        {
            if (card.Value != null)
                mychoregraphy.Add(card.Value);

            else
            {
                Debug.LogWarning("il manque une ou plusieurs carte.s ");
                return;
            }
        }
        myPlayer.readyToPlay = true;
        GeneralManager.Instance.cardManager.SetChoregraphy(myPlayer.GetPlayerName(), mychoregraphy);
        
        
    }

    public void SetACard(TurnZone _turnZone, Card _card)
    {
        cards[_turnZone] = _card;
        Debug.Log("Card Setted" + _card.name);
        
    }
    
   
}
