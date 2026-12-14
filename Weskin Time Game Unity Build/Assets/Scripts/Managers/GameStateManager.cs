using UnityEngine;
using System;
using UnityEngine.UI;

public enum GameState
{
    Intro,
    Room,
    Calender,
    Laptop,
    Chatsim,
    Work,
    Ending_Homeless,
    Ending_MeOnly,
    Ending_StopWesker,
    Ending_SupportWesker,
    
}



public class GameStateManager : MonoBehaviour
{
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CurrentState = GameState.Work;
        ChangeState(GameState.Intro);
    }
    

    public GameObject roomCamera;
    public GameObject workCamera;
    // Add other cameras later, when they are actually in the scene

    private void DisableAllCameras()
    {
        roomCamera.SetActive(false);
        workCamera.SetActive(false);
        //endCamera.SetActive(false);
    }


    public GameObject introCanvas; //Intro is a black panel with text, no cam needeed


    public GameObject mainCanvas; // Will hold the money value and energy bar value, but for some views those particular elements will be hidden

    public GameObject roomCanvas;
    public GameObject workCanvas;
    public GameObject chatCanvas;
    public GameObject laptopCanvas;
    public GameObject calendarCanvas;
    public GameObject homelessCanvas;
    public GameObject meOnlyCanvas;
    public GameObject supportCanvas;
    public GameObject stopCanvas;

    private void DisableAllCanvas()
    {
        introCanvas.SetActive(false);
        laptopCanvas.SetActive(false);
        chatCanvas.SetActive(false);
        roomCanvas.SetActive(false);
        workCanvas.SetActive(false);
        calendarCanvas.SetActive(false);
        homelessCanvas.SetActive(false);
        meOnlyCanvas.SetActive(false);
        supportCanvas.SetActive(false);
        stopCanvas.SetActive(false);
    }

    public static GameStateManager Instance { get; private set; }
    public GameState CurrentState { get; private set; }
    public static event Action<GameState> OnGameStateChanged;
    
    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;

        DisableAllCameras();
        DisableAllCanvas();
        mainCanvas.SetActive(true);


        switch (newState)
        {
            case GameState.Intro:
            roomCamera.SetActive(true); // Still needs a camera active, or Unity will have an error
            mainCanvas.SetActive(false);
            introCanvas.SetActive(true);
            break;

            case GameState.Room:
            roomCamera.SetActive(true);
            roomCanvas.SetActive(true);
            laptopCanvas.SetActive(false);

            //Time.timeScale = 1f;
            break;

            case GameState.Laptop:
            roomCamera.SetActive(true);
            laptopCanvas.SetActive(true);
            chatCanvas.SetActive(false);
            break;

            case GameState.Chatsim:
            roomCamera.SetActive(true);
            chatCanvas.SetActive(true);
            break;

            case GameState.Work:
            workCamera.SetActive(true);
            workCanvas.SetActive(true);
           // Time.timeScale = 1f;
            break;

            case GameState.Ending_Homeless:
            //Time.timeScale = 1f;
            workCamera.SetActive(true);
            mainCanvas.SetActive(false);
            homelessCanvas.SetActive(true);
            break;

            case GameState.Ending_MeOnly:
           // Time.timeScale = 1f;
           mainCanvas.SetActive(false);
            workCamera.SetActive(true);
            meOnlyCanvas.SetActive(true);
            break;

            case GameState.Ending_StopWesker:
           // Time.timeScale = 1f;
           mainCanvas.SetActive(false);
            workCamera.SetActive(true);
            stopCanvas.SetActive(true);
            break;

            case GameState.Ending_SupportWesker:
           // Time.timeScale = 1f;
           mainCanvas.SetActive(false);
            workCamera.SetActive(true);
            supportCanvas.SetActive(true);
            break;

            case GameState.Calender:
            roomCamera.SetActive(true);
            calendarCanvas.SetActive(true);
            break;
        }

        OnGameStateChanged?.Invoke(newState);
    }

    public void GoToRoom()
        {
            ChangeState(GameState.Room);
        }

    public void GoToLaptop()
    {
        ChangeState(GameState.Laptop);
    }

    public void SetStateFromTwine(string stateName)
        {
            if (Enum.TryParse(stateName, true, out GameState state))
             ChangeState(state);
            else
            Debug.LogWarning("Twine asked for unknown state: " + stateName);
        }

    public void GoToChat()
    {
        ChangeState(GameState.Chatsim);
    }
}
