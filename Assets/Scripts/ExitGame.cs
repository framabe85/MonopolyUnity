using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitGame : MonoBehaviour
{
    public Button exitButton;
    void Start()
    {
        exitButton.onClick.AddListener(ExitGameApp);
    }

    public void ExitGameApp()
    {
        Application.Quit();
    }
}
