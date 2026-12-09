#region  old
/*
 using UnityEngine;

using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class Man_Event : MonoBehaviour{}
{
    [Serializable] public class Player
    {
        [SerializeField] string playerName;

        public Player(string _name)
        {
            playerName = _name;
        }
    }

    enum Color
    {
        Bleu, Rouge, Jaune
    }

    public int playerNb, turnNb, publiqueNb;
    int currentPlayer, currentTurn;

    [SerializeField]List<Player> allPlayers;
    [SerializeField]List<Color> allPublic;

    public void Awake()
    {
        for (int i = 0 ;i < playerNb; i++)
            allPlayers.Add(new Player(i.ToString()));
        for (int i =  0 ; i < publiqueNb; i++)
            allPublic.Add((Color)Random.Range(0, 3));
        currentTurn = turnNb;
        GameLoop();
    }

    /*
    /*Color NewColor()
    /*{
    /*    switch (Random.Range(0f, 1f))
    /*    {
    /*        case >.66f: return Color.Bleu;
    /*        case >.33f: return Color.Rouge;
    /*        default: return Color.Jaune;
    /*    }
    /*}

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
*/
#endregion

using UnityEngine;

// Lien entre Unity et les règles : il crée le combat, écoute ses changements d'état
// et transmet les actions. Il ne contient aucune règle de jeu.
public class ManEvent : MonoBehaviour
{
    public int playerNb = 2;
    public int turnNb = 5;
    public int publiqueNb = 10;

    BattleFlow flow;

    void Start()
    {
        
        flow = new BattleFlow(playerNb, turnNb, publiqueNb);
        
        GeneralManager.Instance.gameFlow = flow;
        
        flow.StateChanged += OnStateChanged;
        flow.Start();
        
    }

    void OnDestroy()
    {
        flow.StateChanged -= OnStateChanged;
    }

    // Appelée par BattleFlow à chaque nouvel état.
    void OnStateChanged(BattleState state)
    {
        Debug.Log($"Tour {flow.currentTurn} | {flow.players[flow.currentPlayerIndex].GetPlayerName()} | {state}");
    }

    // Pour tester sans interface : clic droit sur le composant, en mode Play.

    //[ContextMenu("Jouer un pouvoir")]
    public void TestPlayPower(string effectDescription)
    {
        Debug.Log("TestPlayPower : " + effectDescription);
        if (flow.PlayPower()) Debug.Log("Pouvoir joué");
        else Debug.LogWarning("Pouvoir refusé");
    }

    public void StartGame()
    {
        if (flow.ValidChoregraphy()) Debug.Log("début de la partie ");
        else Debug.LogWarning("Quelqu'un n'est pas prêt");
    }
    
    //[ContextMenu("Jouer le move")]
    public void TestPlayMove(string effectDescription)
    {
        Debug.Log("TestPlayMove : " + effectDescription);
        if (!flow.PlayMove()) Debug.LogWarning("Move refusé");
    }
}
