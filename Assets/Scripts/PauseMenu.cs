using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance { get; private set; }
    public GameObject pauseMenuUI;
    public Button pauseButton;
    public Button continueButton;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject pauseMenuUIParent = GameObject.Find("PauseSystem");
        if (pauseMenuUIParent != null)
        {
            Transform pauseMenuUITransform = pauseMenuUIParent.transform.Find("PauseCard");
            if (pauseMenuUITransform != null)
            {
                pauseMenuUI = pauseMenuUITransform.gameObject;
                Transform continueButtonTransform = pauseMenuUITransform.Find("ContinueButton");
                if (continueButtonTransform != null)
                {
                    continueButton = continueButtonTransform.GetComponent<Button>();
                    // Asegurarse de que el botón mantiene su listener
                    if (continueButton != null)
                    {
                        continueButton.onClick.RemoveAllListeners();
                        continueButton.onClick.AddListener(Resume);
                    }
                }
            }
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene current)
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
    }

    void Start()
    {
        Instance.pauseButton.onClick.AddListener(Pause);
        Instance.continueButton.onClick.AddListener(Resume);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Resume()
    {
        // Solo desactivamos el PauseCard, manteniendo los botones intactos
        if (Instance.pauseMenuUI != null)
        {
            Instance.pauseMenuUI.SetActive(false);
            Time.timeScale = 1f;
            isPaused = false;
        }
    }

    public void Pause()
    {
        GameObject pauseMenuUIParent = GameObject.Find("PauseSystem");
        if (pauseMenuUIParent != null)
        {
            Transform pauseMenuUITransform = pauseMenuUIParent.transform.Find("PauseCard");
            if (pauseMenuUITransform != null)
            {
                Transform returnToMainMenuButtonTransform = pauseMenuUITransform.Find("ReturnToMainMenuButton");
                if (returnToMainMenuButtonTransform != null)
                {
                    GameObject returnToMainMenuButton = returnToMainMenuButtonTransform.gameObject;
                    string currentSceneName = SceneManager.GetActiveScene().name;

                    if (currentSceneName == "MoneypolyCajasol GameScene")
                    {
                        returnToMainMenuButton.SetActive(true);
                    }
                    else if (currentSceneName == "MainMenu")
                    {
                        returnToMainMenuButton.SetActive(false);
                    }
                }
            }
        }
        Instance.pauseMenuUI.SetActive(true);
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            Time.timeScale = 0f;
        }
        isPaused = true;
    }
}
