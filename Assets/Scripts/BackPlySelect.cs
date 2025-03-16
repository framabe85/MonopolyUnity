using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BackPlySelect : MonoBehaviour
{
    public Button backButton;
    public string sceneToLoad;
    public GameObject playerSelector;
    public GameObject nameBox;
    public TextMeshProUGUI textMeshPro;
    public TMP_InputField inputField;
    private string originalPlaceholderText;

    void Start()
    {
        backButton.onClick.AddListener(OnBackButtonClick);
        originalPlaceholderText = inputField.placeholder.GetComponent<TextMeshProUGUI>().text;
    }

    void OnBackButtonClick()
    {
        inputField.placeholder.GetComponent<TextMeshProUGUI>().text = originalPlaceholderText;
        switch (ContinuePlySelect.clickCount)
        {
            case 0:
                LoadingScreen.LoadScene(sceneToLoad);
                break;
            case 1:
                nameBox.SetActive(false);
                playerSelector.SetActive(true);
                textMeshPro.text = "SELECCIONA EL NÚMERO DE JUGADORES";
                break;
            case 2:
                textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 1";
                break;
            case 3:
                textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 2";
                break;
            case 4:
                textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 3";
                break;
            case 5:
                textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 4";
                break;
            case 6:
                textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 5";
                break;
            case 7:
                textMeshPro.text = "SELECCIONA EL NOMBRE DEL EQUIPO 6";
                break;
        }
        ContinuePlySelect.clickCount--;
    }
}