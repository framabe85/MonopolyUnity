using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class MostrarPuntuaciones : MonoBehaviour
{
    public Transform contenedor;
    public GameObject prefabTexto;

    void Start()
    {
        if (DatosPuntuaciones.nombres.Count == 0 || DatosPuntuaciones.felicidad.Count == 0)
        {
            Debug.LogWarning("No hay datos suficientes para mostrar el ranking.");
            return;
        }

        // filtramos por jugadores que tengan felicidad positiva
        List<(string nombre, int dinero, int felicidad)> ranking = new();

        for (int i = 0; i < DatosPuntuaciones.nombres.Count; i++)
        {
            if (DatosPuntuaciones.felicidad[i] > 0)
            {
                int dineroTotal = DatosPuntuaciones.puntos[i] + DatosPuntuaciones.inversion[i];

                ranking.Add((
                    DatosPuntuaciones.nombres[i],
                    dineroTotal,
                    DatosPuntuaciones.felicidad[i]
                ));
            }
        }

        if (ranking.Count == 0)
        {
            Debug.Log("No hay jugadores con felicidad positiva.");
            return;
        }

        // marcamos maximos
        float maxDinero = ranking.Max(p => p.dinero);
        float maxFelicidad = ranking.Max(p => p.felicidad);

        // calculamos el ranking
        var rankingFinal = ranking
            .Select(p =>
            {
                float porcentajeDinero = maxDinero > 0 ? (p.dinero / maxDinero) * 100f : 0f;
                float porcentajeFelicidad = maxFelicidad > 0 ? (p.felicidad / maxFelicidad) * 100f : 0f;
                float media = (porcentajeDinero + porcentajeFelicidad) / 2f;

                return (p.nombre, p.dinero, p.felicidad, media);
            })
            .OrderByDescending(p => p.media)
            .ToList();

        // se muestra el ranking
        
        for (int i = 0; i < rankingFinal.Count; i++)
        {
            GameObject textoGO = Instantiate(prefabTexto, contenedor);
            TextMeshProUGUI texto = textoGO.GetComponent<TextMeshProUGUI>();

            string posicion = $"{i + 1}.".PadLeft(3);
            string nombre = rankingFinal[i].nombre.PadRight(10);
            string dinero = $"{rankingFinal[i].dinero}€".PadLeft(6);
            string numFelicidad = $"{rankingFinal[i].felicidad}".PadLeft(2); // siempre ocupa 2 espacios
            string emoji = "😊 ";
            string porcentaje = $"{rankingFinal[i].media:F1}%".PadLeft(6);

            texto.text = $"<mspace=0.45em>{posicion} {nombre} {dinero} + {numFelicidad} {emoji} → </mspace><b>{porcentaje}</b>";
        }

    }
}

