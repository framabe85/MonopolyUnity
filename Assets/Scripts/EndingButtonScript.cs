using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class EndingButtonScript : MonoBehaviour
{
    public GameObject EndingPanel;

    private void Start()
    {
        // Busco el botón dentro del objeto TMP
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OpenEndingPanel); // Agrego el listener al botón
        }
        else
        {
            Debug.LogError("No se encontró el botón en el objeto TMP"); // Manejo de error
        }
    }

    void OpenEndingPanel() // Método para abrir el panel
    {

        if (EndingPanel.activeSelf) // Verifico si el panel está activo o no
        {
            Debug.Log("El panel ya está activo.");
            return;
        }
        else
        { 
            // Si no está activo, lo activo
            EndingPanel.SetActive(true);
            Debug.Log("Panel activado.");

            // Y pauso el tiempo
            Time.timeScale = 0f; 
            }
    }
    
}

