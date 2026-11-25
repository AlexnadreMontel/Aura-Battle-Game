using UnityEngine;
using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class Man_Event : MonoBehaviour
{
    [Serializable] public class Player
    {
        [SerializeField] string playerName;

        public Player(string _name)
        {
            playerName = _name;
        }
    }
   
    [Serializable] enum Publique
    {
        Bleu, Rouge, Jaune
    }

    public int playerNb, turnNb, publiqueNb;
    int currentPlayer, currentTurn;
    
    [SerializeField]List<Player> allPlayers;
    [SerializeField]List<Publique> allPublic;

    public void Awake()
    {
        for (int i = 0 ;i < playerNb; i++)
            allPlayers.Add(new Player(i.ToString()));
        for (int i =  0 ; i < publiqueNb; i++)
            allPublic.Add(NewPublique());
        currentTurn = turnNb;        
        GameLoop();
        
    }
    
    Publique NewPublique()
    {
        switch (Random.Range(0f, 1f))
        {
            case >.66f: return Publique.Bleu;
            case >.33f: return Publique.Rouge;
            default: return Publique.Jaune;
        }
    }

    void DeckOrganisation()
    {
        Debug.Log("DeckOrganisation");
    }
    
    void SetPlayerTurn()
    {
        float i = Random.Range(0f, 1f);
        
        Debug.Log("SetPlayerTurn" + " " + i);
        if (i >.5f)
        {
            (allPlayers[0], allPlayers[1]) = (allPlayers[1], allPlayers[0]);
        }
    }

    void NextPlayerTurn()
    {
        currentPlayer ++;
        
        if (currentPlayer >= allPlayers.Count)
        {
            currentPlayer = 0; currentTurn--;
        } 
    }
     
    void FinalCountdown()
    {
        Debug.Log("FinalCountdown");
    }

    void GameLoop()
    {
        DeckOrganisation();
        
        SetPlayerTurn();
        
        while(currentTurn > 0)
        {
            Debug.Log("next Player => " + currentPlayer + " " + currentTurn);
            
            NextPlayerTurn();
        }
        
        FinalCountdown();
    }
}
