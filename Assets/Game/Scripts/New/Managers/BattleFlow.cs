using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

// Les trois couleurs de l'aura (et des goûts du public).
[Serializable]
public enum AuraColor { Blue, Red, Yellow }

// Les étapes d'un combat. Chaque valeur correspond à une boîte du schéma.
public enum BattleState
{
    Setup,          // Préparation : ordre de passage, public tiré au hasard
    PrepareChoregraphy, //Préparation de la choregraphie
    SettingGame,
    Draw,           // Pioche (automatique)
    WaitForAction,  // Attente : le joueur actif joue un pouvoir (facultatif) puis un move
    ResolvePower,        // Résolution des effets (automatique)
    ResolveMove,        // Résolution des effets (automatique)
    Reveal,         // Révélation des goûts du public (automatique)
    Count,          // Décompte final (automatique)
    End             // Fin du combat
}

// Les règles du déroulement d'un combat.
// Cette classe n'utilise pas Unity : elle ne sait rien de l'affichage.
// Elle pourra donc tourner sur l'hôte, et être testée seule.
public class BattleFlow
{
    // --- Réglages ---
    readonly int turnCount;
    readonly Random rng = new Random();

    // --- État de la partie : lisible de l'extérieur, modifiable seulement ici ---
    public BattleState state { get; private set; }
    public int currentTurn { get; private set; }     // commence à un
    public int currentPlayerIndex { get; private set; }   // index dans Players
    public List<PlayerSc> players { get; } = new List<PlayerSc>();
    public PlayerSc currentPlayer { get;  private set;} = new PlayerSc();
    public List<ScriptablePlayer> playersStats { get; } = new List<ScriptablePlayer>();
    public List<AuraColor> audience { get; } = new List<AuraColor>();
    
    int powersLeft;  // nombre de pouvoirs encore jouables ce tour

    // Prévient l'affichage à chaque entrée dans un nouvel état.
    public event Action<BattleState> StateChanged;

    public BattleFlow(int playerCount, int turnCount, int audienceSize)
    {
        //préparons le nombre de tours
        this.turnCount = turnCount;
        players = GeneralManager.Instance.BattleManager.Players;
        GeneralManager.Instance.pointManager.Init(players);
        
        GeneralManager.Instance.BattleManager.Init();
        
        //ajoutons les joueurs
        for (int i = 0; i < playerCount; i++)
        {
            playersStats.Add(players[i].GetPlayerStats());
        }
        
        GeneralManager.Instance.cardManager.Init(players);
        
        //ajoutons l'audience
        for (int i = 0; i < audienceSize; i++)
            audience.Add((AuraColor)rng.Next(3));   // 0, 1 ou 2 : une couleur au hasard
    }

    public void Start()
    {
        Enter(BattleState.Setup);
    }

    // --- Les entrées : ce que les joueurs peuvent demander ---
    // Elles renvoient false si l'action est refusée (mauvais moment, plus de pouvoir...).
    // C'est ce que l'hôte fera plus tard avec les messages des clients.

    public bool PlayPower()
    {
        if (state != BattleState.WaitForAction || powersLeft <= 0)
            return false;

        Enter(BattleState.ResolvePower);
        return true;
    }

    public bool PlayMove()
    {
        if (state != BattleState.WaitForAction)
            return false;

        Enter(BattleState.ResolveMove);   // jouer le move met fin a le tour
        return true;
    }
    
    public bool ValidChoregraphy()
    {
        foreach (var v in players)
        {
            if(!v.readyToPlay)
                return false ;
        }
       
        Enter(BattleState.Draw);   // jouer le move met fin a le tour
        return true;
    }
    
    // --- Le moteur : ce qui se passe en entrant dans chaque état ---

    void Enter(BattleState next)
    {
        state = next;
        StateChanged?.Invoke(state);

        switch (state)
        { 
            case BattleState.Setup:
                ShufflePlayerOrder(); // Qui joue en premier ? 
                currentTurn = 1;
                currentPlayerIndex = 0;
                currentPlayer =  players[currentPlayerIndex];
                
                Enter(BattleState.WaitForAction);
                break;
            
                case BattleState.PrepareChoregraphy:
                
                foreach (var v in players)
                {
                    v.SetPregame();
                }
                Enter(BattleState.WaitForAction);

                break;
            
            case BattleState.Draw:
                powersLeft = 1; // 1 pouvoir maximum par tour
                
                currentPlayer.ViewDraw(GeneralManager.Instance.cardManager.DrawFromDeck(currentPlayer.name));
                
                Enter(BattleState.WaitForAction);
                break;

            case BattleState.WaitForAction:
            break;  // on s'arrête ici et on attend une action

            //to do 
            case BattleState.ResolvePower:
                powersLeft--;
                Enter(BattleState.WaitForAction);
                break; 
            //to do
            case BattleState.ResolveMove: 
                // ajoute les points du move
                //révèle le public 
                
            //passe au joueur ou au tour suivant 
            if (currentPlayerIndex + 1 < players.Count) // au joueur suivant
            {
                players[currentPlayerIndex].gameObject.SetActive(false);
                
                currentPlayerIndex++;  
                currentPlayer =  players[currentPlayerIndex];
                players[currentPlayerIndex].gameObject.SetActive(true);
                
                Enter(BattleState.Draw);
            }
            else // tour suivant
            {
                currentTurn++;                    
                
                players[currentPlayerIndex].gameObject.SetActive(false);
                
                currentPlayerIndex = 0;        // tout le monde a joué
                currentPlayer =  players[currentPlayerIndex];
                players[currentPlayerIndex].gameObject.SetActive(true);
                
                if (currentTurn > turnCount)// dernier tour
                {
                    Enter(BattleState.Count);
                    break;
                }
                
                Enter(BattleState.Draw);
            }
            
                break;
            //to do
            case BattleState.Reveal:
                break;
            //to do
            case BattleState.Count:
                Enter(BattleState.End);               // plus tard : égalité = un tour en plus
                GeneralManager.Instance.pointManager.VerifyPlayerPoints();
                
                break;
            //to do
            case BattleState.End:
                break;
        }
    }

    // Provisoire : pile ou face pour l'ordre de passage (deux joueurs).
    // La vraie règle (choix premier ou dernier) viendra plus tard.
    void ShufflePlayerOrder()
    {
        if (players.Count == 2 && rng.Next(2) == 0)
            (players[0], players[1]) = (players[1], players[0]);
        
        players[0].gameObject.SetActive(true);
    }
   
    public PlayerSc GetCurrentPlayer()
    {
        return currentPlayer;
    }
    
}
