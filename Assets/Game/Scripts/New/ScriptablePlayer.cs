using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ScriptablePlayer", menuName = "Scriptable Objects/ScriptablePlayer")]
public class ScriptablePlayer : ScriptableObject
{
    [SerializeField] private string playerName;
    [SerializeField] List<Card> cardHand = new() , cardDeck = new() ;
    
    [SerializeField] Dictionary<AuraColor,int> allpoints;
    
    public string GetPlayerName()
    {   
        return playerName;
    }
    
    public void Init()
    {
        // cardHand = new List<Card>();
        // cardDeck = new List<Card>();
    }

    public void AddPoint(AuraColor col, int pnt)
    {
        allpoints[col] += pnt;
    }
    
    public void SubPoint(AuraColor col, int pnt)
    {
        allpoints[col] -= pnt;
    }
    public  List<Card> getCardDeck()
    {
        return cardDeck;
    }
    
}
