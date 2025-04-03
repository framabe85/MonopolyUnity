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
    public Toggle fixedInvestmentToggle;
    public Toggle variableInvestmentToggle;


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

        // Cuando el jugador cambie el estado de "Inversión Fija", llamamos a OnToggleChanged y le pasamos ese toggle
        fixedInvestmentToggle.onValueChanged.AddListener(delegate { OnToggleChanged(fixedInvestmentToggle); });

        // Lo mismo para "Inversión Variable"
        variableInvestmentToggle.onValueChanged.AddListener(delegate { OnToggleChanged(variableInvestmentToggle); });

        // Mostrar el panel
        Invoke("ShowInvestmentPanel", 1f);
    }


     void ShowInvestmentPanel()
     {
         if (currentPlayerIndex < players.Count)
         {
             investmentPanel.SetActive(true);

            // Resetear los toggles cada vez que le toca a un jugador nuevo
            fixedInvestmentToggle.isOn = false;
             variableInvestmentToggle.isOn = false;


            //currentPlayerText.text = "Equipo: " + (currentPlayerIndex + 1);//muestra el equipo que le toca invertir

            Player currentPlayer = players[currentPlayerIndex];
            currentPlayerText.text = currentPlayer.TeamName;//muestra el nombre que le pongamos a cada equipo en su turno de inversion gracias al bucle for incrustado en el gameManager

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

    void OnToggleChanged(Toggle changedToggle)//metodo para que cuando se marque un toggle se desmarque el otro
    {
        if (changedToggle.isOn)
        {
            // Si el que marcó es el de inversión fija, desmarcamos el otro
            if (changedToggle == fixedInvestmentToggle)
                variableInvestmentToggle.isOn = false;
            // Si marcó inversión variable, desmarcamos el de inversión fija
            else if (changedToggle == variableInvestmentToggle)
                fixedInvestmentToggle.isOn = false;
        }
    }


    void CloseInvestmentPanel() //se consigue que cuando el jugador le de a cancelar no dejen de salir paneles sino que pase directamente al siguiente jugador dando por hecho que el que cancela no invierte nada
    {
        currentPlayerIndex++; // Pasar al siguiente jugador

        if (currentPlayerIndex < players.Count)
        {
            ShowInvestmentPanel(); // Mostrar panel para el siguiente jugador
        }
        else
        {
            investmentPanel.SetActive(false); // Si ya terminaron todos, cerrar panel
            Debug.Log("Todos los jugadores han realizado su inversión o la han cancelado.");
        }
    }


    void UpdatePlayerCard(Player player)
    {
        // Actualizar el texto de la tarjeta correspondiente al jugador
        TMP_Text playerMoneyText = playerMoneyTexts[players.IndexOf(player)];
        playerMoneyText.text = "Dinero: " + player.Money.ToString();
    }
}
