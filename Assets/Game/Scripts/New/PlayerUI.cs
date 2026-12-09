using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Transform deck, hand, choregraphy, deckInChoreprep;
    private PlayerSc myPlayer;
    [SerializeField] CanvasGroup gameCanvasGroup, pregameCanvasGroup;
    
    [SerializeField] Dictionary<AuraColor, TextMeshProUGUI> scoreTexts;
    [SerializeField] private Vector2 yPlayingZoneSize;
    [SerializeField] private Vector2 xPlayingZoneSize;
    
    public void Init()
    {
        myPlayer = GetComponent<PlayerSc>();
        UpdatePoint(GeneralManager.Instance.pointManager.GetPlayerPoint(myPlayer));
    }

    public Vector2 GetPlayingSpaceY()
    {
        return yPlayingZoneSize;
    }

    public Vector2 GetPlayingSpaceX()
    {
        return xPlayingZoneSize;
    }
    public Transform GetDeckTransform()
    {
        return deck;
    }

    public Transform GetDeckTransformInChoreprep()
    {
        return deckInChoreprep;
    }
    
    public Transform GetHandTransform()
    {
        return hand;
    } 
    public Transform GetChoregraphyTransform()
    {
        return choregraphy;
    }
    
    public void UpdatePoint(ManPoint.PlayerPoint point)
    {
        foreach (var v in point.GetAuraPoints())
        {
            scoreTexts[v.Key].text = v.Value.ToString();
        }
    }

    public void SetGameView(bool set)
    { if(set)
        {
            gameCanvasGroup.alpha = 1;
            gameCanvasGroup.blocksRaycasts = true;
        }
        else
        {
            gameCanvasGroup.alpha = 0;   
            gameCanvasGroup.blocksRaycasts = false;
        }
       
    }
    
    public void SetChorePrepView(bool set)
    {
        if(set)
        {
            pregameCanvasGroup.alpha = 1;
            pregameCanvasGroup.blocksRaycasts = true;
        }
        else
        {
            pregameCanvasGroup.alpha = 0;   
            pregameCanvasGroup.blocksRaycasts = false;
        }
    }
}
