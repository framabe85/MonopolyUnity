using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayScript : MonoBehaviour
{
    public Button playButton;
    public string sceneToLoad;

    void Start()
    {
        // Asignar la función OnPlayButtonClick al evento onClick del botón de jugar
        playButton.onClick.AddListener(OnPlayButtonClick);
    }

    // Esta función se llamará cuando se haga clic en el botón de jugar
    void OnPlayButtonClick()
    {
        Time.timeScale = 1;
        GameObject pauseMenuUIParent = GameObject.Find("PauseSystem");
        if (pauseMenuUIParent != null)
        {
            Transform pauseMenuUITransform = pauseMenuUIParent.transform.Find("PauseCard");
            if (pauseMenuUITransform != null)
            {
                pauseMenuUITransform.gameObject.SetActive(false);
            }
        }
        LoadingScreen.LoadScene(sceneToLoad);
    }
}