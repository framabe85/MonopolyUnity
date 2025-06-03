using UnityEngine;

public class InstructionsController : MonoBehaviour
{
    public GameObject[] panels;  // Asigna los 5 paneles aquí en orden
    private int currentIndex = 0;

    public void ShowPanel(int index)
    {
        for (int i = 0; i < panels.Length; i++)
            panels[i].SetActive(i == index);

        currentIndex = index;
    }

    public void NextPanel()
    {
        if (currentIndex < panels.Length - 1)
            ShowPanel(currentIndex + 1);
    }

    public void PrevPanel()
    {
        if (currentIndex > 0)
            ShowPanel(currentIndex - 1);
    }

    public void CloseCurrentPanel()
    {
        panels[currentIndex].SetActive(false);
    }

    public void OpenInstructions()
    {
        ShowPanel(0);
    }

}

