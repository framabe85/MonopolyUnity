using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using TMPro; 


public class EndingPanelScript : MonoBehaviour
{
    

    public Button YesButon;
    public Button NoButton;

    [SerializeField] private ShowScores ss; // Asigno la clase desde el Inspector el objeto que contiene el componente esta desactivado.
   
    void Start()
    {
        //Localizo los botones
        YesButon = GameObject.Find("YesButton").GetComponent<Button>(); 
        NoButton = GameObject.Find("NoButton").GetComponent<Button>();
        
        
        //Los pongo a la espera de un click
        YesButon.onClick.AddListener(EndGame);
        NoButton.onClick.AddListener(ClosePanel);

    }


    // Esta funcion acvara las puntuaciones y cierra el panel de fin de juego. Entrando en la escena de puntuaciones desde el la clase ShowScores.cs.
    void EndGame() 
    {
        gameObject.SetActive(false);
        ss.IrAPuntuaciones(); // Llamo a la funcion de la clase ShowScores.cs para que me lleve a la escena de puntuaciones
     
    }


    // Esta funcion cerrara el panel de fin de juego
    void ClosePanel()
    {
        gameObject.SetActive(false);

        Time.timeScale = 1f; // Reanudo el tiempo
    }


}
