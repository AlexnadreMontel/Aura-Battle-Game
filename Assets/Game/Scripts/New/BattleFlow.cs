using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

// Les trois couleurs de l'aura (et des goûts du public).
public enum AuraColor { Blue, Red, Yellow }

// Les étapes d'un combat. Chaque valeur correspond à une boîte du schéma.
public enum BattleState
{
    Setup,          // Préparation : ordre de passage, public tiré au hasard
    PrepareChoregraphy, //Préparation de la choregraphie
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
    public BattleState State { get; private set; }
    public int CurrentTurn { get; private set; }     // commence à 1
    public int CurrentPlayer { get; private set; }   // index dans Players
    public List<PlayerSc> Players { get; } = new List<PlayerSc>();
    public List<AuraColor> Audience { get; } = new List<AuraColor>();

    int powersLeft;  // nombre de pouvoirs encore jouables ce tour

    // Prévient l'affichage à chaque entrée dans un nouvel état.
    public event Action<BattleState> StateChanged;

    public BattleFlow(int playerCount, int turnCount, int audienceSize)
    {
        //préparons le nombre de tours
        this.turnCount = turnCount;

        GeneralManager.Instance.BattleManager.Init();
        Players = GeneralManager.Instance.BattleManager.Players;
        
        //ajoutons les joueurs
        for (int i = 0; i < playerCount; i++)
        {
            Debug.Log(Players[i].GetPlayerName() + "A été ajouté");
        }
            
        //ajoutons l'audience
        for (int i = 0; i < audienceSize; i++)
            Audience.Add((AuraColor)rng.Next(3));   // 0, 1 ou 2 : une couleur au hasard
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
        if (State != BattleState.WaitForAction || powersLeft <= 0)
            return false;

        
        Enter(BattleState.ResolvePower);
        return true;
    }

    public bool PlayMove()
    {
        if (State != BattleState.WaitForAction)
            return false;

        Enter(BattleState.ResolveMove);   // jouer le move met fin au tour
        return true;
    }

    // --- Le moteur : ce qui se passe en entrant dans chaque état ---

    void Enter(BattleState next)
    {
        State = next;
        StateChanged?.Invoke(State);

        switch (State)
        { 
            case BattleState.Setup:
                ShufflePlayerOrder(); // qui joue en premier ? 
                CurrentTurn = 1;
                CurrentPlayer = 0;
                Enter(BattleState.Draw);
                break;
            
                // case BattleState.PrepareChoregraphy:
                //     break;
            
            case BattleState.Draw:
                powersLeft = 1;                       // 1 pouvoir maximum par tour
                Enter(BattleState.WaitForAction);
                break;

            case BattleState.WaitForAction:
                break;                                // on s'arrête ici et on attend une action

            case BattleState.ResolvePower:
                powersLeft--;
                Enter(BattleState.WaitForAction);
                break;
            
            case BattleState.ResolveMove: 
                // ajoute les points du move
                //révèle le public 
                
                
                
                //passe au joueur ou au tour suivant 
                if (CurrentPlayer + 1 < Players.Count) // au joueur suivant
                {
                    CurrentPlayer++;  
                    Enter(BattleState.Draw);
                }
                else // tour suivant
                {
                    CurrentTurn++;                    
                    CurrentPlayer = 0;        // tout le monde a joué
                    
                    if (CurrentTurn > turnCount)// dernier tour
                    {
                        Enter(BattleState.Count);
                        break;
                    }
                    
                    Enter(BattleState.Draw);
                }
                
                break;

            case BattleState.Reveal:
               
                break;

            case BattleState.Count:
                Enter(BattleState.End);               // plus tard : égalité = un tour en plus
                break;

            case BattleState.End:
                break;
        }
    }

    // Provisoire : pile ou face pour l'ordre de passage (deux joueurs).
    // La vraie règle (choix premier ou dernier) viendra plus tard.
    void ShufflePlayerOrder()
    {
        if (Players.Count == 2 && rng.Next(2) == 0)
            (Players[0], Players[1]) = (Players[1], Players[0]);
    }
    
}
