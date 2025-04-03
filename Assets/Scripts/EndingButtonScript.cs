using UnityEngine;
using UnityEngine.UI;
using TMPro; // Importa TMP

public class EndingButtonScript : MonoBehaviour
{
    public GameObject EndingPanel;

    private void Start()
    {
        // Busca el botón dentro del objeto TMP si no funciona con GetComponent<Button>()
        Button btn = GetComponentInChildren<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OpenEndingPanel);
        }
        else
        {
            Debug.LogError("No se encontró el botón en el objeto TMP");
        }
    }

    void OpenEndingPanel()
    {
        Debug.Log("Botón TMP presionado, activando panel...");
        EndingPanel.SetActive(true);
    }
}

