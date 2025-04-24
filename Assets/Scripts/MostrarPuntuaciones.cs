using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class MostrarPuntuaciones : MonoBehaviour
{
    public Transform contenedor;
    public GameObject prefabTexto;

    void Start()
    {

        // mostrar puntuaciones de manera normal 

        /*if (DatosPuntuaciones.nombres.Count == 0)
        {
            Debug.LogWarning("No hay nombres cargados.");
        }

        for (int i = 0; i < DatosPuntuaciones.nombres.Count; i++)
        {
            Debug.Log($"Añadiendo {DatosPuntuaciones.nombres[i]} con {DatosPuntuaciones.puntos[i]}€ y {DatosPuntuaciones.felicidad[i]}");

            GameObject textoGO = Instantiate(prefabTexto, contenedor);
            TextMeshProUGUI texto = textoGO.GetComponent<TextMeshProUGUI>();
            texto.text = $"{i + 1}. {DatosPuntuaciones.nombres[i]}: {DatosPuntuaciones.puntos[i]}€ - {DatosPuntuaciones.felicidad[i]}";
        }*/



        // mostrar puntuaciones ordenadas por dinero y felicidad

        if (DatosPuntuaciones.nombres.Count == 0 || DatosPuntuaciones.felicidad.Count == 0)
        {
            Debug.LogWarning("No hay datos suficientes para mostrar el ranking.");
            return;
        }

        // lista combinada
        List<(string nombre, int dinero, int felicidad)> ranking = new();

        for (int i = 0; i < DatosPuntuaciones.nombres.Count; i++)
        {
            ranking.Add((
                DatosPuntuaciones.nombres[i],
                DatosPuntuaciones.puntos[i],
                DatosPuntuaciones.felicidad[i]
            ));
        }

        // ordenar la lista por dinero y felicidad
        ranking.Sort((a, b) =>
        {
            int totalA = a.dinero + a.felicidad;
            int totalB = b.dinero + b.felicidad;
            return totalB.CompareTo(totalA);
        });

        // muestra el ranking ordenado
        for (int i = 0; i < ranking.Count; i++)
        {
            GameObject textoGO = Instantiate(prefabTexto, contenedor);
            TextMeshProUGUI texto = textoGO.GetComponent<TextMeshProUGUI>();

            int total = ranking[i].dinero + ranking[i].felicidad;
            texto.text = $"{i + 1}. {ranking[i].nombre} - {ranking[i].dinero}€ + {ranking[i].felicidad}F = <b>{total}</b>";
        }
    }
}

