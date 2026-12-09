using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class ManCards : MonoBehaviour
{
    public class PlayerCards
    {
        public PlayerSc player;
        
        public List<Card> deck = new();          // pioche mélangée
        public List<Card> choregraphy = new();   // 5 moves, dans l'ordre
        public List<Card> hand = new();
    }
    
    // List<PlayerSc> players; 
    Dictionary<string,PlayerCards> allPlayerCards = new();

    public void Init(List<PlayerSc> players)
    {
        foreach (var _player in  players)
        {
            PlayerCards _playercard = new PlayerCards();
            
            allPlayerCards.Add(_player.GetPlayerName(),_playercard);
            
            foreach (var card in _player.GetPlayerStats().getCardDeck())
            {
                Card copy = Instantiate(card);   // nouvelle instance en mémoire
                _playercard.deck.Add(copy);          // sinon Unity ajoute "(Clone)"
            }

            foreach (var card in _playercard.deck)
                _player.SpawnCard(card);
                
        }
    }
    
    public List<Card> DrawFromDeck(string playerDraw,int nbToDraw = 1)
    {
        PlayerCards _playerCards = allPlayerCards[playerDraw];
        List<Card> _toReturn = new List<Card>();
        
        for (int i = nbToDraw; i > 0; i--)
        {
            Card cardToDraw = _playerCards.deck[^1];
            _playerCards.hand.Add(cardToDraw);
            _toReturn.Add(cardToDraw);
            
            _playerCards.deck.Remove(cardToDraw);
        }
        
        return _toReturn;
    }

    public void SetChoregraphy(string _player ,List<Card> _cards)
    {
        
        allPlayerCards[_player].choregraphy = _cards;
        
        
            Debug.Log(_player + "'s Deck contain " + allPlayerCards[_player].deck.Count );
        foreach (var v in allPlayerCards[_player].choregraphy)
        {
            allPlayerCards[_player].deck.Remove(v);
            Debug.Log(_player + "'s choregraphy contain " + v.ToString() );
            Debug.Log(_player + "'s change  " + allPlayerCards[_player].deck.Count );
            
        }

    }
}
