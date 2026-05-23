using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string gameplayScene = "Gameplay";
    [SerializeField] private string menuScene = "Menu";
    [SerializeField] private string tutorialScene = "Tutorial";

    public void PlayGame()
    {
        Debug.Log("Play Game");
        SceneManager.LoadScene(gameplayScene);
    }
    public void ReturnToMenu()
    {
        Debug.Log("Menu Scene");
        SceneManager.LoadScene(menuScene);
    }

    public void TutorialMenu()
    {
        Debug.Log("Tutorial Scene");
        SceneManager.LoadScene(tutorialScene);

    }
    public void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit(); //exits the game.

    }

}
