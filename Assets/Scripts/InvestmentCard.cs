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
    public List<TMP_Text> playerMoneyTexts = new List<TMP_Text>();
    public TMP_Text currentPlayerText;
    public TMP_Text investmentErrorText;
    public List<TMP_Text> playerInvestmentTexts = new List<TMP_Text>();//almacenar inversion en la tarjeta de cada jugador


    private int currentPlayerIndex = 0;
    private int investmentAmount = 0;

    void Start()
    {
        // Buscar todos los jugadores
        //players.AddRange(FindObjectsOfType<Player>()); 1
        players.AddRange(FindObjectsByType<Player>(FindObjectsSortMode.InstanceID));


        if (players.Count == 0)
        {
            Debug.LogError("No se encontraron jugadores en la escena.");
            return;
        }
        // Ordenarlos por nombre
        players.Sort((a, b) => a.name.CompareTo(b.name));

        investmentPanel.SetActive(false);

        acceptButton.onClick.AddListener(AcceptInvestment);
        cancelButton.onClick.AddListener(CloseInvestmentPanel);
        investmentInput.onValueChanged.AddListener(ValidateInvestmentInput);

        investmentErrorText.text = "";
        investmentErrorText.gameObject.SetActive(false);

        Invoke("ShowInvestmentPanel", 0.5f);
    }

    void ShowInvestmentPanel()
    {
        investmentErrorText.text = "";
        investmentErrorText.gameObject.SetActive(false);

        if (currentPlayerIndex < players.Count)
        {
            investmentPanel.SetActive(true);
            Player currentPlayer = players[currentPlayerIndex];
            currentPlayerText.text = currentPlayer.TeamName;//muestra el nombre que le pongamos a cada equipo en su turno de inversion gracias al bucle for incrustado en el gameManager
            investmentInput.text = "";

            // Limpieza del mensaje de estado
            investmentErrorText.text = "";
            investmentErrorText.color = Color.red;
            investmentErrorText.gameObject.SetActive(false);

            //autofoco en el input de la inversion
            investmentInput.Select();
            investmentInput.ActivateInputField();

            Debug.Log("Turno del jugador " + (currentPlayerIndex + 1));
        }
        else
        {
            Debug.Log("Todos los jugadores han realizado su inversión.");
            investmentPanel.SetActive(false);
        }
    }

    public void AcceptInvestment()
    {
        //cuando acepto la inversion se limpian los mensajes de error
        investmentErrorText.text = "";
        investmentErrorText.gameObject.SetActive(false);

        if (!int.TryParse(investmentInput.text, out investmentAmount))
        {
            investmentErrorText.text = "Introduce una cantidad válida";
            investmentErrorText.color = Color.red;
            return;
        }

        Player currentPlayer = players[currentPlayerIndex];
        int maxInvestment = Mathf.FloorToInt(currentPlayer.Money * 0.2f);

        if (investmentAmount > maxInvestment)
        {
            investmentErrorText.text = $"No puedes invertir más del 20% del saldo ({maxInvestment}€)";
            investmentErrorText.color = Color.red;
            return;
        }

        if (investmentAmount <= 0 || investmentAmount > currentPlayer.Money)
        {
            investmentErrorText.text = "Cantidad no válida o saldo insuficiente";
            investmentErrorText.color = Color.red;
            return;
        }

        // Inversión válida
        currentPlayer.Money -= investmentAmount;
        currentPlayer.InvestmentAmount = investmentAmount;
        


        Debug.Log("Jugador " + (currentPlayerIndex + 1) + " invirtió: " + investmentAmount);
        Debug.Log("Dinero restante del jugador " + (currentPlayerIndex + 1) + ": " + currentPlayer.Money);
        UpdatePlayerCard(currentPlayer);

        
        investmentInput.text = "";
        investmentErrorText.text = "";
        investmentErrorText.gameObject.SetActive(false);

        currentPlayerIndex++;

        if (currentPlayerIndex < players.Count)
        {
            ShowInvestmentPanel();
        }
        else
        {
            investmentPanel.SetActive(false);
            Debug.Log("Todos los jugadores han realizado su inversión.");
            GameManager.instance.puedeLanzarDado = true;//bloquea el lanzar el dado pulsando Space hasta que todos los jugadores acaben su inversion
            Debug.Log("puedeLanzarDado ACTIVADO desde AcceptInvestment");
            GameObject.FindFirstObjectByType<GameTimer>().tiempoActivo = true;//hace que el tiempo empiece a contar cuando todos los jugadores acaben su inversion 2
            //GameTimer timer = GameObject.FindObjectOfType<GameTimer>(); 3
            GameTimer timer = GameObject.FindFirstObjectByType<GameTimer>();

            timer.tiempoActivo = true;
            timer.SendMessage("UpdateTimerUI");
        }
    }

    //se consigue que cuando el jugador le de a cancelar no dejen de salir paneles sino que pase directamente al siguiente jugador dando por hecho que el que cancela no invierte nada
    public void CloseInvestmentPanel()
    {
        Debug.Log("CANCELAR pulsado por: " + players[currentPlayerIndex].TeamName);

        players[currentPlayerIndex].InvestmentAmount = 0;//Almacena 0 cuando el jugador le da a no invertir
        UpdatePlayerCard(players[currentPlayerIndex]);

        currentPlayerIndex++;

        if (currentPlayerIndex < players.Count)
        {
            ShowInvestmentPanel();
        }
        else
        {
            investmentPanel.SetActive(false);
            Debug.Log("Todos los jugadores han realizado su inversión o la han cancelado.");
            GameManager.instance.puedeLanzarDado = true;//bloquea el lanzar el dado pulsando Space hasta que todos los jugadores acaben su inversion
            Debug.Log("puedeLanzarDado ACTIVADO desde InvestmentCard");
            //GameObject.FindObjectOfType<GameTimer>().tiempoActivo = true;//hace que el tiempo empiece a contar cuando todos los jugadores acaben su inversion 4
            GameTimer timer = Object.FindFirstObjectByType<GameTimer>();

            //GameTimer timer = GameObject.FindObjectOfType<GameTimer>(); 5
            GameObject.FindFirstObjectByType<GameTimer>().tiempoActivo = true;

            timer.tiempoActivo = true;
            timer.SendMessage("UpdateTimerUI");

        }
    }

    //actualizar el texto correspondiente de cada tarjeta de inversion a cada jugador que le toca
    public void UpdatePlayerCard(Player player)
    {
        int index = players.IndexOf(player);

        if (index >= 0 && index < playerMoneyTexts.Count)
        {
            playerMoneyTexts[index].text = "Dinero: " + player.Money.ToString()+"€";
            Debug.Log("Texto actualizado: " + playerMoneyTexts[index].text);

            //Mostrar inversión también
            if (index < playerInvestmentTexts.Count)
            {
                //playerInvestmentTexts[index].text = player.InvestmentAmount.ToString()+"€";
                playerInvestmentTexts[index].text = Mathf.FloorToInt(player.InvestmentAmount) + "€";
            }
        }
        else
        {
            Debug.LogWarning("No se pudo actualizar la tarjeta: índice fuera de rango o jugador no encontrado.");
        }
    }

    //validacion en tiempo real de la cantidad introducida en la inversion(input)
    public void ValidateInvestmentInput(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            investmentErrorText.text = "";
            investmentErrorText.gameObject.SetActive(false);
            return;
        }

        if (!int.TryParse(value, out int amount))
        {
            investmentErrorText.text = "Introduce una cantidad";
            investmentErrorText.color = Color.red;
            investmentErrorText.gameObject.SetActive(true);
            return;
        }

        Player currentPlayer = players[currentPlayerIndex];
        int maxInvestment = Mathf.FloorToInt(currentPlayer.Money * 0.2f);

        if (amount > maxInvestment)
        {
            investmentErrorText.text = $"No puedes invertir más del 20% del saldo ({maxInvestment}€)";
            investmentErrorText.color = Color.red;
            investmentErrorText.gameObject.SetActive(true);
        }
        else if (amount <= 0)
        {
            investmentErrorText.text = "La inversión debe ser mayor que 0";
            investmentErrorText.color = Color.red;
            investmentErrorText.gameObject.SetActive(true);
        }
        else
        {
            investmentErrorText.text = "Inversión válida";
            investmentErrorText.color = Color.green;
            investmentErrorText.gameObject.SetActive(true);
        }
    }
}



