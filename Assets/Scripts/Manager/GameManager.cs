using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
   public static GameManager instance;
    public GameState currentGameState{get;private set;}
    public static Action <GameState>OnGameStateChange;
    [SerializeField]bool isTesting;
    void Awake()
    {
        instance=this;
        DontDestroyOnLoad(this);
        
    }
    void Start()
    {
        Application.targetFrameRate=60;
        if (isTesting)
        {
            ChangeGameState(GameState.Playing);
        }
        else
        {
           currentGameState=GameState.Menu;
            OnGameStateChange?.Invoke(currentGameState);

        }
    }

    public void ChangeGameState(GameState state)
    {
        
        if(currentGameState==state) return;
        currentGameState=state;

        //call the action
        OnGameStateChange?.Invoke(currentGameState);
       
    }
    public void OnCharecterDied(bool isPlayer)
    {   
        UIManager.instance.ShowWiningScreen(!isPlayer);
    }

    public bool IsGamePlayAllowed()
    {
        return currentGameState==GameState.Playing;
    }
    
}

public enum GameState
{
    Menu,
    Playing,
    GameOver
}
