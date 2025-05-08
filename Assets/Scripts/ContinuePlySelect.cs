using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ContinuePlySelect : MonoBehaviour
{
    public Button playButton;
    public string sceneToLoad;
    public static int clickCount = 0;
    public GameObject playerSelector;
    public GameObject nameBox;
    public TextMeshProUGUI textMeshPro;
    public TMP_InputField inputField;
    public static List<string> teamNames = new List<string>();
    public TextMeshProUGUI errorMessage;
    public int minimumCharacters = 1;
    public int maximumCharacters = 10;
    private string originalPlaceholderText;

    void Start()
    {
        playButton.onClick.AddListener(OnPlayButtonClick);
        textMeshPro.text = "SELECCIONA EL NÚMERO DE JUGADORES";
        teamNames.Clear();
        originalPlaceholderText = inputField.placeholder.GetComponent<TextMeshProUGUI>().text;
        inputField.onSubmit.AddListener(delegate { OnPlayButtonClick(); });//utilizamos el enter para avanzar a la seleccion de nombre del siguiente jugador

    }

    void OnPlayButtonClick()
    {
        inputField.placeholder.GetComponent<TextMeshProUGUI>().text = originalPlaceholderText;
        if (clickCount == 0 || (inputField.text.Length >= minimumCharacters && inputField.text.Length <= maximumCharacters))
        {
            // El InputField tiene el número correcto de caracteres, así que procede con la lógica existente

            if (!string.IsNullOrEmpty(inputField.text))
            {
                // Asegúrate de que el número de nombres no exceda el número máximo de jugadores
                if (teamNames.Count <= clickCount)
                {
                    teamNames.Add(inputField.text);
                }
                else
                {
                    teamNames[clickCount] = inputField.text;
                }
            }
            inputField.text = "";
            if (clickCount == PlayersManager.currentNumber)
            {
                LoadingScreen.LoadScene(sceneToLoad);
            }
            else
            {
                switch (clickCount)
                {
                    case 0:
                        playerSelector.SetActive(false);
                        nameBox.SetActive(true);
                        textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 1";
                        inputField.text = "";//consigo que al cambiar de nombre se limpie el input
                        inputField.Select();//consigo que al cambiar de jugador se seleccione el input
                        inputField.ActivateInputField();//consigo que al cambiar de jugador se active el input
                        break;
                    case 1:
                        textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 2";
                        inputField.text = "";
                        inputField.Select();
                        inputField.ActivateInputField();
                        break;
                    case 2:
                        textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 3";
                        inputField.text = "";
                        inputField.Select();
                        inputField.ActivateInputField();
                        break;
                    case 3:
                        textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 4";
                        inputField.text = "";
                        inputField.Select();
                        inputField.ActivateInputField();
                        break;
                    case 4:
                        textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 5";
                        inputField.text = "";
                        inputField.Select();
                        inputField.ActivateInputField();
                        break;
                    case 5:
                        textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 6";
                        inputField.text = "";
                        inputField.Select();
                        inputField.ActivateInputField();
                        break;
                }
                clickCount++;
            }

        }
        else
        {
            // El InputField no tiene el número correcto de caracteres, así que limpia el InputField y muestra un mensaje de error
            inputField.text = "";
            errorMessage.text = "El nombre debe tener entre " + minimumCharacters + " y " + maximumCharacters + " caracteres.";
        }
    }
}