using UnityEngine;
using TMPro;  // Importa la librería de TextMeshPro
using UnityEngine.UI;

public class InstructionCard : MonoBehaviour
{
    public GameObject instructionPanel;  // Referencia al panel de la tarjeta anterior (Instrucciones)
    public GameObject investmentPanel;  // Referencia al panel de la tarjeta de inversiones

    public Button continueButton;  // Botón de continuar en la tarjeta de instrucciones

    void Start()
    {
        // Asegúrate de que el panel de inversión esté oculto al principio
        investmentPanel.SetActive(false);  // Desactiva el panel de inversión al inicio

        // Asignar la función del botón de continuar
        continueButton.onClick.AddListener(ShowInvestmentPanel);
    }

    // Función para mostrar el panel de inversión y ocultar el panel de instrucciones
    void ShowInvestmentPanel()
    {
        instructionPanel.SetActive(false);  // Oculta la tarjeta de instrucciones
        investmentPanel.SetActive(true);    // Muestra la tarjeta de inversiones
    }
}