using System;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Transform Deck, Hand, Choregraphy;
    private PlayerSc myPlayer;

    public void Init()
    {
        myPlayer = GetComponent<PlayerSc>();
        
    }

    public Transform GetDeckTransform()
    {
        return Deck;
    } 
    public Transform GetHandTransform()
    {
        return Hand;
    } 
    public Transform GetChoregraphyTransform()
    {
        return Choregraphy;
    }
    
    
}
