using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public PlayerRoute currentRoute;
    public GameObject pawn;                                               
    public List<Player> playersList = new List<Player>();
    public Player currentPlayer;
    public int playerIndex = 0;
    public int steps;
    bool isMoving;
    private bool isFirstMove = true;
    private int routePosition = 0;
    public Camera mainCamera;
    public Camera pawnCamera;
    public GameObject RedDice;
    public bool diceThrown = false;
    public Transform boardCenter;
    public AudioSource audioSource;
    public List<AudioClip> moveSounds;
    private EventManager eventManager;
    public EventManager eventManagerPrefab;
    public List<GameObject> cardImages;
    public TMP_Text[] teamTexts;
    public List<Image> lostImages;
    int numberOfPlayers = PlayersManager.currentNumber;
    public EndGamePanel endGamePanel;
    public int totalSteps = 0;
    public InvestmentCard investmentCard;//para mostrar la inversion de cada jugador y su crecimiento
    public bool puedeLanzarDado = false;//bloquea el lanzar el dado pulsando Space hasta que todos los jugadores acaben su inversion

    public GameObject playerCards;

    public InversionVueltaCard inversionVueltaCard;
    public int currentPlayerIndex = 0;
   








    Vector3[] cameraPositions = new Vector3[4]
    {
        new Vector3(0f, 3.43f, -3.92f),
        new Vector3(-3.92f, 3.43f, 0),
        new Vector3(0f, 3.43f, 3.92f),
        new Vector3(3.92f, 3.43f, 0)
    };

    Quaternion[] cameraRotations = new Quaternion[4]
    {
        Quaternion.Euler(33.899f, 0, 0),
        Quaternion.Euler(33.899f, 90f, 0),
        Quaternion.Euler(33.899f, 180f, 0),
        Quaternion.Euler(33.899f, 270f, 0)
    };

    int[] zoneStartPositions = new int[4]
    {
        0, 10, 20, 30
    };

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        if (pawn != null)
        {
            pawn.SetActive(true);
        }
        else
        {
            Debug.LogError("No se encontró el peón.");
        }

        for (int i = 0; i < teamTexts.Length; i++)
        {
            // Verifica si el índice está dentro del rango de los nombres de equipo
            if (i < ContinuePlySelect.teamNames.Count)
            {
                // Asigna el nombre de equipo correctamente al índice i
                teamTexts[i].text = ContinuePlySelect.teamNames[i];
            }
        }
    }

    void Start()
    {

        //creado por Ignacio

        //int difficulty = PlayerPrefs.GetInt("GameDifficulty", 1); // 0: Fácil, 1: Normal, 2: Difícil
        //Debug.Log("Dificultad seleccionada " + difficulty); 

        // Valores predeterminados
        //int startingMoney = 1000;
        //int startingHappiness = 100;

        /*switch (difficulty)
        {
            case 0: // Fácil
                startingMoney = 1000;
                startingHappiness = 100;
                break;
            case 1: // Normal
                startingMoney = 900;
                startingHappiness = 90;
                break;
            case 2: // Difícil
                startingMoney = 700;
                startingHappiness = 80;
                break;
        }*/

        EventManager eventManager = Instantiate(eventManagerPrefab);

     // Inicializar jugadores usando las cartas
     for (int i = 0; i < PlayersManager.currentNumber; i++)
     {
         if (i < cardImages.Count)
         {
             // Obtener o añadir el componente Player a la carta
             Player player = cardImages[i].GetComponent<Player>();
             if (player == null)
             {
                 player = cardImages[i].AddComponent<Player>();
             }

                // Inicializar el jugador
                // player.Initialize(startingMoney, startingHappiness);
                player.Initialize(DificultySelector.Instance.initMout, DificultySelector.Instance.initHappines);

                //AQUI ABAJO PARA QUE CADA JUGADOR TENGA SU NOMBRE EN LAS PUNTUACIONES  

                player.TeamName = ContinuePlySelect.teamNames[i];

                Color[] coloresEquipos = {
                    new Color32(0xF4, 0x35, 0x45, 255), // P1: #F43545
                    new Color32(0xFF, 0x99, 0x00, 255), // P2: #FF9900
                    new Color32(0xFC, 0xDA, 0x19, 255), // P3: #FCDA19
                    new Color32(0x00, 0xCC, 0x66, 255), // P4: #00CC66
                    new Color32(0x4F, 0x64, 0xCF, 255), // P5: #4F64CF
                    new Color32(0xB8, 0x5B, 0xE2, 255)  // P6: #B85BE2
                };

                player.CardColor = coloresEquipos[i];

                playersList.Add(player);

             // Activar la carta
             cardImages[i].SetActive(true);
         }
     }
     //Almacenar los nombres de los equipos en la lista de jugadores para luego mostrar estos nombres en la carta de inversion
     for (int i = 0; i < playersList.Count; i++)
     {
         if (i < ContinuePlySelect.teamNames.Count)
         {
             playersList[i].TeamName = ContinuePlySelect.teamNames[i];
         }
     }

     // Desactivar las cartas no utilizadas
     for (int i = PlayersManager.currentNumber; i < cardImages.Count; i++)
     {
         cardImages[i].SetActive(false);
     }

     // Establecer el jugador inicial
     if (playersList.Count > 0)
     {
         currentPlayer = playersList[0];
     }

     // Configurar textos de equipo
     for (int i = 0; i < teamTexts.Length; i++)
     {
         if (i < ContinuePlySelect.teamNames.Count)
         {
             teamTexts[i].text = ContinuePlySelect.teamNames[i];
         }
     }

 }


    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && !isMoving && !diceThrown && puedeLanzarDado)
        {
            Debug.Log("Intentando lanzar dado. puedeLanzarDado: " + puedeLanzarDado);//bloquea el lanzar el dado pulsando Space hasta que todos los jugadores acaben su inversion
            if (steps <= 0)
            {
                RedDice.GetComponent<DiceGravity>().ActivarYLanzarDado();
                diceThrown = true;
            }
            else
            {
                Debug.Log("Espera a que el jugador actual termine su turno.");
            }
        }
    }

    public void GuardarPuntuaciones()
    {
        List<string> nombres = new List<string>();
        List<int> puntos = new List<int>();
        List<int> felicidad = new List<int>();
        List<int> inversiones = new List<int>();

        foreach (Player player in playersList)
        {
            nombres.Add(player.TeamName);
            puntos.Add(player.Money);
            felicidad.Add(player.Happiness);
            inversiones.Add(Mathf.FloorToInt(player.InvestmentAmount));
        }

        DatosPuntuaciones.nombres = nombres;
        DatosPuntuaciones.puntos = puntos;
        DatosPuntuaciones.felicidad = felicidad;
        DatosPuntuaciones.inversion = inversiones;

        Debug.Log("Puntuaciones guardadas:");
        for (int i = 0; i < DatosPuntuaciones.nombres.Count; i++)
        {
            Debug.Log($"{DatosPuntuaciones.nombres[i]} - {DatosPuntuaciones.puntos[i]}€ + {DatosPuntuaciones.inversion[i]}€ de inversión, Felicidad: {DatosPuntuaciones.felicidad[i]}"); ;
        }
    }

    //se aplica una ganancia del 10% a la inversion de cada jugador
    /* public void AplicarGananciaDeInversionATodos()
     {
         foreach (Player jugador in playersList)
         {
             if (jugador.InvestmentAmount > 0)
             {
                 int ganancia = Mathf.CeilToInt(jugador.InvestmentAmount * 0.03f);
                 jugador.InvestmentAmount += ganancia;
                 Debug.Log($"{jugador.TeamName} gana {ganancia}€ por su inversión.");

                 // Actualizar tarjeta visual si es necesario
                 investmentCard.UpdatePlayerCard(jugador);
             }
         }
     }*/

    // Se aplica una ganancia del 3% a la inversión de cada jugador
    public void AplicarGananciaDeInversionATodos()
    {
        foreach (Player jugador in playersList)
        {
            if (jugador.InvestmentAmount > 0)
            {
                float baseInversion = jugador.InvestmentAmount;
                float ganancia = baseInversion * 0.03f;

                Debug.Log($"{jugador.TeamName} tiene inversión base de {baseInversion}€");
                Debug.Log($"{jugador.TeamName} → 3% exacto aplicado: {ganancia}€");
                Debug.Log($"{jugador.TeamName} suma de inversion base y 3%: {baseInversion+ganancia}€");


                jugador.InvestmentAmount += ganancia;

                Debug.Log($"{jugador.TeamName} gana {ganancia}€ por su inversión.");
                investmentCard.UpdatePlayerCard(jugador);
            }
        }
    }




    public void SetDiceResult(int result)
    {
        Debug.Log($"Resultado del dado: {result}");
        Debug.Log($"Pasos actuales: {totalSteps}");

        // Comprobar si el siguiente movimiento sobrepasará 40
        if (totalSteps + result >= 40)
        {
            /*Debug.Log($"Movimiento alcanzaría o superaría 40 pasos (Actual: {totalSteps} + Dado: {result} = {totalSteps + result})");
            Debug.Log("Deteniendo en casilla 40 y mostrando pantalla final");
            totalSteps = 40;  // Establecer a 40 exactamente
            steps = 0;        // No realizar movimiento

            // Cambiar cámaras y mostrar panel final
            if (pawnCamera != null && mainCamera != null)
            {
                pawnCamera.gameObject.SetActive(false);
                mainCamera.gameObject.SetActive(true);
            }

            if (endGamePanel != null)
            {
                GuardarPuntuaciones(); // llamar al metodo para guardar puntuaciones antes de que termine la partida
                endGamePanel.ShowEndGamePanel();
            }*/

            // JUEGO CONTINUA

            Debug.Log($"Superando 40 pasos (Actual: {totalSteps} + Dado: {result} = {totalSteps + result})");

            // Puedes quitar el límite de 40
            steps = result;
            totalSteps += result;
            AplicarGananciaDeInversionATodos();

            Debug.Log($"Total de pasos acumulados: {totalSteps}");
            StartCoroutine(Move());

        }
        else
        {
            // Comportamiento normal
            steps = result;
            totalSteps += result;
            AplicarGananciaDeInversionATodos();

            Debug.Log($"Total de pasos acumulados: {totalSteps}/40");
            StartCoroutine(Move());
        }
    }


    IEnumerator Move()
    {
        if (isMoving) yield break;
        isMoving = true;



        bool shouldPlaySound = true;

        if (mainCamera != null && pawnCamera != null)
        {
            mainCamera.gameObject.SetActive(false);
            pawnCamera.gameObject.SetActive(true);
        }

        if (isFirstMove)
        {
            isFirstMove = false;
            routePosition = Mathf.Max(routePosition, 1);
        }

        int currentZone = -1;

        while (steps > 0)
        {
            Vector3 currentPos = pawn.transform.position;

            Debug.Log($"eventManagerPrefab: {eventManagerPrefab}");
            Debug.Log($"currentRoute: {currentRoute}");
            Debug.Log($"childNodeList Count: {currentRoute?.childNodeList?.Count}");
            Debug.Log($"eventPosition: {routePosition}");

            Vector3 nextPos = currentRoute.childNodeList[routePosition].position + GetOffsetForCell(routePosition);

            if (shouldPlaySound)
            {
                audioSource.PlayOneShot(moveSounds[Random.Range(0, moveSounds.Count)]);
                shouldPlaySound = false;
            }

            pawn.transform.position = Vector3.Lerp(currentPos, nextPos, Time.deltaTime * 8f);

            int newZone = GetZoneForPosition(routePosition, zoneStartPositions);
            if (newZone != currentZone)
            {
                Transform parentObject = pawnCamera.transform.parent;
                if (parentObject != null)
                {
                    pawnCamera.transform.position = cameraPositions[newZone] + parentObject.position;
                }
                else
                {
                    pawnCamera.transform.position = cameraPositions[newZone];
                }
                pawnCamera.transform.rotation = cameraRotations[newZone];
                currentZone = newZone;
            }

            if (Vector3.Distance(pawn.transform.position, nextPos) < 0.01f)
            {

                routePosition = (routePosition + 1) % currentRoute.childNodeList.Count;

                if (routePosition == 1)
                {
                    bool algunoCobro = false;

                    foreach (Player player in playersList)
                    {
                        if (player.GetRegularJobBonus() > 0)
                        {
                            player.Money += player.GetRegularJobBonus();
                            int happinessToRecover = player.GetHappinessLostThisCycle() + 2;
                            player.Happiness += happinessToRecover;

                            // mensaje para el popup cuando los jugadores cobran
                            string mensaje = $"¡Día de cobro! {player.TeamName} cobra {player.GetRegularJobBonus()}€ y recupera {happinessToRecover} de felicidad";
                            FindObjectOfType<TopPopupManager>().ShowPopup(mensaje, player.CardColor);

                            Debug.Log($"¡Día de cobro! {player.TeamName} cobra {player.GetRegularJobBonus()}€ y recupera {happinessToRecover} de felicidad.");

                            algunoCobro = true;

                            player.ResetJobStepCounter();
                        }

                    }

                    if (algunoCobro)
                    {
                        FindObjectOfType<TopPopupManager>().PlayCashSoundOnce();
                    }


                    MostrarTarjetasInversionTodosJugadores(); // ⬅️ Función que recorre todos los jugadores
                    
                }
                


                if (routePosition != 0) // no se pierde felicidad al pasar po el inicio
                {
                    foreach (Player player in playersList)
                    {
                        if (player.GetRegularJobBonus() > 0 && !player.HasLost())
                        {
                            // comienza a contar los pasos desde el inicio
                            player.IncrementJobStepCounter();

                            // pierde felicidad si ha pasado por 2 pasos
                            if (player.ShouldLoseHappinessFromJob())
                            {
                                player.DecreaseHappinessFromJob();
                                Debug.Log($"{player.TeamName} pierde 1 de felicidad por estar trabajando. Felicidad actual: {player.Happiness}");
                            }
                        }
                    }
                }

                steps--;
                shouldPlaySound = true;
            }
            


            // Verificar si hemos llegado a 40 pasos totales
            /*if (totalSteps >= 40)
            {
                pawnCamera.gameObject.SetActive(false);
                mainCamera.gameObject.SetActive(true);

                Debug.Log($"¡40 pasos alcanzados! Mostrando resultados finales");
                if (endGamePanel != null)
                {
                    endGamePanel.ShowEndGamePanel();
                }
                break;
            }*/

            yield return null;
        }

        // Modificamos esta parte para evitar el error
        if (routePosition >= 0 && routePosition < currentRoute.childNodeList.Count)
        {
            int eventPosition = (routePosition - 1 + currentRoute.childNodeList.Count) % currentRoute.childNodeList.Count;
            eventManagerPrefab.HandleEvent(currentRoute.childNodeList[eventPosition].gameObject.tag);
        }

      


        isMoving = false;
    }
    public void MostrarTarjetasInversionTodosJugadores(int index = 0)
    {
        
        if (index >= playersList.Count)
        {
            Debug.Log("Todos los jugadores han hecho su inversión por vuelta.");
            puedeLanzarDado = true; // ✅ Si quieres bloquear el dado hasta que todos inviertan
            return;
        }

        Player jugador = playersList[index];
        //Debug.Log($"→ Mostrando panel para {jugador.TeamName}");
        inversionVueltaCard.MostrarPanel(jugador, () =>
        {
            MostrarTarjetasInversionTodosJugadores(index + 1);
        });
    }



    private Vector3 GetOffsetForCell(int cellIndex)
    {

        int sectionIndex = cellIndex / 10;

        if (cellIndex % 10 == 0)
        {
            return Vector3.zero;  
        }
        else
        {
            Vector3[] sectionOffsets = {
            new Vector3(0f, 0f, 0f),     
            new Vector3(0f, 0f, 0f),      
            new Vector3(0f, 0f, 0f),     
            new Vector3(0f, 0f, 0f)       
        };

            return sectionOffsets[sectionIndex % sectionOffsets.Length];
        }
    }

    int GetZoneForPosition(int position, int[] zoneStartPositions)
    {
        for (int i = zoneStartPositions.Length - 1; i >= 0; i--)
        {
            if (position >= zoneStartPositions[i])
            {
                return i;
            }
        }
        return 0;
    }

    public void EndTurn()
    {
        if (currentPlayer.HasLost())
        {
            lostImages[playerIndex].gameObject.SetActive(true);
        }

        if (mainCamera != null && pawnCamera != null)
        {
            pawnCamera.gameObject.SetActive(false);
            mainCamera.gameObject.SetActive(true);
        }

        // Pasar al siguiente jugador
        playerIndex = (playerIndex + 1) % PlayersManager.currentNumber;
        currentPlayer = playersList[playerIndex];

        // Resetear variables de turno
        steps = 0;
        diceThrown = false;
    }

    public Player GetCurrentPlayer()
    {
        return currentPlayer;
    }

    public Player GetPlayerByIndex(int index)
    {
        if (index >= 0 && index < playersList.Count)
        {
            return playersList[index];
        }
        return null;
    }

    public void RestartGame()
    {

        isFirstMove = true;
        routePosition = 0;
        totalSteps = 0;
        diceThrown = false;
        playerIndex = 0;

        if (pawn != null)
        {
            pawn.transform.position = currentRoute.childNodeList[0].position;
        }

        if (mainCamera != null && pawnCamera != null)
        {
            pawnCamera.gameObject.SetActive(false);
            mainCamera.gameObject.SetActive(true);
        }

        foreach (Player player in playersList)
        {
            player.Initialize(1000, 100);  // Dinero y felicidad iniciales
            player.SetRegularJobBonus(0, "");  // Resetear bonus de trabajo
        }


        if (RedDice != null)
        {
            RedDice.GetComponent<DiceGravity>().isThrowing = false;
        }

        currentPlayer = playersList[0];
    }

    public void MostrarTarjetasActivas()
    {
        Debug.Log("Activando tarjetas de jugadores activos...");

        if (playerCards != null && !playerCards.activeSelf)
        {
            playerCards.SetActive(true);
        }

        for (int i = 0; i < PlayersManager.currentNumber && i < cardImages.Count; i++)
        {
            cardImages[i].SetActive(true);
        }
    }


}