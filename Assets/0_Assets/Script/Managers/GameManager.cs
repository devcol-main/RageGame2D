using System;

using UnityEngine;

//


public enum State
{
    WatintingToStart,
    GameStart,
    GamePause,
    GameResume,
    GameOver,
    
}


public class GameManager : Singleton<GameManager> 
{
    // EventHandlers
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }

    public event EventHandler OnPauseGame;
    public event EventHandler OnResumeGame;

    //
    public State GameState { get; private set; }

    // A new GameManager per scene load, so it always binds to that scene's Player and InputReader
    protected override bool PersistAcrossScenes => false;

    //
    protected override void Awake()
    {
        base.Awake();
        //GameState = State.WatintingToStart;
        GameState = State.GameStart;

        // just to make sure
        Time.timeScale = 1f;
    }

    void Start()
    {
        // both are missing in MainMenuScene
        if (InputReader.Instance != null)
            InputReader.Instance.OnMenuButtonPressed += InputReader_OnMenuButtonPressed;

        if (Player.Instance != null)
            Player.Instance.OnCrash += Player_OnCrash;
    }

    void OnDestroy()
    {
        if (InputReader.Instance != null)
            InputReader.Instance.OnMenuButtonPressed -= InputReader_OnMenuButtonPressed;

        if (Player.Instance != null)
            Player.Instance.OnCrash -= Player_OnCrash;

        if (instance == this)
            instance = null;
    }

    private void Player_OnCrash()
    {
        // if player life == 0
        //Player.Instance.
        OnGameOver();
    }

    private void InputReader_OnMenuButtonPressed(object sender, EventArgs e)
    {
        PauseResumeGame();
    }

    public void PauseResumeGame()
    {
        if (Time.timeScale == 1f)
        {
            PauseGame();
        }
        else if (Time.timeScale == 0f)
        {
            ResumeGame();
        }
    }

    public void GameStart()
    {
        SetState(State.GameStart);
        
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        SetState(State.GameResume);

        OnResumeGame?.Invoke(this, EventArgs.Empty);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        SetState(State.GamePause);

        OnPauseGame?.Invoke(this, EventArgs.Empty);
    }

    public void OnGameOver()
    {        
        SetState(State.GameOver);
    }

    private void SetState(State newState)
    {
        GameState = newState;
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs {state = GameState});
    }

    public void OnApplicationQuit()
    {
        //Debug.Log("from GM: OnApplicationQuit");

        Application.Quit();
    }



}
