using UnityEngine;
using System.Collections.Generic;

public class ManBattle : BaseManager
{
    public List<PlayerSc> Players;
    public PlayerUI playerOne;
    public PlayerUI playerTwo;

    public void Init()
    {
        foreach (var v in Players)
        {
            v.Init();    
        }
        
        playerOne.gameObject.SetActive(false);
        playerTwo.gameObject.SetActive(false);
    }
    
    
}
