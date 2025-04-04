using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class FinalJuegoUI : MonoBehaviour
{
    // datos finales de la partida
    public List<string> nombresJugadores;
    public List<int> puntosJugadores;

    public void IrAPuntuaciones()
    {
        GameManager.instance.GuardarPuntuaciones();
        SceneManager.LoadScene("ScoreScene");
    }
}

