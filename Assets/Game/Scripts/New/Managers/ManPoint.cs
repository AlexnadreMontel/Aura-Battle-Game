using System;
using UnityEngine;
using System.Collections.Generic;

public class ManPoint : MonoBehaviour
{
    
    public Dictionary<string,PlayerPoint> playerAuraPoints = new (); 
    
    [Serializable]
    public class PlayerPoint
    {
        Dictionary<AuraColor, int> auraPoints = new ();
        
        public PlayerPoint()
        {
            auraPoints.Add(AuraColor.Blue,0);
            auraPoints.Add(AuraColor.Red,0);
            auraPoints.Add(AuraColor.Yellow,0);
        }
        
        public Dictionary<AuraColor, int> GetAuraPoints()
        {
            return auraPoints;
        }
    }
    
    public void Init(List<PlayerSc> _players)
    {
        foreach (var myPlayer in _players)
        {
            playerAuraPoints.Add(myPlayer.GetPlayerName(),new PlayerPoint());
        }
    }
    
    public PlayerPoint GetPlayerPoint(PlayerSc _player)
    {
        Debug.Log(_player.GetPlayerName());
        return playerAuraPoints[_player.GetPlayerName()];
    }
    
    public void Addpoint(AuraColor color,int value)
    {
       
        string _playerToAdd = GeneralManager.Instance.gameFlow.GetCurrentPlayer().GetPlayerName();
        
        playerAuraPoints[_playerToAdd].GetAuraPoints()[color] += value ; 
        GeneralManager.Instance.gameFlow.GetCurrentPlayer().playerUI.UpdatePoint(playerAuraPoints[_playerToAdd]);
        
    }
    
    public void addBlue() =>Addpoint(AuraColor.Blue,1);
    public void addRed ()=>Addpoint(AuraColor.Red,1);
    public void addYellow ()=>Addpoint(AuraColor.Yellow,1);
    
    public void subtractBlue() =>Addpoint(AuraColor.Blue,-1);
    public void subtractRed ()=>Addpoint(AuraColor.Red,-1);
    public void subtractYellow () =>Addpoint(AuraColor.Yellow,-1);

    public void VerifyPlayerPoints()
    {
        foreach (var v in playerAuraPoints)
        {
            Debug.Log( v.Key + " AuraPoints = Blue" + v.Value.GetAuraPoints()[AuraColor.Blue]
                       + " Red" + v.Value.GetAuraPoints()[AuraColor.Red]
                       + " Yellow" + v.Value.GetAuraPoints()[AuraColor.Yellow]
                       );
        }
    }
    
    
    
    
}
