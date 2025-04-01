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
    public GameObject EndGamePanelTimer; // El panel en sí
    public TextMeshProUGUI ResultsText; // Asignar en el inspecto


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
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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

