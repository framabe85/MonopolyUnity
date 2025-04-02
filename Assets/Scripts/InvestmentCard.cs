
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
    private Player player; // Referencia al jugador

    void Start()
    {
        // Obtener la referencia del jugador 
        player = FindObjectOfType<Player>();

        if (player == null)
        {
            Debug.LogError("No se encontró la instancia del jugador.");
            return;
        }

        // Asegurar que el panel de inversión esté oculto al inicio
        investmentPanel.SetActive(false);

        // Mostrar la tarjeta después del Canvas de instrucciones
        Invoke("ShowInvestmentPanel", 1f); // Ajusta el tiempo 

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
            if (investmentAmount > 0 && investmentAmount <= player.Money)
            {
                player.Money -= investmentAmount; // Restar inversión del dinero del jugador
                Debug.Log("Inversión realizada: " + investmentAmount);
                Debug.Log("Dinero restante: " + player.Money);
            }
            else
            {
                Debug.Log("Cantidad no válida o saldo insuficiente.");
            }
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




