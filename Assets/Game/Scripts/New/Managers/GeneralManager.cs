using UnityEngine;
using System.Collections.Generic;


public class GeneralManager : BaseManager
{
    List<BaseManager> AllManagers;
    private static GeneralManager _instance;
    
    public ManBattle BattleManager;
    public ManEvent EventManager;
    public ManCards cardManager;
    public ManPoint pointManager;
    public BattleFlow gameFlow;  
    
    
    private void Awake()
    {
        _instance = this;
    }
    
    public static GeneralManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("BattleManager not found");
            }
            return _instance;
        }
    }

    public BattleFlow GetFlow()
    {
        return gameFlow;
    }
    
}
