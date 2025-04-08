using UnityEngine;
using TMPro;

public class MostrarPuntuaciones : MonoBehaviour
{
    public Transform contenedor;
    public GameObject prefabTexto;

    void Start()
    {
        Debug.Log("Cargando puntuaciones...");

        if (DatosPuntuaciones.nombres.Count == 0)
        {
            Debug.LogWarning("No hay nombres cargados.");
        }

        for (int i = 0; i < DatosPuntuaciones.nombres.Count; i++)
        {
            Debug.Log($"Añadiendo {DatosPuntuaciones.nombres[i]} con {DatosPuntuaciones.puntos[i]}€");

            GameObject textoGO = Instantiate(prefabTexto, contenedor);
            TextMeshProUGUI texto = textoGO.GetComponent<TextMeshProUGUI>();
            texto.text = $"{i + 1}. {DatosPuntuaciones.nombres[i]}: {DatosPuntuaciones.puntos[i]}€";
        }
    }
}
