using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;


/* 
                          *** ¡! ***
    
    OJO: El nombre de la clase no coincidia con el nombre del archivo.
         El nombre del archivo es ShowScores.cs y el nombre de la clase era FinalJuegoUI. 
         Esto puede causar confusión y errores si no se maneja correctamente.

        He cambiado el nombre de la clase a ShowScores para que coincida con el nombre del archivo.

Efren   2023-10-23                                                                                        
*** */

public class ShowScores : MonoBehaviour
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

