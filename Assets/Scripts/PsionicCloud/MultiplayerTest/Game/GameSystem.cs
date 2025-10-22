using System;
using UnityEngine;

public class GameSystem : MonoBehaviour
{
    public static GameSystem Instance { get; private set; }


    public event EventHandler OnDiceRolled;

    public class OnDiceRolledEventArgs : EventArgs
    {
        // Something??
    }
    
    private void Awake()
    {

        if (Instance)
        {
            throw new System.Exception("GameSystem already exists!");
        }
        
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Debug.Log("Hello from me!");
        }
        
    }
}
