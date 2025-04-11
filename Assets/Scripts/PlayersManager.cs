using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PlayersManager : MonoBehaviour
{
    public static PlayersManager instance;
    public Button incrementButton;
    public Button decrementButton;
    public TextMeshProUGUI numberText;
    public static int currentNumber = 4;
    [SerializeField]
    private Image imageToChange; // Arrastra el objeto de juego que contiene la imagen que quieres cambiar en el Inspector
    public Sprite imageWhenAboutToChangeScene; // Arrastra la imagen que quieres mostrar cuando esté a punto de cambiar de escena en el Inspector
    public Sprite imageOtherwise;
    

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            if (instance != this)
            {
                Destroy(instance.gameObject);
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
        numberText.text = currentNumber.ToString();
    }


    private void Update()
    {
        if (incrementButton != null && decrementButton != null && numberText != null)
        {
            if (ContinuePlySelect.clickCount == currentNumber)
            {
                imageToChange.sprite = imageWhenAboutToChangeScene;
            }
            else
            {
                imageToChange.sprite = imageOtherwise;
            }
        }   
    }

    //Esto mantiene el contador del PlayerSelect en 0 cuando cargue
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Players Select")
        {
            Debug.Log("Entro aqui");
            ContinuePlySelect.clickCount = 0;

            GameObject incrementButtonObject = GameObject.Find("MorePlayersButton");
            GameObject decrementButtonObject = GameObject.Find("LessPlayersButton");
            GameObject numberTextObject = GameObject.Find("NumPlayersText");

            if (incrementButtonObject != null)
            {
                incrementButton = incrementButtonObject.GetComponent<Button>();
                if (incrementButton != null)
                {
                    incrementButton.onClick.RemoveAllListeners();
                    incrementButton.onClick.AddListener(IncrementNumber);
                }
            }

            if (decrementButtonObject != null)
            {
                decrementButton = decrementButtonObject.GetComponent<Button>();
                if (decrementButton != null)
                {
                    decrementButton.onClick.RemoveAllListeners();
                    decrementButton.onClick.AddListener(DecrementNumber);
                }
            }

            if (numberTextObject != null)
            {
                numberText = numberTextObject.GetComponent<TextMeshProUGUI>();
                if (numberText != null)
                {
                    numberText.text = currentNumber.ToString();
                }
            }
        }
    }

    void IncrementNumber()
    {
        // Incrementar el número si es menor que 6
        if (currentNumber < 6)
        {
            currentNumber++;
            numberText.text = currentNumber.ToString();
        }
    }

    void DecrementNumber()
    {
        // Decrementar el número si es mayor que 1
        if (currentNumber > 1)
        {
            currentNumber--;
            numberText.text = currentNumber.ToString();
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}

