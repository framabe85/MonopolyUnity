using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InvestmentCard : MonoBehaviour
{
    public GameObject investmentPanel; // Referencia al panel de inversión
    public TMP_InputField investmentInput; // InputField para introducir la cantidad
    public Button acceptButton; // Botón Aceptar
    public Button cancelButton; // Botón Cancelar

    private int investmentAmount = 0; // Cantidad de inversión

    void Start()
    {
        // Asegurar que el panel de inversión esté oculto al inicio
        investmentPanel.SetActive(false);

        // Mostrar la tarjeta después del Canvas de instrucciones
        Invoke("ShowInvestmentPanel", 1f); // Ajusta el tiempo según necesites

        // Asignar funciones a los botones
        acceptButton.onClick.AddListener(AcceptInvestment);
        cancelButton.onClick.AddListener(CloseInvestmentPanel);
    }

    void ShowInvestmentPanel()
    {
        investmentPanel.SetActive(true);
    }

    void AcceptInvestment()
    {
        if (int.TryParse(investmentInput.text, out investmentAmount))
        {
            Debug.Log("Inversión realizada: " + investmentAmount);
            // Aquí puedes agregar lógica para almacenar la inversión en el sistema del juego
        }
        else
        {
            Debug.Log("Por favor, introduce un número válido.");
        }

        CloseInvestmentPanel();
    }

    void CloseInvestmentPanel()
    {
        investmentPanel.SetActive(false);
    }
}
