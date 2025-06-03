using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting.FullSerializer;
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

    // Listas para guardar las opciones que se desactivan en los eventos random

    public List<int> cardsOffComBox = new List<int>();
    public List<int> cardsOffLuck = new List<int>();
    public List<int> cardsOffBuyPet = new List<int>();
    public List<int> cardsOffBuyObject = new List<int>();
    public List<int> cardsOffJobOffer4 = new List<int>();
    public List<int> cardsOffJobOffer5 = new List<int>();
    public List<int> cardsOffTravels2 = new List<int>();
    public List<int> cardsOffRuins1 = new List<int>();
    public List<int> cardsOffTravels1 = new List<int>();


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
                bool playerHasJob = player.HasRegularJob();

                if (teamAnswer.teamToggles[teamId] != null)
                {
                    //teamAnswer.teamToggles[i].gameObject.SetActive(!playerHasLost);

                    bool toggleShouldBeActive = !playerHasLost;

                    // Si es una casilla de trabajo continuo, y el jugador ya tiene uno, no dejarle elegir
                    if ((currentCase == "JobOffer1" || currentCase == "JobOffer2") && playerHasJob)
                    {
                        // Solo desactivamos si ya tiene trabajo EN LA MISMA casilla
                        if (player.jobSource == currentCase)
                        {
                            //toggleShouldBeActive = false;
                            teamAnswer.teamToggles[teamId].interactable = false;
                        }
                    }

                    teamAnswer.teamToggles[teamId].gameObject.SetActive(toggleShouldBeActive);


                    // Si es una casilla de trabajo continuo, y el jugador ya tiene uno, no dejarle elegir
                    if ((currentCase == "JobOffer1" || currentCase == "JobOffer2") && playerHasJob)
                    {
                        if (player.jobSource == currentCase)
                        {
                            //toggleShouldBeActive = false; // misma casilla, no puede cambiar
                            teamAnswer.teamToggles[teamId].interactable = false;
                        }
                    }

                    else if (currentCase == "Courses1")
                    {
                        if (CheckPlayerDecision(teamId, "Courses1", 1))
                        {
                            // Si ya eligió la opción 1, dejar el toggle seleccionado y deshabilitarlo, pero permitir seleccionar otros
                            teamAnswer.teamToggles[teamId].isOn = false;
                            teamAnswer.teamToggles[teamId].interactable = false;
                        }
                        else
                        {
                            teamAnswer.teamToggles[teamId].interactable = true;
                        }
                    }

                    else if (currentCase == "Courses2")
                    {
                        if (CheckPlayerDecision(teamId, "Courses2", 1))
                        {
                            teamAnswer.teamToggles[teamId].isOn = false;
                            teamAnswer.teamToggles[teamId].interactable = false;
                        }
                        else
                        {
                            teamAnswer.teamToggles[teamId].interactable = true;
                        }
                    }

                    else if (currentCase == "BuyPet1")
                    {
                        // Si el jugador ya eligió la opción 1 o 2, desactiva todos sus toggles en BuyPet1
                        if (CheckPlayerDecision(teamId, "BuyPet1", 1))
                        {
                            teamAnswer.teamToggles[teamId].isOn = false;
                            teamAnswer.teamToggles[teamId].interactable = false;
                            
                        }
                        else if (CheckPlayerDecision(teamId, "BuyPet1", 2))
                        {
                            teamAnswer.teamToggles[teamId].isOn = false;
                            teamAnswer.teamToggles[teamId].interactable = false;
                            
                        }

                        else
                        {
                            teamAnswer.teamToggles[teamId].interactable = true;
                        }
                    }
                    else if (currentCase == "Travels")
                    {
                        // Si el jugador ya eligió la opción 1, desactiva todos sus toggles en Travels
                        if (CheckPlayerDecision(teamId, "Travels", 1))
                        {
                            teamAnswer.teamToggles[teamId].isOn = false;
                            teamAnswer.teamToggles[teamId].interactable = false;
                        }
                        else
                        {
                            teamAnswer.teamToggles[teamId].interactable = true;
                        }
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

                /*teamAnswer.teamToggles[teamId].gameObject.SetActive(!playerHasLost);
                teamAnswer.teamToggles[teamId].interactable = !playerHasLost;*/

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
            Player player = GameManager.instance.playersList[i];

            if (!player.HasLost())
            {
                // en casillas de trabajo continuo los que ya tienen trabajo no pueden elegir
                if ((currentCase == "JobOffer1" || currentCase == "JobOffer2") && player.HasRegularJob())
                {
                    continue; // ignoramos este jugador
                }

                activePlayers.Add(i); // solo deben elegir los que si están activos
            }
        }


        // Verificar si todos los jugadores activos han seleccionado
        bool allActivePlayersSelected = true;

        // si todos tienen trabajo, se puede continuar igualmente
        if ((currentCase == "JobOffer1" || currentCase == "JobOffer2") && activePlayers.Count == 0)
        {
            submitButton.interactable = true;
            return;
        }

        foreach (int activePlayerId in activePlayers)
        {
            // Si estamos en BuyPet1 y el jugador ya eligió bici, lo consideramos como "ya ha elegido"
            if (currentCase == "BuyPet1" && CheckPlayerDecision(activePlayerId, "BuyPet1", 1, 2))
            {
                continue;
            }
            // si estams en Courses1 y el jugador ya eligió curso de ciberseguridad, lo consideramos como "ya ha elegido"
            else if (currentCase == "Courses1" && CheckPlayerDecision(activePlayerId, "Courses1", 1))
            {
                continue;
            }
            // y si estamos en Courses2 y el jugador ya eligió contratar es seguro, lo consideramos como "ya ha elegido"
            else if (currentCase == "Courses2" && CheckPlayerDecision(activePlayerId, "Courses2", 1))
            {
                continue;
            }
            //si estamos en Travels y el jugador ya eligió curso de finanzas, lo consideramos como "ya ha elegido"
            else if (currentCase == "Travels" && CheckPlayerDecision(activePlayerId, "Travels", 1))
            {
                continue;
            }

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
            foreach (int teamId in Enumerable.Range(0, GameManager.instance.playersList.Count))
            {
                Player player = GameManager.instance.playersList[teamId];

                if (player != null && !player.HasLost())
                {
                    if (currentCase == "CyberAttack")
                    {
                        if (CheckPlayerDecision(teamId, "Courses1", 1) )
                        {
                            player.Money += moneyResult1;
                            player.Happiness += happinessResult1;
                        }
                        else
                        {
                            player.Money += moneyResult2;
                            player.Happiness += happinessResult2;
                        }
                    }
                    else if(currentCase == "FaultTile")
                    {
                        if (CheckPlayerDecision(teamId, "BuyPet1", 1,2))
                        {
                            player.Money += moneyResult1;
                            player.Happiness += happinessResult1;
                        }
                        else
                        {
                            player.Money += moneyResult2;
                            player.Happiness += happinessResult2;
                        }
                    }
                    else if ( currentCase == "Ruins")
                    {
                        if (CheckPlayerDecision(teamId, "Courses2", 1))
                        {
                            player.Money += moneyResult1;
                            player.Happiness += happinessResult1;
                        }
                        else
                        {
                            player.Money += moneyResult2;
                            player.Happiness += happinessResult2;
                        }
                    }
                    else if (currentCase == "Ruins2")
                    {
                        if (CheckPlayerDecision(teamId, "Travels", 1))
                        {
                            player.Money += moneyResult1;
                            player.Happiness += happinessResult1;
                        }
                        else
                        {
                            player.Money += moneyResult2;
                            player.Happiness += happinessResult2;
                        }
                    }

                    else
                    {
                        player.Money += moneyResult2;
                        player.Happiness += happinessResult2;
                    }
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

                        

                        switch (answerId)
                        {
                            case 0:
                                if (currentCase != "JobOffer1" && currentCase != "JobOffer2")
                                {
                                    player.Money += moneyResult1;
                                }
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

                        // se activa icono de bici si acepta

                        if (currentCase == "BuyPet1" && (answerId == 0 || answerId == 1))
                        {
                            if (player.iconBici != null)
                                player.iconBici.color = Color.white;
                        }

                        // se activa icono de curso de ciberseguridad

                        if (currentCase == "Courses1" && answerId == 0)
                        {
                            if (player.iconCiber != null)
                                player.iconCiber.color = Color.white;
                        }

                        // se activa icono de seguro si acepta

                        if (currentCase == "Courses2" && answerId == 0)
                        {
                            if (player.iconSeguro != null)
                                player.iconSeguro.color = Color.white;
                        }

                        // se activa icono de curso de finanzas si acepta

                        if (currentCase == "Travels" && answerId == 0)
                        {
                            if (player.iconFinan != null)
                                player.iconFinan.color = Color.white;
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

            // LÓGICA DE COBROS 

            if (player != null && !player.HasLost())
            {
                if (teamAnswers[0].teamToggles.Contains(teamSelection.Value))
                {
                    // Si acepta el trabajo (primera respuesta)
                    if (currentCase == "JobOffer1")
                    {
                        bool isFirstJob = !player.HasRegularJob();
                        bool isJobSwitch = player.HasRegularJob() && player.jobSource == "JobOffer2";

                        if (isFirstJob || isJobSwitch)
                        {
                            player.SetRegularJobBonus(400, "JobOffer1");

                            if (isFirstJob)
                            {
                                player.ReceiveInitialHalfJobPayment();
                            }

                            if (player.iconTrabajo != null)
                                player.iconTrabajo.color = Color.white;
                        }
                    }

                    if (currentCase == "JobOffer2")
                    {
                        bool isFirstJob = !player.HasRegularJob();
                        bool isJobSwitch = player.HasRegularJob() && player.jobSource == "JobOffer1";

                        if (isFirstJob || isJobSwitch)
                        {
                            player.SetRegularJobBonus(600, "JobOffer2");

                            if (isFirstJob)
                            {
                                player.ReceiveInitialHalfJobPayment();
                            }

                            if (player.iconTrabajo != null)
                                player.iconTrabajo.color = Color.white;
                        }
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
                                happinessResult2 = -3;
                                cardsOffComBox.Add(na);
                                break;
                            case 1:
                                answer2 = "Colaboras con un proyecto de CajaSol en defensa de los delfines";
                                moneyResult2 = -300;
                                happinessResult2 = 2;
                                cardsOffComBox.Add(na);
                                break;
                            case 2:
                                answer2 = "Colaboras con tu vecino y le compras 2 papeletas para su viaje de fin de curso";
                                moneyResult2 = -20;
                                happinessResult2 = 1;
                                cardsOffComBox.Add(na);
                                break;
                            case 3:
                                answer2 = "Tras las lluvias torrenciales en tu ciudad decides ayudar a los afectados.";
                                moneyResult2 = -100;
                                happinessResult2 = 2;
                                cardsOffComBox.Add(na);
                                break;
                            case 4:
                                answer2 = "Reparaciones urgentes de la tubería general en tu comunidad.";
                                moneyResult2 = -150;
                                happinessResult2 = -2;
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
                                moneyResult2 = -300;
                                happinessResult2 = -3;
                                cardsOffComBox.Add(na);
                                break;
                            case 8:
                                answer2 = "Has perdido tu pasaporte y necesitas uno nuevo";
                                moneyResult2 = -100;
                                happinessResult2 = -2;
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
                            moneyResult2 = -300;
                            happinessResult2 = -4;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 3:
                            answer2 = "Recibes una carta de tu abuela con un regalo sorpresa.";
                            moneyResult2 = 200;
                            happinessResult2 = 3;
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
                            happinessResult2 = -1;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 7:
                            answer2 = "¡Qué cabeza! Debes pagar una sanción por un error al declarar tus impuestos";
                            moneyResult2 = -250;
                            happinessResult2 = -3;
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
                            moneyResult2 = -400;
                            happinessResult2 = -4;
                            cardsOffLuck.Add(naLuck);
                            break;
                        case 10:
                            answer2 = "¡Qué suerte! Ganas un bonus por el trabajo bien hecho.";
                            moneyResult2 = 200;
                            happinessResult2 = 3;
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
                moneyResult2 = 0;
                happinessResult2 = 0;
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

                if (cardsOffBuyPet.Count >= 4)
                {
                    cardsOffBuyPet.Clear();
                }

                int variant;
                do
                {
                    variant = UnityEngine.Random.Range(0, 4);
                } while (cardsOffBuyPet.Contains(variant));

                cardsOffBuyPet.Add(variant);

                switch (variant)
                {
                    case 0:
                        prompt = @"Pasas por la librería del barrio y ves un pack de Harry Potter. " +
                        "Te encanta la saga..." + "¿Qué decides hacer?";
                        answer1 = "Compro un pack del 1 y el 2, está de oferta";
                        answer2 = "Compro solo el 1";
                        answer3 = "No necesito ningún libro";
                        moneyResult1 = -50;
                        happinessResult1 = 2;
                        moneyResult2 = -30;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;
                    case 1:
                        prompt = @"Sale un nuevo libro de tu saga favorita, pero a un precio un tanto elevado. " +
                        "¿Qué haces?";
                        answer1 = "Obviamente me lo compro";
                        answer2 = "Ese no, pero me compro otro más barato";
                        answer3 = "No, no puedo permitírmelo";
                        moneyResult1 = -55; 
                        happinessResult1 = 2;
                        moneyResult2 = -25; 
                        happinessResult2 = 1;
                        moneyResult3 = 0; 
                        happinessResult3 = -1;
                        break;
                    case 2:
                        prompt = @"A mi padre le encantaría este libro familiar por su cumpleaños, pero esta muy deteriorado... " +
                        "¡Podría restaurarlo, le haría mucha ilusión!";
                        answer1 = "Lo llevo a restaurar";
                        answer2 = "Se lo regalo con una colonia, pero que lo restaure mi padre";
                        answer3 = "Mejor lo dejo para otro día...";
                        moneyResult1 = -60; 
                        happinessResult1 = 2;
                        moneyResult2 = -30; 
                        happinessResult2 = 1;
                        moneyResult3 = 0; 
                        happinessResult3 = -1;
                        break;
                    case 3:
                        prompt = @"Descubres una tienda retro con figuras de tus libros favoritos. " +
                        "¿Qué haces?";
                        answer1 = "Compro varias figuras raras";
                        answer2 = "Compro una figura pequeña";
                        answer3 = "Solo miro, no compro";
                        moneyResult1 = -55; 
                        happinessResult1 = 2;
                        moneyResult2 = -30; 
                        happinessResult2 = 1;
                        moneyResult3 = 0; 
                        happinessResult3 = 0;
                        break;
                }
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
                        happinessResult2 = -3;
                        break;
                    case 1:
                        answer2 = "Colaboras con un proyecto de CajaSol en defensa de los delfines";
                        moneyResult2 = -300;
                        happinessResult2 = 2;
                        break;
                    case 2:
                        answer2 = "Colaboras con tu vecino y le compras 2 papeletas para su viaje de fin de curso";
                        moneyResult2 = -20;
                        happinessResult2 = 1;
                        break;
                    case 3:
                        answer2 = "Tras las lluvias torrenciales en tu ciudad decides ayudar a los afectados.";
                        moneyResult2 = -100;
                        happinessResult2 = 2;
                        break;

                }
                //answer2 = "Recibes un reembolso de impuestos.";
                //moneyResult2 = 200;
                //happinessResult2 = 1;
                submitButton.interactable = true;
                break;
            case "BuyPet1":
                SetCardSprites(eventImages[2]);
                prompt = @"Tus amigos te invitan a una ruta en bici, pero la tuya sigue estropeada." +
                @"Tienes la posibildiad de comprar otra e ir a la ruta..."+
                @"¿Qué decides hacer?";
                answer1 = "Me compro la mejor con batería, la Speed X4 Fire";
                answer2 = "Con una normal me vale";
                answer3 = "No compro bici y no voy a la ruta";
                moneyResult1 = -250; 
                happinessResult1 = 4;
                moneyResult2 = -110;
                happinessResult2 = 2; 
                moneyResult3 = 0; 
                happinessResult3 = -3; 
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
                prompt = "Recibes un premio de 100€ por un concurso.";
                answer2 = "Aceptar";
                moneyResult2 = 100;
                happinessResult2 = 2; 
                submitButton.interactable = true;
                break;
            case "SpecialSaleTile":
                SetCardSprites(eventImages[4]); ;
                prompt = @"¡La rueda de tu coche acaba de pinchar!" + 
                @"Que bien hubiese venido esa bici con batería..." + 
                @"¿Qué decides hacer?";
                answer1 = "Toca llamar a la grúa y cambiar la rueda";
                answer2 = "La cambio por mi cuenta";
                answer3 = "No cambio la rueda";
                moneyResult1 = -175; 
                happinessResult1 = -3;
                                     
                moneyResult2 = -100;
                happinessResult2 = -4; 
                moneyResult3 = 0; 
                happinessResult3 = -5;
                break;
            case "JobOffer":
                SetCardSprites(eventImages[5]); ;
                prompt = @"Te han ofrecido un trabajo de una noche como ayudante de cocina en un restaurante italiano." + 
                @"Es una oportunidad puntual para ganar algo de dinero, pero perderás tiempo de ocio. ¿Qué decides hacer?";
                answer1 = "Acepto el trabajo.";
                answer2 = "Rechazo el trabajo y salgo con mis amigos a cenar.";
                answer3 = "Rechazo el trabajo y me quedo en casa relajándome.";
                moneyResult1 = 200; // Ganancia puntual
                happinessResult1 = -3; // Noche ocupada y algo de estrés
                moneyResult2 = -50; // Coste de la cena
                happinessResult2 = 1; // Diversión con amigos
                moneyResult3 = 0; // Sin coste inicial
                happinessResult3 = 0; // Relajación en casa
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
                        moneyResult2 = 150;
                        happinessResult2 = 1;
                        break;
                    case 1:
                        answer2 = "Recibes un reembolso de impuestos.";
                        moneyResult2 = 200;
                        happinessResult2 = 2;
                        break;
                    case 2:
                        answer2 = "Recibes una multa de trafico por circular manipulando el teléfono movil";
                        moneyResult2 = -300;
                        happinessResult2 = -4;
                        break;
                    case 3:
                        answer2 = "Recibes una carta de tu abuela con un regalo sorpresa.";
                        moneyResult2 = 200;
                        happinessResult2 = 3;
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
                @"Esto significa menos tiempo para ocio, pero tendrás un ingreso regular al dar la vuelta al tablero. ¿Qué decides hacer?";
                answer1 = "Acepto el trabajo y cobro el 50% ahora. Si tienes trabajo no cobrarás.";
                answer2 = "Rechazo el trabajo y aprovecho el tiempo libre para ocio con amigos.";
                answer3 = "Rechazo el trabajo y me quedo en casa estudiando o descansando.";
                moneyResult1 = 400; 
                happinessResult1 = -3; 
                moneyResult2 = -55;
                happinessResult2 = 3; 
                moneyResult3 = 0; 
                happinessResult3 = 0; 
                break;
            case "JobOffer2":
                SetCardSprites(eventImages[8]);
                prompt = @"Un local de comida rápida te ofrece trabajar en la caja los fines de semana de manera continua." + 
                @"Es un trabajo rutinario, pero bien remunerado. Cobrarás al dar la vuelta al tablero. ¿Qué decides hacer?";
                answer1 = "Acepto el trabajo y cobro el 50% ahora. Si tienes trabajo no cobrarás.";
                answer2 = "Rechazo el trabajo y salgo con amigos a un restaurante de hamburguesas.";
                answer3 = "Rechazo el trabajo y paso el tiempo en casa con una actividad tranquila.";
                moneyResult1 = 600; 
                happinessResult1 = -4; 
                moneyResult2 = -60;
                happinessResult2 = 0; 
                moneyResult3 = 0; 
                happinessResult3 = 0;
                break;
            case "JustHappened":
                isAcceptOnlyCase = true;
                firstAnswer.SetActive(false);
                firstAnswerBox.SetActive(false);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = "No hay efecto en esta casilla.";
                answer2 = "Aceptar";
                moneyResult2 = 0;
                happinessResult2 = 0;
                foreach (var teamAnswers in teamAnswers)
                {
                    foreach (var toggle in teamAnswers.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                submitButton.interactable = true;
                break;
            case "BuyObject":
                SetCardSprites(eventImages[10]);

                if (cardsOffBuyObject.Count >= 4)
                {
                    cardsOffBuyObject.Clear();
                }

                int variant1;
                do
                {
                    variant1 = UnityEngine.Random.Range(0, 4);
                } while (cardsOffBuyObject.Contains(variant1));

                cardsOffBuyObject.Add(variant1);

                switch (variant1)
                {
                    case 0:
                        prompt = @"¡Por fin ha salido el GTA VI! Llevas mucho tiempo esperando este momento... " +
                        @"Será un gasto importante pero te hará pasar buenos momentos.";
                        answer1 = "Compro el GTA VI + PS5 Pro";
                        answer2 = "Solo compro el GTA VI";
                        answer3 = "Me da igual el GTA, sigo jugando al LOL";
                        moneyResult1 = -500;
                        happinessResult1 = 7;
                        moneyResult2 = -120;
                        happinessResult2 = 3;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;
                    case 1:
                        prompt = @"Acaba de salir el nuevo Zelda exclusivo para Nintendo Switch 2. Todo el mundo habla de lo increíble que es... " +
                        "Pero necesitas comprarte la consola para jugarlo.";
                        answer1 = "Compro la Switch 2 + el Zelda";
                        answer2 = "Solo compro el juego, ya tengo la consola";
                        answer3 = "Paso, prefiero seguir con mis juegos de siempre";
                        moneyResult1 = -450;
                        happinessResult1 = 6;
                        moneyResult2 = -90;
                        happinessResult2 = 3;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;

                    case 2:
                        prompt = @"Han anunciado una edición limitada de periféricos gamer RGB (teclado, ratón, auriculares) con diseño de Cyberpunk 2077. " +
                        "Son caros, pero quedarían brutal en tu setup.";
                        answer1 = "Me pillo el pack completo, quiero facherismo máximo";
                        answer2 = "Solo compro el teclado, lo necesito";
                        answer3 = "No me hace falta, con lo que tengo tiro";
                        moneyResult1 = -400;
                        happinessResult1 = 5;
                        moneyResult2 = -85;
                        happinessResult2 = 2;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;

                    case 3:
                        prompt = @"Una nueva expansión del WoW ha salido, con contenido nostálgico que te recuerda tus mejores épocas. " +
                        "Tus amigos ya están dentro y te están tentando para que vuelvas.";
                        answer1 = "Me suscribo 1 año y me meto de lleno";
                        answer2 = "Pago solo un mes para probar qué tal";
                        answer3 = "Ni loco, ya me desenganché de eso";
                        moneyResult1 = -410;
                        happinessResult1 = 6;
                        moneyResult2 = -80;
                        happinessResult2 = 2;
                        moneyResult3 = 0;
                        happinessResult3 = 1;
                        break;

                }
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
                happinessResult2 = -2;
                submitButton.interactable = true;
                break;
            case "BuyObject1":
                SetCardSprites(eventImages[12]);
                prompt = @"La persona que te gusta te ofrece ir a cenar. " +
                @"Es la oportunidad de tu vida..." + 
                @"¿Qué decides hacer?";
                answer1 = "Voy a cenar e invito yo";
                answer2 = "Voy a cenar pero solo pago lo mío";
                answer3 = "Me ha dado miedo y me quedo en casa";
                moneyResult1 = -150;
                happinessResult1 = 4; 
                moneyResult2 = -50; 
                happinessResult2 = 1; 
                moneyResult3 = 0; 
                happinessResult3 = -1; 
                break;
            case "BuyObject2":
                SetCardSprites(eventImages[13]); ;
                prompt = @"Sale en el cine la nueva de Avatar y tu familia te dice de ir a verla. " +
                @"Tienes varias opciones... " +
                @"¿Qué decides hacer?";
                answer1 = "Invito yo a las entradas y a palomitas";
                answer2 = "Me pago sólo mi parte";
                answer3 = "Me quedo en casa viendo una serie";
                moneyResult1 = -50;
                happinessResult1 = 2;
                moneyResult2 = -12; 
                happinessResult2 = 1;
                moneyResult3 = 0;
                happinessResult3 = 0;
                break;
            case "SpecialSaleTile1":
                SetCardSprites(eventImages[14]);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = @"Se ha estropeado la lavadora de tu casa. "+ 
                @"El técnico te dice que no hay solución posible. " +
                @"¿Qué decides hacer?";
                answer1 = "Compro otra lavadora";
                answer2 = "Lavo la ropa en una lavandería";
                moneyResult1 = -350; 
                happinessResult1 = -3;
                moneyResult2 = -90;
                happinessResult2 = -5; 
                break;
            case "Courses":
                SetCardSprites(eventImages[15]);
                prompt = @"Sale la nueva temporada de tu serie favorita, pero no tienes la suscripción de Netflix. " + 
                "¿Qué vas a hacer?";
                answer1 = "Me suscribo a Netflix sin pensarlo";
                answer2 = "Invito a mi amigo y le dejo caer que comparta su cuenta";
                answer3 = "Me quedo sin ver la serie";
                moneyResult1 = -20; 
                happinessResult1 = 2; 
                moneyResult2 = -10; 
                happinessResult2 = 1; 
                moneyResult3 = 0;
                happinessResult3 = -1;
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
                happinessResult2 = 1;
                moneyResult2 = -50;
                submitButton.interactable = true;
                break;
            case "Courses1":
                SetCardSprites(eventImages[17]);
                prompt = @"Se ofrece un curso básico de ciberseguridad. Aprenderías a proteger tus datos y evitar problemas online. " +
                "Es interesante, pero supone una inversión. ¿Qué decides hacer?";
                answer1 = "Hago el curso.";
                answer2 = "No hago el curso y confío en mi conocimiento actual.";
                answer3 = "No hago el curso y gasto el dinero en gadgets.";
                moneyResult1 = -100; 
                happinessResult1 = -2; 
                moneyResult2 = 0;
                happinessResult2 = -1; 
                moneyResult3 = -0; 
                happinessResult3 = 1;
                break;
            case "Courses2":
                SetCardSprites(eventImages[18]);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = @"Tienes la opción de contratar un seguro del hogar. " + 
                "¿Cuál es tu decisión?";
                answer1 = "Contrato el seguro";
                answer2 = "De momento prefiero no contratarlo";
                moneyResult1 = -120;
                happinessResult1 = 1;
                moneyResult2 = 0;
                happinessResult2 = 0;
                break;
            case "FaultTile":
                SetCardSprites(eventImages[19]);
                isAcceptOnlyCase = true;    
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = "Vaya racha que lleva tu coche, ahora sufre una avería. Necesitas repararlo.";
                answer1 = "Tengo bici, ya lo reparo más tarde";
                answer2 = "Aceptar (pagar reparación)";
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
                    Player player = GameManager.instance.playersList[teamId];
                    moneyResult1 = 0; // Sin coste inicial
                    happinessResult1= -2; // Decepción por la avería

                    moneyResult2 = -300; // Coste de reparación
                    happinessResult2 = -4; // Decepción por la avería y no tener bici

                    
                }

                submitButton.interactable = true;
                break;
            case "JobOffer3":
                SetCardSprites(eventImages[20]);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                prompt = @"Están organizando un regalo para el cumpleaños de uno de tus amigos. " +
                @"Es necesario poner algo de dinero." +
                "¿Qué decides hacer?";
                answer1 = "Pongo dinero para el cumpleaños";
                answer2 = "A mi no me regalaron nada, así que yo tampoco pongo";
                moneyResult1 = -50;
                happinessResult1 = 1; 
                moneyResult2 = 0; 
                happinessResult2 = 0; 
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
                        happinessResult2 = 2;
                        break;
                    case 1:
                        answer2 = "Recibes una multa de tráfico por circular manipulando el teléfono móvil.";
                        moneyResult2 = -300;
                        happinessResult2 = -4;
                        break;
                    case 2:
                        answer2 = "Recibes una carta de tu abuela con un regalo sorpresa.";
                        moneyResult2 = 200;
                        happinessResult2 = 3;
                        break;
                    case 3:
                        answer2 = "Recibes un pequeño premio en un sorteo.";
                        moneyResult2 = 150;
                        happinessResult2 = 1;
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

                if (cardsOffJobOffer4.Count >= 4)
                {
                    cardsOffJobOffer4.Clear();
                }

                int variant2;
                do
                {
                    variant2 = UnityEngine.Random.Range(0, 4);
                } while (cardsOffJobOffer4.Contains(variant2));

                cardsOffJobOffer4.Add(variant2);

                switch (variant2)
                {
                    case 0:
                        prompt = @"Tus amigos te invitan a cenar a una pizzería italiana. " +
                        @"Es algo caro, pero os juntáis todos y será divertido." +
                        "¿Qué decides hacer?";
                        answer1 = "Voy y me doy un festín";
                        answer2 = "Voy, pero a lo barato";
                        answer3 = "Quiero ahorrar y me quedo en casa";
                        moneyResult1 = -60;
                        happinessResult1 = 2;
                        moneyResult2 = -25;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;
                    case 1:
                        prompt = @"Llevas toda la semana currando y te apetece darte un capricho. " +
                        "Pasas por delante de tu pizzería favorita y el olor es irresistible.";
                        answer1 = "Entro y me doy un homenaje con menú completo";
                        answer2 = "Solo me pillo una porción para matar el antojo";
                        answer3 = "Resisto la tentación y sigo caminando";
                        moneyResult1 = -50;
                        happinessResult1 = 3;
                        moneyResult2 = -15;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;

                    case 2:
                        prompt = @"Tienes una cita en una pizzería acogedora. " +
                        "Quieres causar buena impresión, pero sin fundirte la cartera.";
                        answer1 = "Pago todo y me lo curro";
                        answer2 = "Vamos a medias, plan tranqui";
                        answer3 = "Cancelo, no estoy para gastos ahora";
                        moneyResult1 = -60;
                        happinessResult1 = 3;
                        moneyResult2 = -30;
                        happinessResult2 = 2;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;

                    case 3:
                        prompt = @"Es el cumpleaños de un colega y ha reservado mesa en la pizzería del centro. " +
                        "Se espera buena comida, risas y algún brindis.";
                        answer1 = "Voy y me uno a la fiesta sin escatimar";
                        answer2 = "Voy, pero gasto lo justo";
                        answer3 = "No estoy de humor ni de bolsillo, me ausento";
                        moneyResult1 = -60;
                        happinessResult1 = 2;
                        moneyResult2 = -25;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;
                }
                break;
            case "JobOffer5":
                SetCardSprites(eventImages[23]);
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                if (cardsOffJobOffer5.Count >= 4)
                {
                    cardsOffJobOffer5.Clear();
                }

                int variant3;
                do
                {
                    variant3 = UnityEngine.Random.Range(0, 4);
                } while (cardsOffJobOffer5.Contains(variant3));

                cardsOffJobOffer5.Add(variant3);

                switch (variant3)
                {
                    case 0:
                        prompt = @"Han montado la feria de tu barrio y hay mucho ambiente. " +
                        @"Es un momento estupendo para disfrutar. " +
                        "¿Qué haces?";
                        answer1 = "Voy a la feria";
                        answer2 = "No voy y me compro ropa por internet";
                        moneyResult1 = -140;
                        happinessResult1 = 3;
                        moneyResult2 = -45;
                        happinessResult2 = 1;
                        break;
                    case 1:
                        prompt = @"Estás pasando cerca de la feria y te entran ganas de comprarte una manzana de caramelo y jugar a las tómbolas. " +
                        "¿Qué haces? ";
                        answer1 = "Voy, me compro dulces y juego a lo que pillo";
                        answer2 = "Me quedo en casa viendo una peli y pido algo de cenar";
                        moneyResult1 = -120;
                        happinessResult1 = 2;
                        moneyResult2 = -40;
                        happinessResult2 = 1;
                        break;

                    case 2:
                        prompt = @"Tus primos pequeños te piden que les lleves a la feria. " +
                        "Entre peluches, algodón de azúcar y cacharritos, la cartera tiembla. " +
                        "¿Qué haces?";
                        answer1 = "Los llevo a la feria y disfruto con ellos";
                        answer2 = "Les compro algo por internet y me quedo en casa";
                        moneyResult1 = -130;
                        happinessResult1 = 3;
                        moneyResult2 = -50;
                        happinessResult2 = 1;
                        break;

                    case 3:
                        prompt = @"Tus amigos han quedado para ir a la feria por la noche. " +
                        "Luces, música, risas... y alguna que otra vuelta al Dragón Khan de tu pueblo. " +
                        "¿Qué haces?";
                        answer1 = "Voy a la feria y me lo paso en grande";
                        answer2 = "Paso, aprovecho para pedir algo de Amazon";
                        moneyResult1 = -110;
                        happinessResult1 = 2;
                        moneyResult2 = -45;
                        happinessResult2 = 1;
                        break;
                }
                break;
            case "SpecialSaleTile2":
                SetCardSprites(eventImages[24]);
                prompt = "Un familiar muy cercano necesita que le dejes dinero... Evidentemente no puedes decirle que no. ";
                answer1 = "Le dejo 500€";
                answer2 = "Le dejo 300€";
                answer3 = "Le dejo 150€";
                moneyResult1 = -500;
                happinessResult1 = 5;
                moneyResult2 = -300;
                happinessResult2 = 4;
                moneyResult3 = -150;
                happinessResult3 = 1;
                break;
            case "Travels":
                SetCardSprites(eventImages[15]);
                prompt = @"Se ofrece un curso práctico de finanzas personales. Aprenderías a gestionar tu dinero, ahorrar mejor y evitar deudas. " + 
                "Es una inversión de tiempo y dinero, pero podría ser muy útil. ¿Qué decides hacer?";
                answer1 = "Hago el curso.";
                answer2 = "No hago el curso y ahorro el dinero.";
                answer3 = "No hago el curso y gasto el dinero en ocio.";
                moneyResult1 = -95;
                happinessResult1 = -2;
                moneyResult2 = 0;
                happinessResult2 = 0;
                moneyResult3 = -95;
                happinessResult3 = 2;
                break;
            case "Travels1":
                SetCardSprites(eventImages[26]);

                if (cardsOffTravels1.Count >= 4)
                {
                    cardsOffTravels1.Clear();
                }

                int variant6;
                do
                {
                    variant6 = UnityEngine.Random.Range(0, 4);
                } while (cardsOffTravels1.Contains(variant6));

                cardsOffTravels1.Add(variant6);

                switch (variant6)
                {
                    case 0:
                        prompt = @"Te proponen un viaje a un camping en la montaña. Será una experiencia más económica, en contacto con la naturaleza " +
                        "y alejado de las comodidades. ¿Qué decides hacer?";
                        answer1 = "Voy y disfruto la experiencia al máximo.";
                        answer2 = "Voy, pero hago lo justo para ahorrar.";
                        answer3 = "No voy y prefiero quedarme en casa.";
                        moneyResult1 = -150;
                        happinessResult1 = 3;
                        moneyResult2 = -70;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;
                    case 1:
                        prompt = @"Tus amigos han organizado un finde de camping junto al lago. " +
                        "Barbacoa, baños en el río y noches de charla bajo las estrellas. ¿Qué decides hacer?";
                        answer1 = "Voy con ellos y disfruto a tope del plan";
                        answer2 = "Voy pero llevo comida de casa y nada de extras";
                        answer3 = "No voy, prefiero estar tranquilo en casa";
                        moneyResult1 = -130;
                        happinessResult1 = 3;
                        moneyResult2 = -60;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;
                    case 2:
                        prompt = @"Habías planeado ir de camping este fin de semana, pero anuncian lluvias y tormenta. " +
                        "Aún así, algunos del grupo siguen con ganas. ¿Qué decides hacer?";
                        answer1 = "Voy igualmente, me da igual mojarme";
                        answer2 = "Voy solo si mejora el clima";
                        answer3 = "Paso, prefiero no arriesgarme";
                        moneyResult1 = -120;
                        happinessResult1 = 2;
                        moneyResult2 = -50;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;
                    case 3:
                        prompt = @"Un amigo te propone una acampada improvisada de una noche en el campo. " +
                        "No está muy planificado, pero puede ser divertido. ¿Qué haces?";
                        answer1 = "Acepto y me lo tomo como una mini aventura";
                        answer2 = "Voy, pero llevo lo mínimo para no gastar";
                        answer3 = "No voy, no me convence el plan";
                        moneyResult1 = -110;
                        happinessResult1 = 2;
                        moneyResult2 = -40;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;
                }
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
                SetCardSprites(eventImages[40]);

                if (cardsOffTravels2.Count >= 4)
                {
                    cardsOffTravels2.Clear();
                }

                int variant4;
                do
                {
                    variant4 = UnityEngine.Random.Range(0, 4);
                } while (cardsOffTravels2.Contains(variant4));

                cardsOffTravels2.Add(variant4);

                switch (variant4)
                {
                    case 0:
                        prompt = @"Tu sueño desde pequeño está a punto de cumplirse. " +
                        "Será genial, pero adoptar un perro tiene sus responsabilidades. " +
                        "¿Qué decides hacer?";
                        answer1 = "Adopto el perro y le doy todas las comodidades";
                        answer2 = "Adopto el perro y tendrá una vida normal";
                        answer3 = "No lo adopto y ahorro los gastos que supone";
                        moneyResult1 = -300;
                        happinessResult1 = 4;
                        moneyResult2 = -150;
                        happinessResult2 = 2;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;
                    case 1:
                        prompt = @"Tu perro no se encuentra bien y necesita una visita urgente al veterinario. " +
                        "Sospechas que puede ser algo leve, pero prefieres asegurarte. " +
                        "¿Qué decides hacer?";
                        answer1 = "Lo llevo al veterinario privado y le hago pruebas completas";
                        answer2 = "Voy al veterinario público y espero turno";
                        answer3 = "No lo llevo, seguro que se le pasa solo";
                        moneyResult1 = -250;
                        happinessResult1 = 3;
                        moneyResult2 = -120;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;
                    case 2:
                        prompt = @"Estás organizando tus vacaciones, pero no quieres dejar solo a tu perro. " +
                        "Tienes varias opciones, pero todas implican algo de dinero. " +
                        "¿Qué haces?";
                        answer1 = "Busco hotel pet friendly y me lo llevo conmigo";
                        answer2 = "Lo dejo con un familiar de confianza y pago el mantenimiento que supone";
                        answer3 = "Lo dejo en una residencia canina barata";
                        moneyResult1 = -220;
                        happinessResult1 = 3;
                        moneyResult2 = -100;
                        happinessResult2 = 2;
                        moneyResult3 = -15;
                        happinessResult3 = 0;
                        break;
                    case 3:
                        prompt = @"Se acerca el cumpleaños de tu perro y quieres tener un detalle con él. " +
                        "Has visto desde tartas caninas hasta juguetes inteligentes. " +
                        "¿Qué decides hacer?";
                        answer1 = "Le compro todo: tarta, juguetes y collar nuevo";
                        answer2 = "Le pillo solo un juguete";
                        answer3 = "No celebro nada, es solo un día más";
                        moneyResult1 = -230;
                        happinessResult1 = 3;
                        moneyResult2 = -100;
                        happinessResult2 = 1;
                        moneyResult3 = 0;
                        happinessResult3 = -1;
                        break;
                }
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
                
                

                    moneyResult1 = 0;
                    happinessResult1 = 0;
                    moneyResult2 = -300;
                    happinessResult2 = -5;

                
                submitButton.interactable = true;
                break;
            case "Ruins":
                SetCardSprites(eventImages[31]);
                isAcceptOnlyCase = true;
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                
               
                prompt = @"Has sido víctima de un robo. Aunque nadie resultó herido, te han sustraído algunas de tus pertenencias, y eso afecta a tu felicidad...¿Tenías un seguro contratado?";
                
                answer1 = "¡Menos mal que contrate el seguro!";
                answer2 = "Me temo que no tengo seguro...";

                foreach (var teamAnswers in teamAnswers)
                {
                    foreach (var toggle in teamAnswers.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }
                moneyResult1 = 0;
                happinessResult1 = 2;
                moneyResult2 = -300;
                happinessResult2 = -3;
                submitButton.interactable = true;
                break;
            case "Ruins1":
                SetCardSprites(eventImages[28]);

                if (cardsOffRuins1.Count >= 4)
                {
                    cardsOffRuins1.Clear();
                }

                int variant5;
                do
                {
                    variant5 = UnityEngine.Random.Range(0, 4);
                } while (cardsOffRuins1.Contains(variant5));

                cardsOffRuins1.Add(variant5);

                switch (variant5)
                {
                    case 0:
                        prompt = @"Tu móvil es antiguo y necesitas un cambio. " +
                        @"Siempre has querido el último iPhone... " +
                        "¿Qué decides hacer?";
                        answer1 = "Compro el último modelo de iPhone";
                        answer2 = "Me sirve con un Xiaomi";
                        answer3 = "Pensándolo mejor, necesito ahorrar";
                        moneyResult1 = -800;
                        happinessResult1 = 7;
                        moneyResult2 = -200;
                        happinessResult2 = 3;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;
                    case 1:
                        prompt = @"Tu móvil se queda sin batería en pocas horas y te empieza a desesperar. " +
                        "Estás pensando en hacer algo al respecto. " +
                        "¿Qué decides hacer?";
                        answer1 = "Cambio de móvil directamente por uno de gama alta";
                        answer2 = "Compro una batería portátil y aguanto";
                        answer3 = "No hago nada, ya me acostumbraré";
                        moneyResult1 = -700;
                        happinessResult1 = 6;
                        moneyResult2 = -150;
                        happinessResult2 = 3;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;
                    case 2:
                        prompt = @"Quieres empezar a jugar más en el móvil, pero el tuyo ya no tira bien con los nuevos juegos. " +
                        "Estás valorando cambiar de dispositivo. " +
                        "¿Qué haces?";
                        answer1 = "Me pillo un móvil gamer potente";
                        answer2 = "Compro uno barato que funcione decente";
                        answer3 = "Paso, seguiré jugando en el PC";
                        moneyResult1 = -750;
                        happinessResult1 = 7;
                        moneyResult2 = -180;
                        happinessResult2 = 2;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;

                    case 3:
                        prompt = @"Te encanta hacer fotos y grabar vídeos para redes, pero tu móvil no da la talla. " +
                        "Has estado mirando modelos con buena cámara. " +
                        "¿Qué decides hacer?";
                        answer1 = "Compro un móvil de gama alta con cámara profesional";
                        answer2 = "Elijo uno de gama media con buena cámara";
                        answer3 = "No cambio nada, seguiré usando filtros";
                        moneyResult1 = -700;
                        happinessResult1 = 6;
                        moneyResult2 = -250;
                        happinessResult2 = 3;
                        moneyResult3 = 0;
                        happinessResult3 = 0;
                        break;
                }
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
                moneyResult2 = 250; 
                happinessResult2 = 2;
                foreach (var toggle in teamAnswers[1].teamToggles)
                {
                    toggle.gameObject.SetActive(false);
                }
                submitButton.interactable = true;
                break;
            case "Ruins2":
                SetCardSprites(eventImages[33]);
                prompt = "Te enfrentas a una pérdida de dinero importante. " +
                "Malas decisiones financieras, inversiones fallidas o grandes deudas han llevado tus cuentas al límite. " +
                "Pero tranquilo, deberías recordar lo aprendido en el curso de finanzas, asique esto no supondrá un problema.";
                //prompt = "Has sufrido un imprevisto con el dinero importante. Pero tranquilo, deberías recordar lo aprendido en el curso de finanzas, asique esto no supondrá un problema.";
                // Mantener los tres paneles visibles
                
                isAcceptOnlyCase = true;
                
                thirdAnswer.SetActive(false);
                thirdAnswerBox.SetActive(false);
                
                answer1 = "Tengo el curso de finanzas, no pasa nada";
                answer2 = "¡Ouch! No tengo el curso";
            // Desactivar todos los toggles
                foreach (var teamAnswer in teamAnswers)
                {
                    foreach (var toggle in teamAnswer.teamToggles)
                    {
                        toggle.gameObject.SetActive(false);
                    }
                }

                moneyResult1 = 0;
                happinessResult1 = 2;
                moneyResult2 = -400;
                happinessResult2 = -4;

              //*** version anterior ***
              //* 
              //  //string coursesMessage = "";
              //  bool anyEconomyCourse = false;
              //  bool anyFinanceCourse = false;
              //  bool anyNoCourse = false;

              //  // Verificar qué tipos de jugadores tenemos
              //  foreach (int teamId in Enumerable.Range(0, GameManager.instance.playersList.Count))
              //  {
              //      bool hasEconomyCourse = CheckPlayerDecision(teamId, "Courses2", 1);
              //      bool hasFinanceCourse = CheckPlayerDecision(teamId, "Courses", 1);

              //      /*if (hasEconomyCourse)
              //      {
              //          anyEconomyCourse = true;
              //          moneyResult1 = -500;
              //          happinessResult1 = -3;
              //      }*/
              //  if (hasFinanceCourse)
              //      {
              //          anyFinanceCourse = true;
              //          moneyResult2 = -150;
              //          happinessResult2 = -2;
              //      }
              //      if (!hasEconomyCourse && !hasFinanceCourse)
              //      {
              //          anyNoCourse = true;
              //          moneyResult3 = -300;
              //          happinessResult3 = -5;
              //      }
              //  }
              //  /*if (anyEconomyCourse)
              //  {
              //      answer1 = "Jugadores con curso de economía: Pierden 500€ y 3 de felicidad";
              //  }
              //  else
              //  {
              //      answer1 = "Ningún jugador tiene curso de economía";
              //      teamAnswers[0].answerPanel.SetActive(false);
              //  }*/

              //  if (anyFinanceCourse)
              //  {
              //      answer2 = "Jugadores con curso de finanzas: Pierden 150€ y 2 de felicidad";
              //  }
              //  else
              //  {
              //      answer2 = "Ningún jugador tiene curso de finanzas";
              //      teamAnswers[1].answerPanel.SetActive(false);
              //  }

              //  if (anyNoCourse)
              //  {
              //      answer3 = "Jugadores sin cursos: Pierden 300€ y 5 de felicidad";
              //  }
              //  else
              //  {
              //      answer3 = "Todos los jugadores tienen algún curso";
              //      teamAnswers[2].answerPanel.SetActive(false);
              //  }
                
                submitButton.interactable = true;
                break;
            case "SpecialSaleTile3":
                SetCardSprites(eventImages[34]);
                prompt = @"¡La suerte no te sonríe! Has perdido las llaves de casa y no puedes entrar." +
                @"¿Qué vas a hacer?";
                answer1 = "Llamaré al mejor cerrajero";
                answer2 = "Mi primo José Luis es cerrajero, le llamaré";
                answer3 = "Lo intento hacer yo con una radiografía";
                moneyResult1 = -180;
                happinessResult1 = 2;  // Felicidad por el ahorro de tiempo
                moneyResult2 = -70;
                happinessResult2 = 0;  // Felicidad menor porque a tu primo le ha costado más
                moneyResult3 = 0;
                happinessResult3 = -1; // He tardado mucho y me he hecho daño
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
                        happinessResult2 = -2;
                        break;
                    case 2:
                        answer2 = "Recibes un premio en la feria de navidad";
                        moneyResult2 = 100;
                        happinessResult2 = 5;
                        break;
                    case 3:
                        answer2 = "recibes una beca que solicitaste por tus estudios";
                        moneyResult2 = 300;
                        happinessResult2 = 3;
                        break;
                }
                submitButton.interactable = true;
                prompt = "¡Suerte!";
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
                answer2 = "¡Qué suerte!";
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
                happinessResult2 = -3;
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
                prompt = "Ganas un premio gordo de lotería de 500€."; 
                answer2 = "Aceptar";
                moneyResult2 = 500;
                happinessResult2 = 4;
                submitButton.interactable = true;   
                break;
            case "StartTile":
                SetCardSprites(eventImages[39]);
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