using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void LoadGameScene(string nombre)
    {
        SceneManager.LoadScene(nombre);
    }
}
