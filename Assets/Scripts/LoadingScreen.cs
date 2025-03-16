using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    public static string NextScene; // La próxima escena a cargar

    // Iniciar la carga de la próxima escena
    void Start()
    {
        if (string.IsNullOrEmpty(NextScene))
        {
            NextScene = "MainMenu";
        }

        StartCoroutine(LoadNextSceneAsync());
    }

    // Cargar la próxima escena en segundo plano
    IEnumerator LoadNextSceneAsync()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(NextScene);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            yield return null;
        }
        
        yield return new WaitForSeconds(1); //Para hacer el efecto de carga menos brusco
        operation.allowSceneActivation = true;
    }

    // Iniciar la carga de una nueva escena
    public static void LoadScene(string sceneName)
    {
        NextScene = sceneName;
        SceneManager.LoadScene("LoadingScreen");
    }
}