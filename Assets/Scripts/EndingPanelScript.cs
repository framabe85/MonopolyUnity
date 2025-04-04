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

    

    void Start()
    {
        //Localizo los botones
        YesButon = GameObject.Find("YesButton").GetComponent<Button>(); 
        NoButton = GameObject.Find("NoButton").GetComponent<Button>();

        //Los pongo a la espera de un click
        YesButon.onClick.AddListener(EndGame);
        NoButton.onClick.AddListener(ClosePanel);
        
    }

    
    // Esta funcion enlazara con la escena del Fin del juego
    void EndGame() 
    {
        Debug.Log("Game Over");
    }


    // Esta funcion cerrara el panel de fin de juego
    void ClosePanel()
    {
        gameObject.SetActive(false);
    }


}
