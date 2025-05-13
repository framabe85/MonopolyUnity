using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public float timeInSeconds = 2700f; // tiempo de la cuenta atrás. Se puede modificar en el inspector
    public TextMeshProUGUI timerText; // texto del temporizador
    public GameObject endGamePanelTime; // panel de final de juego
    public TextMeshProUGUI resultadosText;
    public GameObject ResultadosPanel;
    public bool tiempoActivo = false;//conseguimos que el tiempo empiece a contar cuando terminamos las inversiones de todos los jugadores



    private bool gameEnded = false;
    void Start()
    {
        timeInSeconds = TimeSettings.tiempoSeleccionado; // Asignamos el tiempo seleccionado en el dropdown
        UpdateTimerUI(); //esto asegura que el tiempo se muestre correctamente desde el principio
    }


    void Update()
    {
        if (gameEnded) return;

        if (tiempoActivo)
        {
            timeInSeconds -= Time.deltaTime;

            if (timeInSeconds <= 0)
            {
                timeInSeconds = 0;
                EndGame();
            }

            UpdateTimerUI();
        }
    }



    /*public void ShowEndGamePanel()
    {
        endGamePanelTime.SetActive(true);

        string textoFinal = "<size=150%><b>🏁 Resultados finales 🏁</b></size>\n\n";

        foreach (Player jugador in GameManager.instance.playersList)
        {
            textoFinal += $"<b>{jugador.TeamName}</b>\n💰 Dinero: {jugador.Money}\n😊 Felicidad: {jugador.Happiness}\n\n";
        }

        resultadosText.text = textoFinal;


    }*/

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Cambiar color cuando queda menos de un minuto
        if (timeInSeconds <= 60f)
        {
            // Rojo
            timerText.color = Color.red;

            // Parpadeo 
            float alpha = Mathf.PingPong(Time.time * 2, 1f); // Cambia entre 0 y 1
            timerText.color = new Color(1f, 0f, 0f, alpha);
        }
        else
        {
            // Color normal
            timerText.color = Color.black; 
        }
    }

    void EndGame()
    {
        gameEnded = true;
        Debug.Log("¡Se acabó el tiempo! Fin de la partida.");
        Time.timeScale = 0f; // Pausa el juego completo
        endGamePanelTime.SetActive(true); // Muestra el panel de fin
    }

    
}