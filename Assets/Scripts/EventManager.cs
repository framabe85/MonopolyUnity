using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngineInternal;

[System.Serializable]
public class TeamAnswer
{
    public GameObject answerPanel;      
    public TextMeshProUGUI answerText;  
    public List<Toggle> teamToggles;    
    public GameObject teamPanel;       
    [Header("Submit Button")]
    public Button submitButton;
}

public class EventManager : MonoBehaviour
{
    [Header("Referencias básicas")]
    public DiceGravity diceGravity;
    public TextMeshProUGUI promptObject;
    public Image eventImageObject;
    public Image eventImgFront;
    public Sprite[] eventImages;

    [Header("Game Objects")]
    public GameObject eventCard;
    public GameObject frontCard;
    public GameObject backCard;
    public GameObject firstAnswer;
    public GameObject secondAnswer;
    public GameObject thirdAnswer;
    public GameObject firstAnswerBox;
    public GameObject secondAnswerBox;
    public GameObject thirdAnswerBox;

    [Header("UI Elements")]
    public TextMeshProUGUI answerObject1, moneyObject1, happyObject1;
    public TextMeshProUGUI answerObject2, moneyObject2, happyObject2;
    public TextMeshProUGUI answerObject3, moneyObject3, happyObject3;

    [Header("Sistema de Respuestas")]
    public TeamAnswer[] teamAnswers = new TeamAnswer[3];  // Array con las tres respuestas posibles
    public Button confirmButton;                          // Botón para confirmar las selecciones
    public bool isAcceptOnlyCase;
    private Dictionary<int, Dictionary<string, int>> playerDecisions = new Dictionary<int, Dictionary<string, int>>();
    public List<int> cardsOffComBox = new List<int>();//creo una lista para guardar las opciones que se desactivan
    public List<int> cardsOffLuck = new List<int>();//creo una lista para guardar las opciones que se desactivan
    
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip cardActivatedSound;
    public AudioClip answerClickedSound;

    [Header("Estado del juego")]
    public bool cardBackIsActive;
    public bool isFlipping;
    public string prompt;
    public string answer1, answer2, answer3;
    public string currentCase;
    private int moneyResult1, moneyResult2, moneyResult3;
    private int happinessResult1, happinessResult2, happinessResult3;
    private Dictionary<int, Toggle> selectedToggles = new Dictionary<int, Toggle>();
    

    [Header("Submit Button")]
    public Button submitButton;

    [Header("Cursos")]
    public List<int> cybersecurityCoursePlayers = new List<int>(); // Lista para jugadores que hacen el curso de ciberseguridad


    void Start()
    {
        InitializeToggles();
        submitButton.onClick.AddListener(ProcessTeamResponses);
        submitButton.interactable = false;  // Empezar con el botón desactivado
    }

    void InitializeToggles()
    {
        int playerCount = PlayersManager.currentNumber;

        // Configurar cada panel de respuesta
        foreach (var teamAnswer in teamAnswers)
        {
            // Desactivar todos los toggles inicialmente
            foreach (var toggle in teamAnswer.teamToggles)
            {
                toggle.gameObject.SetActive(false);
                toggle.isOn = false;
            }

            // Activar solo los toggles necesarios
            for (int i = 0; i < playerCount && i < teamAnswer.teamToggles.Count; i++)
            {
                teamAnswer.teamToggles[i].gameObject.SetActive(true);
            }
        }

        // Configurar los listeners de los toggles
        for (int teamId = 0; teamId < playerCount; teamId++)
        {
            int capturedTeamId = teamId;
            for (int answerId = 0; answerId < teamAnswers.Length; answerId++)
            {
                int capturedAnswerId = answerId;
                if (teamId < teamAnswers[answerId].teamToggles.Count)
                {
                    Toggle toggle = teamAnswers[answerId].teamToggles[teamId];
                    toggle.onValueChanged.AddListener((isOn) =>
                        OnToggleChanged(isOn, capturedAnswerId, capturedTeamId));
                }
            }
        }
    }

   void OnToggleChanged(bool isOn, int answerId, int teamId)
{
    if (!GameManager.instance?.playersList[teamId].HasLost() ?? false)
    {
        if (isOn)
        {
            // Si ya había una selección previa para este jugador, desmarcala
            if (selectedToggles.ContainsKey(teamId))
            {
                selectedToggles[teamId].isOn = false;
            }
            
            // Registrar la nueva selección
            selectedToggles[teamId] = teamAnswers[answerId].teamToggles[teamId];
        }
        else
        {
            // Remover la selección si se desmarca
            if (selectedToggles.ContainsKey(teamId))
            {
                selectedToggles.Remove(teamId);
            }
        }

        UpdateSubmitButtonState();
    }
}
    void UpdateEventResults(int money1, int happiness1, int money2, int happiness2, int money3, int happiness3)
    {
        moneyObject1.text = money1.ToString();
        happyObject1.text = happiness1.ToString();
        moneyObject2.text = money2.ToString();
        happyObject2.text = happiness2.ToString();
        moneyObject3.text = money3.ToString();
        happyObject3.text = happiness3.ToString();
    }

    private void SetCardSprites(Sprite sprite)
    {
        eventImageObject.sprite = sprite;
        eventImgFront.sprite = sprite;
    }

    void UpdateEventUI()
    {
        if (isAcceptOnlyCase)
        {
            // Solo actualizar textos y resultados
            promptObject.text = prompt;
            UpdateEventResults(moneyResult1, happinessResult1, moneyResult2, happinessResult2, moneyResult3, happinessResult3);
            return;
        }

        // Lógica normal para casillas con respuestas
        bool hasAnswer1 = !string.IsNullOrEmpty(answer1) && firstAnswer.activeSelf;
        bool hasAnswer2 = !string.IsNullOrEmpty(answer2) && secondAnswer.activeSelf;
        bool hasAnswer3 = !string.IsNullOrEmpty(answer3) && thirdAnswer.activeSelf;

        // Actualizar visibilidad de los paneles
        teamAnswers[0].answerPanel.SetActive(hasAnswer1);
        teamAnswers[1].answerPanel.SetActive(hasAnswer2);
        teamAnswers[2].answerPanel.SetActive(hasAnswer3);

        // Actualizar textos y toggles
        if (hasAnswer1)
        {
            teamAnswers[0].answerText.text = answer1;
            UpdateTogglesForAnswer(teamAnswers[0]);
        }
        if (hasAnswer2)
        {
            teamAnswers[1].answerText.text = answer2;
            UpdateTogglesForAnswer(teamAnswers[1]);
        }
        if (hasAnswer3)
        {
            teamAnswers[2].answerText.text = answer3;
            UpdateTogglesForAnswer(teamAnswers[2]);
        }

        // Actualizar resultados y prompt
        UpdateEventResults(moneyResult1, happinessResult1, moneyResult2, happinessResult2, moneyResult3, happinessResult3);
        promptObject.text = prompt;
    }

    private void UpdateTogglesForAnswer(TeamAnswer teamAnswer)
    {
        if (teamAnswer == null) return;

        for (int teamId = 0; teamId < teamAnswer.teamToggles.Count; teamId++)
        {
            if (teamId < GameManager.instance.playersList.Count)
            {
                Player player = GameManager.instance.playersList[teamId];
                bool playerHasLost = player.HasLost();

                if (teamAnswer.teamToggles[teamId] != null)
                {
                    // Verifico si el jugador ya hizo el curso de ciberseguridad
                    if ( currentCase == "Courses1" && cybersecurityCoursePlayers.Contains(teamId))
                    {
                        teamAnswer.teamToggles[teamId].interactable = false; // Deshabilitar el toggle
                        teamAnswer.teamToggles[teamId].isOn = true; // Marcarlo como seleccionado
                    }
                    else
                    {
                        teamAnswer.teamToggles[teamId].gameObject.SetActive(!playerHasLost);
                        teamAnswer.teamToggles[teamId].interactable = !playerHasLost; // Habilitar/deshabilitar según el estado del jugador
                    }

                    // Si el jugador ha perdido, limpiar su selección
                    if (playerHasLost)
                    {
                        teamAnswer.teamToggles[teamId].isOn = false;
                        if (selectedToggles.ContainsKey(teamId))
                        {
                            selectedToggles.Remove(teamId);
                        }
                    }
                }
            }
            else
            {
                if (teamAnswer.teamToggles[teamId] != null)
                {
                    teamAnswer.teamToggles[teamId].gameObject.SetActive(false);
                    teamAnswer.teamToggles[teamId].isOn = false;
                }
            }
        }

        UpdateSubmitButtonState();
    }



    private void UpdateSubmitButtonState()
    {
        // Si es un caso de solo aceptar, mantener el botón activo
        if (isAcceptOnlyCase)
        {
            submitButton.interactable = true;
            return;
        }

        // Para casos normales, verificar las selecciones
        List<int> activePlayers = new List<int>();
        for (int i = 0; i < GameManager.instance.playersList.Count; i++)
        {
            if (!GameManager.instance.playersList[i].HasLost())
            {
                activePlayers.Add(i);
            }
        }

        // Verificar si todos los jugadores activos han seleccionado
        bool allActivePlayersSelected = true;
        foreach (int activePlayerId in activePlayers)
        {
            if (!selectedToggles.ContainsKey(activePlayerId))
            {
                allActivePlayersSelected = false;
                break;
            }
        }

        // Activar el botón solo si todos los jugadores activos han seleccionado
        submitButton.interactable = allActivePlayersSelected && activePlayers.Count > 0;
    }


    private int CountActivePlayers()
    {
        int count = 0;
        if (GameManager.instance?.playersList != null)
        {
            for (int i = 0; i < GameManager.instance.playersList.Count; i++)
            {
                Player player = GameManager.instance.playersList[i];
                if (player != null && !player.HasLost())
                {
                    count++;
                }
            }
        }
        return count;
    }

    void ProcessTeamResponses()
    {
        audioSource.PlayOneShot(answerClickedSound);

        // Manejar casos de solo aceptar
        if (isAcceptOnlyCase)
        {
            // Aplicar efectos a todos los jugadores activos
            foreach (Player player in GameManager.instance.playersList)
            {
                if (!player.HasLost())
                {
                    player.Money += moneyResult2;
                    player.Happiness += happinessResult2;
                }
            }

            // Deshabilitar interacción
            submitButton.interactable = false;
            cardBackIsActive = true;

            // Iniciar secuencia de cierre
            StartCoroutine(DeactivateCardAfterDelay(0.5f));
            return;
        }

        bool isPassTile = (answer1 == "" && answer2 == "Aceptar" && answer3 == "");

        if (isPassTile)
        {
            // Para casillas de paso, simplemente cerrar la carta
            audioSource.PlayOneShot(answerClickedSound);
            DisableToggles();
            submitButton.interactable = false;
            GameManager.instance.EndTurn();
            diceGravity.isThrowing = false;
            GameManager.instance.diceThrown = false;
            cardBackIsActive = true;
            StartCoroutine(DeactivateCardAfterDelay(0.5f));
            return;
        }

        // Procesar las respuestas solo de los jugadores activos
        foreach (var teamSelection in selectedToggles)
        {
            int teamId = teamSelection.Key;
            Player player = GameManager.instance.playersList[teamId];

            if (player != null && !player.HasLost())
            {
                for (int answerId = 0; answerId < teamAnswers.Length; answerId++)
                {
                    if (teamAnswers[answerId].teamToggles.Contains(teamSelection.Value))
                    {
                        SavePlayerDecision(teamId, currentCase, answerId + 1);

                        if (currentCase == "Courses1" && answerId == 0) // Respuesta 1: "Hago el curso"
                        {
                            if (!cybersecurityCoursePlayers.Contains(teamId)) // Evitar duplicados
                            {
                                cybersecurityCoursePlayers.Add(teamId); // Añadir jugador a la lista
                            }
                        }

                        switch (answerId)
                        {
                            case 0:
                                player.Money += moneyResult1;
                                player.Happiness += happinessResult1;
                                break;
                            case 1:
                                player.Money += moneyResult2;
                                player.Happiness += happinessResult2;
                                break;
                            case 2:
                                player.Money += moneyResult3;
                                player.Happiness += happinessResult3;
                                break;
                        }
                        break;
                    }
                }
            }

            if (answer2 == "Aceptar" && teamAnswers[1].answerPanel.activeSelf)
            {
                foreach (Player currentPlayer in GameManager.instance.playersList)
                {
                    if (!currentPlayer.HasLost())
                    {
                        currentPlayer.Money += moneyResult2;
                        currentPlayer.Happiness += happinessResult2;
                    }
                }
            }

            if (player != null && !player.HasLost())
            {
                if (teamAnswers[0].teamToggles.Contains(teamSelection.Value))
                {
                    // Si acepta el trabajo (primera respuesta)
                    if (currentCase == "JobOffer1")
                    {
                        player.SetRegularJobBonus(30);
                    }
                    else if (currentCase == "JobOffer2")
                    {
                        player.SetRegularJobBonus(50);  // Sobreescribe el bonus anterior si existía
                    }
                }
            }
        }

        // Deshabilitar interacción y preparar para cerrar la carta
        DisableToggles();
        audioSource.PlayOneShot(answerClickedSound);
        submitButton.interactable = false;
        cardBackIsActive = true;

        // Iniciar secuencia de cierre con corrutina
        StartCoroutine(DeactivateCardAfterDelay(0.5f));
    }

    // Método para guardar decisiones
    private void SavePlayerDecision(int teamId, string caseId, int answer)
    {
        if (!playerDecisions.ContainsKey(teamId))
        {
            playerDecisions[teamId] = new Dictionary<string, int>();
        }
        playerDecisions[teamId][caseId] = answer;
    }

    // Método para verificar decisiones
    private bool CheckPlayerDecision(int teamId, string caseId, params int[] validAnswers)
    {
        if (playerDecisions.ContainsKey(teamId) &&
            playerDecisions[teamId].ContainsKey(caseId))
        {
            return validAnswers.Contains(playerDecisions[teamId][caseId]);
        }
        return false;
    }


    void DisableToggles()
    {
        foreach (var teamAnswer in teamAnswers)
        {
            foreach (var toggle in teamAnswer.teamToggles)
            {
                toggle.interactable = false;
            }
        }
    }

    void ResetToggles()
    {
        isAcceptOnlyCase = false;
        selectedToggles.Clear();
        foreach (var teamAnswer in teamAnswers)
        {
            foreach (var toggle in teamAnswer.teamToggles)
            {
                toggle.isOn = false;
                toggle.interactable = true;
            }
        }
        submitButton.interactable = false;
    }


    public void HandleEvent(string tag)
    {
        currentCase = tag;
        ResetToggles();
        frontCard.transform.localRotation = Quaternion.Euler(0, 0, 0);
        firstAnswer.SetActive(true);
        firstAnswerBox.SetActive(true);
        secondAnswer.SetActive(true);
        secondAnswerBox.SetActive(true);
        thirdAnswer.SetActive(true);
        thirdAnswerBox.SetActive(true);
        audioSource.PlayOneShot(cardActivatedSound);
        switch (tag)
        {
            case "ComunityBox":
                SetCardSprites(eventImages[1]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                teamAnswers[1].answerPanel.SetActive(true);
                
                
                prompt = "¡Caja de comunidad!";

                int rangeList = 9;
                int na;
                if(cardsOffComBox.Count != rangeList) //si hay cartas de comunidad disponibles entro.
                {
                    do //realizo un bucle para que la variable na no se repita en la lista de cartas mientras la variable na este en cardsOffComBox
                    {
                        na = UnityEngine.Random.Range(0, 9);

                    } while (cardsOffComBox.Contains(na)); 

                    switch (na)
                        {
                            case 0:
                                answer2 = "Hay que pagar una derrama por pintar la fachada de la comunidad";
                                moneyResult2 = -200;
                                happinessResult2 = -4;
                                cardsOffComBox.Add(na);
                                break;
                            case 1:
                                answer2 = "Colaboras con un proyecto de CajaSol en defensa de los delfines";
                                moneyResult2 = -400;
                                happinessResult2 = 6;
                                cardsOffComBox.Add(na);
                                break;
                            case 2:
                                answer2 = "Colaboras con tu vecino y le compras 2 papeletas para su viaje de fin de curso";
                                moneyResult2 = -20;
                                happinessResult2 = 2;
                                cardsOffComBox.Add(na);
                                break;
                            case 3:
                                answer2 = "Tras las lluvias torrenciales en tu ciudad decides ayudar a los afectados.";
                                moneyResult2 = -100;
                                happinessResult2 = 4;
                                cardsOffComBox.Add(na);
                                break;
                            case 4:
                                answer2 = "Reparaciones urgentes de la tubería general en tu comunidad.";
                                moneyResult2 = -200;
                                happinessResult2 = -4;
                                cardsOffComBox.Add(na);
                                break;
                            case 5:
                                answer2 = "¡Llegan las fiestas de la comunidad! Debes contribuir con el vecindario.";
                                moneyResult2 = -60;
                                happinessResult2 = 1;
                                cardsOffComBox.Add(na);
                                break;
                            case 6:
                                answer2 = "Debes pagar la tarifa de limpieza de las calles de tu comunidad.";
                                moneyResult2 = -80;
                                happinessResult2 = -2;
                                cardsOffComBox.Add(na);
                                break;
                            case 7:
                                answer2 = "Descubres que tu seguro no cubre algunos daños causados por falta de mantenimiento de tus electrodomesticos.";
                                moneyResult2 = -200;
                                happinessResult2 = -6;
                                cardsOffComBox.Add(na);
                                break;
                            case 8:
                                answer2 = "Has perdido tu pasaporte y necesitas uno nuevo";
                                moneyResult2 = -100;
                                happinessResult2 = -3;
                                cardsOffComBox.Add(na);
                                break;

                        }

                }
                else //Si ya no hay cartas de comunidad disponibles muestro un mensaje en la carta.
                {
                    answer2 = "No hay más cartas de comunidad disponibles, pero tranquilo, se volveran a barajar las cartas para el proximo turno.";
                    moneyResult2 = 0;
                    happinessResult2 = 0;
                    prompt = "¡Te libraste por los pelos! ";
                    cardsOffComBox.Clear();
                }

                foreach (var toggle in teamAnswers[1].teamToggles) //aqui desactivo los toggles de la segunda respuesta
                                {
                    toggle.gameObject.SetActive(false);
                }
               
                submitButton.interactable = true;
                break;

            case "Luck":
                
                SetCardSprites(eventImages[6]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                teamAnswers[1].answerPanel.SetActive(true);

                int rangeListLuck = 11;
                int naLuck;

                if (cardsOffLuck.Count != rangeListLuck) //si hay cartas de suerte disponibles entro.
                {
                    do //realizo un bucle para que la variable na no se repita en la lista de cartas mientras la variable na este en cardsOffLuck
                    {
                        naLuck = UnityEngine.Random.Range(0, 11);
                    } while (cardsOffLuck.Contains(naLuck));
                    switch (naLuck)
                    {
                        case 0:
                            answer2 = "Recibes un pequeño premio en un sorteo.";
                            moneyResult2 = 150;
                            happinessResult2 = 1; //en lugar de 2
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 1:
                            answer2 = "Recibes un reembolso de impuestos.";
                            moneyResult2 = 200;
                            happinessResult2 = 2;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 2:
                            answer2 = "Recibes una multa de trafico por circular manipulando el teléfono movil";
                            moneyResult2 = -600;
                            happinessResult2 = -6;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 3:
                            answer2 = "Recibes una carta de tu abuela con un regalo sorpresa.";
                            moneyResult2 = 200;
                            happinessResult2 = 5;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 4:
                            answer2 = "Recibes un regalo de tus abuelos.";
                            moneyResult2 = 150;
                            happinessResult2 = 5;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 5:
                            answer2 = "¡Vaya suerte! Te encuentras dinero en la calle";
                            moneyResult2 = 100;
                            happinessResult2 = 2;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 6:
                            answer2 = "Te toca ir a un viaje que no deseas, pero lo haces por un buen amigo.";
                            moneyResult2 = -200;
                            happinessResult2 = -2;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 7:
                            answer2 = "¡Qué cabeza! Debes pagar una sanción por un error al declarar tus impuestos";
                            moneyResult2 = -250;
                            happinessResult2 = -2;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 8:
                            answer2 = "¡Desazte de la ropa vieja! Dijo tu madre, y encontraste una sorpresa en un pantalón.";
                            moneyResult2 = 120;
                            happinessResult2 = 4;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 9:
                            answer2 = "Cuidado con el Fishing! Caiste en una estafa, ¡nunca des tus datos bancarios a nadie!";
                            moneyResult2 = -600;
                            happinessResult2 = -8;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 10:
                            answer2 = "¡Qué suerte! Ganas un bonus por el trabajo bien hecho.";
                            moneyResult2 = 500;
                            happinessResult2 = 8;
                            cardsOffLuck.Add(naLuck);
                            break;
                    }
                }
                else //Si ya no hay cartas de suerte disponibles muestro un mensaje en la carta.
                {
                    answer2 = "No hay más cartas de suerte disponibles, pero tranquilo, se volveran a barajar las cartas para el proximo turno.";
                    moneyResult2 = 0;
                    happinessResult2 = 0;
                    prompt = "¡Ups! ";
                    cardsOffLuck.Clear();
                }

                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "¡Suerte!";

                submitButton.interactable = true;
                break;

            case "NoEffect":
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = "No hay efecto en esta casilla.";
                answer2 = "Aceptar";
                foreach (var teamAnswers in teamAnswers)
                {
                    foreach (var toggle in teamAnswers.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                submitButton.interactable = true;
                break;
            case "BuyPet":
                SetCardSprites(eventImages[0]);
                prompt = @"Estás en una tienda de mascotas y ves un adorable gatito que te encanta." +
                "Siempre has querido tener uno,pero sabes que tener un gato implica responsabilidades y gastos a largo plazo." + "¿Qué decides hacer?";
                answer1 = "Adopto al gato y le compro todo lo necesario.";
                answer2 = "Adopto al gato, pero solo lo esencial.";
                answer3 = "No quiero mascota por ahora.";
                moneyResult1 = -425; // Coste inicial de 150€ pero lo cambio a 425
                happinessResult1 = 4; // +4 caritas felices
                moneyResult2 = -110; // Coste inicial de 50€ pero lo cambio a 110
                happinessResult2 = 6; // +3 caritas felices pero lo cambio a 6
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = -1; // -1 carita triste por la decepción

                break;
            case "LuckyTile":
                SetCardSprites(eventImages[1]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "¡Caja de comunidad!";
                
                int na1 = UnityEngine.Random.Range(0, 4);
                switch (na1)
                {
                    case 0:
                        answer2 = "Hay que pagar una derrama por pintar la fachada de la comunidad";
                        moneyResult2 = -200;
                        happinessResult2 = -4;
                        break;
                    case 1:
                        answer2 = "Colaboras con un proyecto de CajaSol en defensa de los delfines";
                        moneyResult2 = -400;
                        happinessResult2 = 6;
                        break;
                    case 2:
                        answer2 = "Colaboras con tu vecino y le compras 2 papeletas para su viaje de fin de curso";
                        moneyResult2 = -20;
                        happinessResult2 = 2;
                        break;
                    case 3:
                        answer2 = "Tras las lluvias torrenciales en tu ciudad decides ayudar a los afectados.";
                        moneyResult2 = -100;
                        happinessResult2 = 4;
                        break;

                }
                //answer2 = "Recibes un reembolso de impuestos.";
                //moneyResult2 = 200;
                //happinessResult2 = 1;
                submitButton.interactable = true;
                break;
            case "BuyPet1":
                SetCardSprites(eventImages[2]);
                prompt = @"En un refugio de animales has visto un perro que te ha conquistado con su mirada." +
                @"Te imaginas jugando con él y disfrutando de su compañía, pero también sabes que un perro requiere mucho tiempo, cuidado y dinero."+
                @"¿Qué decides hacer?";
                answer1 = "Adopto al perro y compro todo lo necesario.";
                answer2 = "Adopto al perro, pero solo lo básico.";
                answer3 = "No quiero un perro por ahora.";
                moneyResult1 = -220; // Coste inicial de 200€ lo cambio a 220
                happinessResult1 = 4; // +5 caritas felices pero lo cambio a 4
                moneyResult2 = -80; // Coste inicial de 80€
                happinessResult2 = 6; // +4 caritas felices lo cambio a 6
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = -1; // -2 caritas por la dificultad de decir que no lo cambio a -1
                break;
            case "MoneyPrize":
                SetCardSprites(eventImages[3]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "Recibes un premio de 1000€ por un concurso.";
                answer2 = "Aceptar";
                moneyResult2 = 1000;
                happinessResult2 = 10; //cambio la felicidad a 10
                submitButton.interactable = true;
                break;
            case "SpecialSaleTile":
                SetCardSprites(eventImages[4]); ;
                prompt = @"¡Es Black Friday! Las tiendas están llenas de ofertas y descuentos irresistibles." + 
                @"Sientes la presión de aprovechar estas promociones, pero sabes que gastar sin planear puede afectar tu presupuesto." + 
                @"¿Qué decides hacer?";
                answer1 = "Aprovecho las ofertas y compro todo lo que deseo.";
                answer2 = "Hago una lista de necesidades y me limito a lo que necesito.";
                answer3 = "Decido no comprar nada.";
                moneyResult1 = -800; // Coste de 300€ lo modifico a 800
                happinessResult1 = 4; // +4 caritas felices
                                      // Impacto a largo plazo, posibles dificultades económicas futuras
                moneyResult2 = -130; // Coste de 100€ modifico a 130
                happinessResult2 = 2; // +2 caritas felices
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = -1; // -1 carita por frustración
                break;
            case "JobOffer":
                SetCardSprites(eventImages[5]); ;
                prompt = @"Te han ofrecido un trabajo de una noche como ayudante de cocina en un restaurante italiano." + 
                @"Es una oportunidad puntual para ganar algo de dinero, pero perderás tiempo de ocio. ¿Qué decides hacer?";
                answer1 = "Acepto el trabajo.";
                answer2 = "Rechazo el trabajo y salgo con mis amigos a cenar.";
                answer3 = "Rechazo el trabajo y me quedo en casa relajándome.";
                moneyResult1 = 100; // Ganancia puntual
                happinessResult1 = -2; // Noche ocupada y algo de estrés
                moneyResult2 = -45; // Coste de la cena
                happinessResult2 = 3; // Diversión con amigos
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = 1; // Relajación en casa
                break;
            case "MisteryTile":
                SetCardSprites(eventImages[6]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "¡Suerte!";
                int na2 = UnityEngine.Random.Range(0, 4);
                switch (na2)
                {
                    case 0:
                        answer2 = "Recibes un pequeño premio en un sorteo.";
                        moneyResult2 = 300;
                        happinessResult2 = 2; //en lugar de 3
                        break;
                    case 1:
                        answer2 = "Recibes un reembolso de impuestos.";
                        moneyResult2 = 200;
                        happinessResult2 = 1;
                        break;
                    case 2:
                        answer2 = "Recibes una multa de trafico por circular manipulando el teléfono movil";
                        moneyResult2 = -400;
                        happinessResult2 = -5;
                        break;
                    case 3:
                        answer2 = "Recibes una carta de tu abuela con un regalo sorpresa.";
                        moneyResult2 = 100;
                        happinessResult2 = 5;
                        break;

                }

                //answer2 = "Recibes un pequeño premio en un sorteo.";
                //moneyResult2 = 300;
                //happinessResult2 = 3; //en lugar de 2
                submitButton.interactable = true;
                break;
            case "JobOffer1":
                SetCardSprites(eventImages[7]);
                prompt = @"Una pizzería te ofrece trabajar como repartidor los viernes y sábados de manera continua." + 
                @"Esto significa menos tiempo para ocio, pero tendrás un ingreso regular. ¿Qué decides hacer?";
                answer1 = "Acepto el trabajo.";
                answer2 = "Rechazo el trabajo y aprovecho el tiempo libre para ocio con amigos.";
                answer3 = "Rechazo el trabajo y me quedo en casa estudiando o descansando.";
                moneyResult1 = 40; // Ganancia regular
                happinessResult1 = -1; // Impacto emocional leve por trabajo activo
                moneyResult2 = -15; // Coste de la salida
                happinessResult2 = 2; // Ocio con amigos
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = 2; // Estudio o descanso en casa
                // Impacto a largo plazo:
                // Opción 1: Genera ingresos regulares útiles para futuras casillas, posible bonificación si se compra un vehículo
                break;
            case "JobOffer2":
                SetCardSprites(eventImages[8]);
                prompt = @"Un local de comida rápida te ofrece trabajar en la caja los fines de semana de manera continua." + 
                @"Es un trabajo rutinario, pero bien remunerado. ¿Qué decides hacer?";
                answer1 = "Acepto el trabajo.";
                answer2 = "Rechazo el trabajo y salgo con amigos a un restaurante de hamburguesas.";
                answer3 = "Rechazo el trabajo y paso el tiempo en casa con una actividad tranquila.";
                moneyResult1 = 60; // Ganancia regular
                happinessResult1 = -2; // Impacto emocional por monotonía
                moneyResult2 = -25; // Coste de la cena
                happinessResult2 = 3; // Diversión con amigos
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = 2; // Relajación en casa
                break;
            case "JustHappened":
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = "No hay efecto en esta casilla.";
                answer2 = "Aceptar";
                foreach (var teamAnswers in teamAnswers)
                {
                    foreach (var toggle in teamAnswers.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                moneyResult2 =0; 
                happinessResult2 = 0; 
                submitButton.interactable = true;
                break;
            case "BuyObject":
                SetCardSprites(eventImages[10]);
                prompt = @"Has visto una bicicleta que te gusta mucho en una tienda. Tenerla te permitiría desplazarte de forma" +
                @"más rápida y saludable, pero también supone un gasto inicial. ¿Qué decides hacer?";
                answer1 = "Compro la bici nueva.";
                answer2 = "Busco una bici de segunda mano.";
                answer3 = "Decido no comprarla por ahora.";
                moneyResult1 = -300; // Coste inicial
                happinessResult1 = 4; // Satisfacción alta
                moneyResult2 = -100; // Coste inicial reducido
                happinessResult2 = 3; // Satisfacción moderada;
                moneyResult3 = 0; // Sin gasto inicial
                happinessResult3 = -1; // Decepción por no comprarla
                break;
            case "ElectricityBill":
                SetCardSprites(eventImages[11]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "Recibes la factura de la luz. Es hora de pagar.";
                answer2 = "Pagar factura";
                moneyResult2 = -100;
                happinessResult2 = -1;
                submitButton.interactable = true;
                break;
            case "BuyObject1":
                SetCardSprites(eventImages[12]);
                prompt = @"Ha salido un videojuego que llevas tiempo esperando." +
                @"Es algo caro, pero te daría horas de diversión con amigos o en casa." + 
                @"¿Qué decides hacer?";
                answer1 = "Compro el videojuego de lanzamiento.";
                answer2 = "Espero a que salga una oferta.";
                answer3 = "No lo compro.";
                moneyResult1 = -60; // Coste inicial completo
                happinessResult1 = 3; // Satisfacción alta
                moneyResult2 = -30; // Coste reducido
                happinessResult2 = 2; // Satisfacción moderada
                moneyResult3 = 0; // Sin gasto inicial
                happinessResult3 = -1; // Decepción por no comprarlo
                break;
            case "BuyObject2":
                SetCardSprites(eventImages[13]); ;
                prompt = @"Tu móvil actual funciona, pero ya no tiene la mejor batería ni el mejor rendimiento." +
                @"Ha salido un modelo nuevo que te encanta, pero es caro." +
                @"¿Qué decides hacer?";
                answer1 = "Compro el último modelo.";
                answer2 = "Opto por un modelo anterior más barato.";
                answer3 = "Sigo usando mi móvil antiguo.";
                moneyResult1 = -1000; // Coste elevado
                happinessResult1 = 4; // Satisfacción alta
                moneyResult2 = -500; // Coste medio
                happinessResult2 = 3; // Satisfacción moderada
                moneyResult3 = 0; // Sin gasto inicial
                happinessResult3 = -2; // Decepción por el móvil lento
                                       // futurePenalty3 = "Posible gasto de reparación de 100€ en una casilla futura.";
                break;
            case "SpecialSaleTile1":
                SetCardSprites(eventImages[14]);
                prompt = @"Es Cyber Monday y las tiendas online están llenas de descuentos en tecnología y gadgets."+ 
                @"Sientes la tentación de comprar algo que no necesitas urgentemente, pero sabes que podrías aprovechar las ofertas para algo útil." +
                @"¿Qué decides hacer?";
                answer1 = "Compro tecnología que realmente necesito.";
                answer2 = "Compro gadgets que me gustan, pero no necesito.";
                answer3 = "No compro nada.";
                moneyResult1 = -150; // Coste inicial
                happinessResult1 = 3; // Satisfacción alta por comprar algo útil
                moneyResult2 = -100; // Coste inicial menor
                happinessResult2 = 2; // Satisfacción moderada por la novedad
                moneyResult3 = 0; // Sin gasto inicial
                happinessResult3 = -1; // Frustración por resistir la tentación
                break;
            case "Courses":
                SetCardSprites(eventImages[15]);
                prompt = @"Se ofrece un curso práctico de finanzas personales. Aprenderías a gestionar tu dinero, ahorrar mejor y evitar deudas. 
                Es una inversión de tiempo y dinero, pero podría ser muy útil. ¿Qué decides hacer?";
                answer1 = "Hago el curso.";
                answer2 = "No hago el curso y ahorro el dinero.";
                answer3 = "No hago el curso y gasto el dinero en ocio.";
                moneyResult1 = -100; // Coste inicial
                happinessResult1 = 3; // Satisfacción alta
                                      // Impacto a largo plazo
                                      // futureBenefit1 = "+1 carita en decisiones de ahorro/gasto futuras y 10% de descuento en gastos futuros.";
                moneyResult2 = 0; // Sin coste inicial
                happinessResult2 = 1; // Satisfacción moderada
                                      // futureBenefit2 = "Sin bonificaciones económicas futuras.";
                moneyResult3 = -100; // Coste de ocio
                happinessResult3 = 2; // Diversión inmediata
                                      // futureBenefit3 = "Sin beneficios económicos futuros.";
                break;
            case "LuckyTile1":
                SetCardSprites(eventImages[16]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "¡Caja de comunidad! Ayudas a una organización benéfica.";
                answer2 = "Aceptar";
                happinessResult2 = 2;
                moneyResult2 = -50;
                submitButton.interactable = true;
                break;
            case "Courses1":
                SetCardSprites(eventImages[17]);
                prompt = @"Se ofrece un curso básico de ciberseguridad. Aprenderías a proteger tus datos y evitar problemas online. 
                Es interesante, pero supone una inversión. ¿Qué decides hacer?";
                answer1 = "Hago el curso.";
                answer2 = "No hago el curso y confío en mi conocimiento actual.";
                answer3 = "No hago el curso y gasto el dinero en gadgets.";
                moneyResult1 = -80; // Coste inicial
                happinessResult1 = 2; // Satisfacción moderada
                                      // Impacto a largo plazo
                                      // futureBenefit1 = "Evitas perder 50€ en casillas futuras relacionadas con problemas digitales.";
                moneyResult2 = 0; // Sin coste inicial
                happinessResult2 = 1; // Satisfacción moderada
                                      // futurePenalty2 = "Pierdes 50€ adicionales en casillas futuras relacionadas con hackeos.";
                moneyResult3 = -80; // Coste inicial de gadgets
                happinessResult3 = 2; // Satisfacción moderada
                                      // futurePenalty3 = "Sin ventajas en problemas tecnológicos futuros.";
                break;
            case "Courses2":
                SetCardSprites(eventImages[18]);
                prompt = @"Se ofrece un curso introductorio de economía. Aprenderías sobre cómo funciona el dinero, 
                el mercado y cómo tomar decisiones informadas. Puede ser una herramienta útil para tu futuro. ¿Qué decides hacer?";
                answer1 = "Hago el curso.";
                answer2 = "No hago el curso y prefiero aprender por mi cuenta.";
                answer3 = "No hago el curso y gasto el dinero en ocio.";
                moneyResult1 = -120; // Coste inicial
                happinessResult1 = 3; // Satisfacción alta
                                      // Impacto a largo plazo
                                      // futureBenefit1 = "+1 carita en decisiones relacionadas con inversión o ahorro.";
                moneyResult2 = 0; // Sin coste inicial
                happinessResult2 = 1; // Satisfacción moderada
                                      // futureBenefit2 = "Sin bonificaciones económicas futuras.";
                moneyResult3 = -120; // Coste de ocio
                happinessResult3 = 3; // Diversión inmediata
                                      // futurePenalty3 = "Sin beneficios económicos futuros.";
                break;
            case "FaultTile":
                SetCardSprites(eventImages[19]);
                isAcceptOnlyCase = true;    
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = "Tu coche sufre una avería. Necesitas repararlo.";
                answer1 = "Tengo bici, ya lo reparo más tarde";
                answer2 = "Aceptar";
                // Por cada jugador, verificar si tiene bici y ajustar sus consecuencias
                foreach (var teamAnswers in teamAnswers)
                {
                    foreach (var toggle in teamAnswers.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                foreach (int teamId in Enumerable.Range(0, GameManager.instance.playersList.Count))
                {
                    if (CheckPlayerDecision(teamId, "BuyObject", 1))  // Comprobamos si compró bici (respuesta 1)
                    {
                        // El jugador tiene bici, no paga la reparación
                        moneyResult1 = 0;
                        happinessResult1 = 0;
                    }
                    else
                    {
                        // El jugador no tiene bici, paga la reparación
                        moneyResult2 = -300;
                        happinessResult2 = -3;
                    }
                }
                submitButton.interactable = true;
                break;
            case "JobOffer3":
                SetCardSprites(eventImages[20]);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = @"Una plataforma de reparto te ofrece trabajar como repartidor en tu ciudad." +
                @"El trabajo es indefinido y flexible,pero implica largas horas en la calle y dependerás de tus propios medios de transporte." + "¿Qué decides hacer?";
                answer1 = "Acepto el trabajo.";
                answer2 = "Rechazo el trabajo y busco otra oportunidad.";
                moneyResult1 = 50; // Ganancia por cada 3 tiradas
                happinessResult1 = -1; // Pérdida de felicidad por trabajo agotador
                moneyResult2 = 0; // Sin coste
                happinessResult2 = 1; // Satisfacción por evitar presión
                break;
            case "MisteryTile2":
                SetCardSprites(eventImages[21]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                int na3 = UnityEngine.Random.Range(0, 4);
                switch(na3)
                {
                    case 0:
                        answer2 = "Recibes un reembolso de impuestos.";
                        moneyResult2 = 200;
                        happinessResult2 = 1;
                        break;
                    case 1:
                        answer2 = "Recibes una multa de tráfico por circular manipulando el teléfono móvil.";
                        moneyResult2 = -400;
                        happinessResult2 = -5;
                        break;
                    case 2:
                        answer2 = "Recibes una carta de tu abuela con un regalo sorpresa.";
                        moneyResult2 = 100;
                        happinessResult2 = 5;
                        break;
                    case 3:
                        answer2 = "Recibes un pequeño premio en un sorteo.";
                        moneyResult2 = 300;
                        happinessResult2 = 3; //en lugar de 2
                        break;
                }
                submitButton.interactable = true;
                prompt = "¡Suerte!";
                //answer2 = "Aceptar beca";
                //moneyResult2 = 600;
                //happinessResult2 = 4;
                break;
            case "JobOffer4":
                SetCardSprites(eventImages[22]);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = @"Una agencia de publicidad online busca modelos para una nueva campaña." +
                @"Ofrecen un pago inicial generoso y solicitan tus datos personales para el proceso de selección." +
                @"¿Qué decides hacer?";
                answer1 = "Envías los datos y solicitas el puesto.";
                answer2 = "Decides no enviar los datos porque no te fías.";
                moneyResult1 = 500; // Supuesto pago inicial
                happinessResult1 = -1; // Ansiedad por el proceso
                moneyResult2 = 0; // Sin coste
                happinessResult2 = 1; // Satisfacción por no compartir datos
                break;
            case "JobOffer5":
                SetCardSprites(eventImages[23]);
                thirdAnswer.SetActive(false);  
                thirdAnswerBox.SetActive(false);
                prompt = @"El supermercado de tu barrio necesita ayuda para mejorar su presencia online." + 
                @"Te ofrecen un trabajo puntual como Community Manager para poner a punto su web y redes sociales." + "¿Qué decides hacer?";
                answer1 = "Acepto el trabajo.";
                answer2 = "Rechazo el trabajo para descansar.";
                moneyResult1 = 150; // Ganancia puntual
                happinessResult1 = -1; // Pérdida de felicidad por presión del trabajo
                moneyResult2 = 0; // Sin coste
                happinessResult2 = 2; // Satisfacción por descanso
                break;
            case "SpecialSaleTile2":
                SetCardSprites(eventImages[24]);
                prompt = "¡Es Prime Day! Las ofertas están por todas partes, ¿qué vas a hacer?";
                answer1 = "Comprar gadgets tecnológicos";
                answer2 = "Aprovechar para renovar mi armario";
                answer3 = "No gastaré en nada";
                moneyResult1 = -400;
                happinessResult1 = 3;
                moneyResult2 = -200;
                happinessResult2 = 2;
                moneyResult3 = 0;
                happinessResult3 = 0;
                break;
            case "Travels":
                SetCardSprites(eventImages[25]);
                prompt = @"Un grupo de amigos te ha invitado a pasar un fin de semana en la playa." + 
                @"Será un viaje relajante y divertido, pero también supone algunos gastos." + 
                "¿Qué decides hacer?";
                answer1 = "Voy y disfruto al máximo.";
                answer2 = "Voy, pero controlo los gastos.";
                answer3 = "No voy para ahorrar dinero.";
                moneyResult1 = -150; // Coste elevado
                happinessResult1 = 4; // Alta satisfacción
                moneyResult2 = -80; // Coste moderado
                happinessResult2 = 3; // Satisfacción moderada
                moneyResult3 = 0; // Sin gasto inicial
                happinessResult3 = -2; // Decepción por no ir
                break;
            case "Travels1":
                SetCardSprites(eventImages[26]);
                prompt = @"Te proponen un viaje a un camping en la montaña. Será una experiencia más económica, en contacto con la naturaleza 
                y alejado de las comodidades. ¿Qué decides hacer?";
                answer1 = "Voy y disfruto la experiencia al máximo.";
                answer2 = "Voy, pero hago lo justo para ahorrar.";
                answer3 = "No voy y prefiero quedarme en casa.";
                moneyResult1 = -50; // Coste bajo
                happinessResult1 = 3; // Alta satisfacción
                                      // Coste adicional de 20€ si tienes mascota.";
                moneyResult2 = -30; // Coste mínimo
                happinessResult2 = 2; // Moderada satisfacción
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = -1; // Decepción leve
                break;
            case "WaterBill":
                SetCardSprites(eventImages[27]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                submitButton.interactable = true;
                prompt = "Recibes la factura del agua. Es hora de pagar.";
                answer2 = "Pagar factura";
                moneyResult2 = -50;
                happinessResult2 = -1;
                break;
            case "Travels2":
                SetCardSprites(eventImages[28]); ;
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = @"Se presenta la oportunidad de hacer el viaje de tus sueños: una vuelta al mundo." + 
                @"Es una experiencia única, pero también la decisión más cara y arriesgada." + "¿Qué decides hacer?";
                answer1 = "Voy y vivo la aventura de mi vida.";
                answer2 = "Ahorro para hacer este viaje en el futuro.";
                answer3 = "Hago un viaje más pequeño y ahorro el resto.";
                moneyResult1 = -3000; // Coste elevado
                happinessResult1 = 10; // Máxima satisfacción
                                       // Impacto a largo plazo
                                       // futurePenalty1 = "Coste adicional de 100€ si tienes mascota. Posible falta de recursos en futuras casillas.";
                moneyResult2 = 0; // Sin gasto inicial
                happinessResult2 = 1; // Satisfacción moderada por planear
                moneyResult3 = -800; // Coste medio
                happinessResult3 = 6; // Alta satisfacción
                break;
            case "CyberAttack":
                isAcceptOnlyCase = true;
                SetCardSprites(eventImages[29]);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = "Has sufrido un ciberataque. Pierdes acceso a tus cuentas.";
                answer1 = "Ese curso de ciberseguridad ha venido de perlas";
                answer2 = "Aceptar";
                foreach (var teamAnswers in teamAnswers)
                {
                    foreach (var toggle in teamAnswers.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                // Por cada jugador, verificar si tiene el curso y ajustar sus consecuencias
                foreach (int teamId in Enumerable.Range(0, GameManager.instance.playersList.Count))
                {

                    Player player = GameManager.instance.playersList[teamId];
                    if (cybersecurityCoursePlayers.Contains(teamId))
                    {
                        // El jugador tiene el curso de ciberseguridad, no pierde dinero ni felicidad
                        // No se realiza ningún cambio
                        player.Money += 0;
                        player.Happiness += 0;
                    }
                    else
                    {
                        // El jugador no tiene el curso, pierde dinero y felicidad
                        player.Money -= 200;
                        player.Happiness -= 3;
                    }

                    //if (CheckPlayerDecision(teamId, "Courses1", 1))  // Comprobamos si tiene el curso de ciberseguridad (respuesta 1)
                    //{
                    //    // El jugador tiene el curso de ciberseguridad por lo que pierde la mitad del dinero
                    //    moneyResult1 = -50;
                    //    happinessResult1 = -1;
                    //}
                    //else
                    //{
                    //    // El jugador no tiene el curso, pierde 200
                    //    moneyResult2 = -200;
                    //    happinessResult2 = -3;
                    //}
                }
                submitButton.interactable = true;
                break;
            case "Ruins": 
                SetCardSprites(eventImages[30]);
                isAcceptOnlyCase = true;
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = @"Has perdido dinero de forma inesperada." + 
                @"Tal vez fue un error de cálculo en tus cuentas, una multa o un gasto que olvidaste prever." + 
                @"Esto afecta tu felicidad y tus finanzas.";
                answer1 = "Has hecho un curso de finanzas, pierdes la mitad";
                answer2 = "Toca pagar al completo";
                foreach (var teamAnswers in teamAnswers)
                {
                    foreach (var toggle in teamAnswers.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                foreach (int teamId in Enumerable.Range(0, GameManager.instance.playersList.Count))
                {
                    if (CheckPlayerDecision(teamId, "Courses", 1))  // Comprobamos si tiene el curso de finanzas (respuesta 1)
                    {
                        // El jugador tiene el curso de finanzas por lo que pierde la mitad del dinero
                        moneyResult1 = -50;
                        happinessResult1 = -1;
                    }
                    else
                    {
                        // El jugador no tiene el curso, pierde 100
                        moneyResult2 = -100;
                        happinessResult2 = -2;
                    }
                }
                submitButton.interactable = true;
                break;
            case "Ruins1":
                SetCardSprites(eventImages[31]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = @"Has sido víctima de un robo. Aunque nadie resultó herido, te han sustraído algunas de tus pertenencias, y eso afecta a tu felicidad.";
                answer2 = "Aceptar";
                moneyResult2 = -600;
                happinessResult2 = -4;
                submitButton.interactable = true;
                break;
            case "LuckyTile2":
                SetCardSprites(eventImages[32]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                prompt = "¡Caja de comunidad! Encuentras dinero perdido en la calle.";
                answer2 = "Aceptar";
                moneyResult2 = 100; 
                happinessResult2 = 1;
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                submitButton.interactable = true;
                break;
            case "Ruins2":
                SetCardSprites(eventImages[33]);
                prompt = "Te enfrentas a una ruina económica. Malas decisiones financieras, inversiones fallidas o grandes deudas han llevado tus cuentas al límite.";

                // Mantener los tres paneles visibles
                firstAnswer.SetActive(true);
                secondAnswer.SetActive(true);
                thirdAnswer.SetActive(true);
                firstAnswerBox.SetActive(true);
                secondAnswerBox.SetActive(true);
                thirdAnswerBox.SetActive(true);

                // Activar los paneles de respuesta
                teamAnswers[0].answerPanel.SetActive(true);
                teamAnswers[1].answerPanel.SetActive(true);
                teamAnswers[2].answerPanel.SetActive(true);

                // Desactivar todos los toggles
                foreach (var teamAnswer in teamAnswers)
                {
                    foreach (var toggle in teamAnswer.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                //string coursesMessage = "";
                bool anyEconomyCourse = false;
                bool anyFinanceCourse = false;
                bool anyNoCourse = false;

                // Verificar qué tipos de jugadores tenemos
                foreach (int teamId in Enumerable.Range(0, GameManager.instance.playersList.Count))
                {
                    bool hasEconomyCourse = CheckPlayerDecision(teamId, "Courses2", 1);
                    bool hasFinanceCourse = CheckPlayerDecision(teamId, "Courses", 1);

                    if (hasEconomyCourse)
                    {
                        anyEconomyCourse = true;
                        moneyResult1 = -500;
                        happinessResult1 = -3;
                    }
                    if (hasFinanceCourse)
                    {
                        anyFinanceCourse = true;
                        moneyResult2 = -1000;
                        happinessResult2 = -4;
                    }
                    if (!hasEconomyCourse && !hasFinanceCourse)
                    {
                        anyNoCourse = true;
                        moneyResult3 = -2000;
                        happinessResult3 = -5;
                    }
                }
                if (anyEconomyCourse)
                {
                    answer1 = "Jugadores con curso de economía: Pierden 500€ y 3 de felicidad";
                }
                else
                {
                    answer1 = "Ningún jugador tiene curso de economía";
                    teamAnswers[0].answerPanel.SetActive(false);
                }

                if (anyFinanceCourse)
                {
                    answer2 = "Jugadores con curso de finanzas: Pierden 1000€ y 4 de felicidad";
                }
                else
                {
                    answer2 = "Ningún jugador tiene curso de finanzas";
                    teamAnswers[1].answerPanel.SetActive(false);
                }

                if (anyNoCourse)
                {
                    answer3 = "Jugadores sin cursos: Pierden 2000€ y 5 de felicidad";
                }
                else
                {
                    answer3 = "Todos los jugadores tienen algún curso";
                    teamAnswers[2].answerPanel.SetActive(false);
                }

                submitButton.interactable = true;
                break;
            case "SpecialSaleTile3":
                SetCardSprites(eventImages[34]);
                prompt = @"¡Es el Día sin IVA! Las tiendas están ofreciendo grandes descuentos, pero las colas son enormes " +
                @"y puede que los productos se agoten rápido. Es una oportunidad para ahorrar, pero requiere tiempo y paciencia." +
                @"¿Qué decides hacer?";
                answer1 = "Madrugar y hacer cola para comprar todo lo que necesito.";
                answer2 = "Comprar solo un artículo específico que tenía pensado.";
                answer3 = "No participar en las ofertas para evitar las aglomeraciones.";
                moneyResult1 = -500;  // Gasto grande pero con ahorro significativo
                happinessResult1 = 2;  // Felicidad por los ahorros pero cansancio por las colas
                moneyResult2 = -200;  // Gasto moderado con ahorro en un solo artículo
                happinessResult2 = 1;  // Satisfacción moderada
                moneyResult3 = 0;     // Sin gasto
                happinessResult3 = 0; // Sin impacto en la felicidad
                break;
            case "MisteryTile3":
                SetCardSprites(eventImages[35]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                int na4 = UnityEngine.Random.Range(0, 4);
                switch (na4)
                {
                    case 0:
                        answer2 = "Tus familiares te han enviado dinero por tu cumpleaños.";
                        moneyResult2 = 200;
                        happinessResult2 = 2;
                        break;
                    case 1:
                        answer2 = "Pierdes un billete de 50 que tenias el bolsillo del pantalon";
                        moneyResult2 = -50;
                        happinessResult2 = -4;
                        break;
                    case 2:
                        answer2 = "Recibes un premio en la feria de navidad";
                        moneyResult2 = 100;
                        happinessResult2 = 5;
                        break;
                    case 3:
                        answer2 = "recibes una beca que solicitaste por tus estudios";
                        moneyResult2 = 300;
                        happinessResult2 = 3; //en lugar de 2
                        break;
                }
                submitButton.interactable = true;
                prompt = "¡Suerte! Tus familiares te han enviado dinero por tu cumpleaños.";
                //answer2 = "Aceptar regalo";
                //moneyResult2 = 250;
                //happinessResult2 = 3;
                break;
            case "Rise":
                SetCardSprites(eventImages[36]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "Encuentras 100€ inesperadamente.";
                moneyResult2 = 100;
                happinessResult2 = 2;
                submitButton.interactable = true;   
                break;
            case "TaxTile":
                SetCardSprites(eventImages[37]);
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "Pagas un impuesto de lujo por bienes y servicios exclusivos.";
                answer2 = "Aceptar";
                moneyResult2 = -200;
                happinessResult2 = -2;
                submitButton.interactable = true;
                break;
            case "Rise1":
                SetCardSprites(eventImages[38]); 
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                // Desactivar paneles no necesarios
                teamAnswers[0].answerPanel.SetActive(false);
                teamAnswers[2].answerPanel.SetActive(false);
                // Activar solo panel central sin toggles
                teamAnswers[1].answerPanel.SetActive(true);
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                prompt = "Ganas un premio gordo de lotería de 5000€."; 
                answer2 = "Aceptar";
                happinessResult2 = 5000;
                moneyResult2 = 5;
                submitButton.interactable = true;   
                break;
            case "StartTile":
                SetCardSprites(eventImages[39]); ;
                break;

        }
        promptObject.text = prompt;
        answerObject1.text = answer1;
        answerObject2.text = answer2;
        answerObject3.text = answer3;
        UpdateEventUI();
        eventCard.SetActive(true);
        GameManager.instance.MostrarTarjetasActivas();
        cardBackIsActive = false;
    }

    private void SetupAcceptOnlyCase(int imageIndex, string promptText)
    {
        SetCardSprites(eventImages[imageIndex]);

        // Desactivar paneles innecesarios
        teamAnswers[0].answerPanel.SetActive(false);
        teamAnswers[2].answerPanel.SetActive(false);
        firstAnswer.SetActive(false);
        firstAnswerBox.SetActive(false);
        thirdAnswer.SetActive(false);
        thirdAnswerBox.SetActive(false);

        // Configurar panel de Aceptar
        teamAnswers[1].answerPanel.SetActive(true);
        foreach (var toggle in teamAnswers[1].teamToggles)
        {
            toggle.gameObject.SetActive(false);
        }

        prompt = promptText;
        answer2 = "Aceptar";
        submitButton.interactable = true;
    }

    IEnumerator DeactivateCardAfterDelay(float delay)
    {

        yield return new WaitForSeconds(0.2f);

        float fadeTime = 0.2f;
        float elapsedTime = 0.1f;
        CanvasGroup cardCanvasGroup = eventCard.GetComponent<CanvasGroup>();

        if (cardCanvasGroup == null)
        {
            cardCanvasGroup = eventCard.AddComponent<CanvasGroup>();
        }

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = elapsedTime / fadeTime;
            cardCanvasGroup.alpha = 1 - normalizedTime;
            yield return null;
        }

        eventCard.SetActive(false);
        cardCanvasGroup.alpha = 1f;
        ResetCard();

        diceGravity.isThrowing = false;
        GameManager.instance.diceThrown = false;
        if (GameManager.instance.pawnCamera != null && GameManager.instance.mainCamera != null)
        {
            GameManager.instance.pawnCamera.gameObject.SetActive(false);
            GameManager.instance.mainCamera.gameObject.SetActive(true);
        }
        GameManager.instance.EndTurn();
    }

    public void ResetCard()
    {
        frontCard.SetActive(true);
        backCard.SetActive(false);
        cardBackIsActive = false;
        isFlipping = false;
    }
}