using System;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    //Creating a static public variable so other scripts can access the private variables.
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI flightpoints_GUI;
    [SerializeField] private GameObject _gameOverScreen;
    [SerializeField] private GameObject _victoryScreen;

    [Header("Flightpoints")]
    public int flightpoints = 0; //public so it's accessible for FinchController.
    [SerializeField] private int flightpoints_max = 10;
    public bool infiniteMode; //infinite flying mode

    [Header("Music")]
    [SerializeField] private AudioSource _jukebox; //sources the two main themes in the game.
    [SerializeField] private AudioClip _levelTheme; //main theme when player is in level.
    [SerializeField] private AudioClip _deathTheme; //music when player dies
    [SerializeField] private AudioClip _victoryTheme; //music when player wins!

    //integers would need to be converted into strings so the GUI can read the values.
    private string flightpoints_string;
    private string flightpoints_max_string;

    private float Timer; //to count one second and remove flight points.
    

    private void Awake()
    {
        Instance = this; //for the static public variable so the compiler knows we are talking about this script.
        Time.timeScale = 1; //unfreeze the game when game has been restarted.

        //starts main level theme
        if (_jukebox) //if jukebox exists (declared in Unity)
        {
            if (_levelTheme) //if level theme exists (declared in Unity)
            {
            _jukebox.clip = _levelTheme; //assigning level theme clip to play on jukebox
            _jukebox.Play(); //plays the theme in-game.
            }
            else Debug.LogError("Level theme not configured. Hook it up in the editor."); //If the level theme wasn't declared

        }

        else Debug.LogError("Jukebox not configured. Hook it up in the editor."); //If the jukebox wasn't declared

        //disable game over screen at start
        if (_gameOverScreen) _gameOverScreen.SetActive(false); //if GUI exists (declared in Unity)
        else Debug.LogError("Game over screen not configured. Hook it up in the editor."); //If the GUI wasn't declared
        //disable victory screen at start
        if (_victoryScreen) _victoryScreen.SetActive(false); //if GUI exists (declared in Unity)
        else Debug.LogError("Victory screen not configured. Hook it up in the editor."); //If the GUI wasn't declared

        UpdateFP(); //check if the fp count is zero
    }

    public void AddFP(int amount)
    {
        if (flightpoints < flightpoints_max)
        {
        flightpoints += amount;
        UpdateFP(); //check if the fp count is zero
        }
    }

    public void RemoveFP(int amount)
    {
        if (flightpoints > 0) flightpoints -= amount;
        UpdateFP();
        CheckFP(); //check if the fp count is zero
    }

    public void CheckFP() //Checking flightpoints to see if it reached zero.
    {
        if (flightpoints < 1 && !infiniteMode) //If it reaches zero, we would disable flying, and the user cannot fly until the grab another feather.
        {
            FinchController.ToggleFlyingMode();
        }
    }

    private void UpdateFP() //Update the scoreboard to the current amount of flightpoints
    {
        if (flightpoints_GUI) //if GUI exists (declared in Unity)
        {
            //integers would need to be converted into strings so the GUI can read the values.
            flightpoints_string = flightpoints.ToString(); 
            flightpoints_max_string = flightpoints_max.ToString(); 
            flightpoints_GUI.text = "FP: " + flightpoints_string + "/" + flightpoints_max_string; 
        }
        else //If the GUI wasn't declared
        {
            Debug.LogError("Score Label not configured. Hook it up in the editor.");
        }
    }

    public void GameOver()
    {
        //starts game over theme
        if (_jukebox) //if jukebox exists (declared in Unity)
        {
            if (_deathTheme) //if death theme exists (declared in Unity)
            {
                _jukebox.clip = _deathTheme; //assigning death theme clip to play on jukebox
                _jukebox.Play(); //plays the theme in-game.
            }
            else Debug.LogError("Death theme not configured. Hook it up in the editor."); //If the level theme wasn't declared
        }
        Time.timeScale = 0; //freeze the game.
        //reveal the game over screen
        if (_gameOverScreen) _gameOverScreen.SetActive(true); //if GUI exists (declared in Unity)
        else Debug.LogError("Game over screen not configured. Hook it up in the editor."); //If the GUI wasn't declared
    }

    public void Victory()
    {
        //starts victory theme
        if (_jukebox) //if jukebox exists (declared in Unity)
        {
            if (_victoryTheme) //if victory theme exists (declared in Unity)
            {
                _jukebox.clip = _victoryTheme; //assigning victory theme clip to play on jukebox
                _jukebox.Play(); //plays the theme in-game.
            }
            else Debug.LogError("Victory theme not configured. Hook it up in the editor."); //If the level theme wasn't declared
        }
        Time.timeScale = 0; //freeze the game.
        //reveal the victory screen
        if (_victoryScreen) _victoryScreen.SetActive(true); //if GUI exists (declared in Unity)
        else Debug.LogError("Victory screen not configured. Hook it up in the editor."); //If the GUI wasn't declared

    }
}