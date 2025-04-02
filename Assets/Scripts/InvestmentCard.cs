using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InvestmentCard : MonoBehaviour
{
    public GameObject investmentPanel;
    public TMP_InputField investmentInput;
    public Button acceptButton;
    public Button cancelButton;
    public List<Player> players = new List<Player>();
    public List<TMP_Text> playerMoneyTexts = new List<TMP_Text>(); // Referencias a los textos de dinero de cada jugador
    public TMP_Text currentPlayerText;

    private int currentPlayerIndex = 0;
    private int investmentAmount = 0;

    void Start()
    {
        // Buscar todos los jugadores
        players.AddRange(FindObjectsOfType<Player>());

        if (players.Count == 0)
        {
            Debug.LogError("No se encontraron jugadores en la escena.");
            return;
        }

        // Ordenarlos por nombre (puede ser por ID si tenés un campo)
        players.Sort((a, b) => a.name.CompareTo(b.name));

        // Ocultar panel al inicio
        investmentPanel.SetActive(false);

        // Asignar botones
        acceptButton.onClick.AddListener(AcceptInvestment);
        cancelButton.onClick.AddListener(CloseInvestmentPanel);

        // Mostrar el panel
        Invoke("ShowInvestmentPanel", 1f);
    }


     void ShowInvestmentPanel()
     {
         if (currentPlayerIndex < players.Count)
         {
             investmentPanel.SetActive(true);
             currentPlayerText.text = "Equipo: " + (currentPlayerIndex + 1);//muestra el equipo que le toca invertir
            Debug.Log("Turno del jugador " + (currentPlayerIndex + 1));
         }
         else
         {
             Debug.Log("Todos los jugadores han realizado su inversión.");
             investmentPanel.SetActive(false);
         }
     }


    void AcceptInvestment()
    {
        if (int.TryParse(investmentInput.text, out investmentAmount))
        {
            Player currentPlayer = players[currentPlayerIndex];

            if (investmentAmount > 0 && investmentAmount <= currentPlayer.Money)
            {
                currentPlayer.Money -= investmentAmount;
                Debug.Log("Jugador " + (currentPlayerIndex + 1) + " invirtió: " + investmentAmount);
                Debug.Log("Dinero restante del jugador " + (currentPlayerIndex + 1) + ": " + currentPlayer.Money);

                // Actualizar la tarjeta del jugador con el nuevo dinero
                UpdatePlayerCard(currentPlayer);

            }
            else
            {
                Debug.Log("Cantidad no válida o saldo insuficiente.");
                return;
            }
        }
        else
        {
            Debug.Log("Por favor, introduce un número válido.");
            return;
        }

        // Pasar al siguiente jugador
        currentPlayerIndex++;
        investmentInput.text = "";

        if (currentPlayerIndex < players.Count)
        {
            ShowInvestmentPanel();
        }
        else
        {
            CloseInvestmentPanel();
        }
    }

    void CloseInvestmentPanel()
    {
        investmentPanel.SetActive(false);
    }

    void UpdatePlayerCard(Player player)
    {
        // Actualizar el texto de la tarjeta correspondiente al jugador
        TMP_Text playerMoneyText = playerMoneyTexts[players.IndexOf(player)];
        playerMoneyText.text = "Dinero: " + player.Money.ToString();
    }
}
