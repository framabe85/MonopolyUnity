using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System;

public class EndGamePanel : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject endGamePanel;
    public Button restartButton;
    public Button menuButton;
    public Button closeButton;
    

    void Start()
    {
        restartButton.onClick.AddListener(RestartGame);
        menuButton.onClick.AddListener(ReturnToMenu);
        closeButton.onClick.AddListener(ClosePanel);
    }

    public void ShowEndGamePanel()
    {
        endGamePanel.SetActive(true);
    }

    private void RestartGame()
    {
        GameManager.instance.RestartGame();
        endGamePanel.SetActive(false);
    }

    private void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void ClosePanel()
    {
        endGamePanel.SetActive(false);
    }
}

