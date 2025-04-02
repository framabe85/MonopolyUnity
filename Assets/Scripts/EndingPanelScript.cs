using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class EndingPanelScript : MonoBehaviour
{
    public static EndingPanelScript Instance { get; private set; }
    public Button EndingButton;
    public GameObject EndingPanel;
    public Button YesButton;
    public Button NoButton;

   

    void Start()
    {
        EndingButton.onClick.AddListener(ShowEndingPanel);
        YesButton.onClick.AddListener(YesButtonClicked);
        NoButton.onClick.AddListener(NoButtonClicked);
    }

    // Update is called once per frame
    public void ShowEndingPanel()
    {
        Instance.EndingPanel.SetActive(true);
    }

    public void YesButtonClicked()
    {
        Application.Quit();
    }

    public void NoButtonClicked()
    {
        EndingPanel.SetActive(false);
    }



}
