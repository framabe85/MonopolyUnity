using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimeSettings : MonoBehaviour
{
    public TMP_Dropdown tiempoDropdown;
    public static float tiempoSeleccionado = 1800f; // 30 minutos valor por defecto

    void Start()
    {
        // aseguramos que el listener no se añada varias veces
        tiempoDropdown.onValueChanged.AddListener(ActualizarTiempo);
        ActualizarTiempo(tiempoDropdown.value);
    }

    void ActualizarTiempo(int index)
    {
        switch (index)
        {
            case 0: // 15 MIN
                tiempoSeleccionado = 900f;
                break;
            case 1: // 30 MIN
                tiempoSeleccionado = 1800f;
                break;
            case 2: // 60 MIN
                tiempoSeleccionado = 2700f;
                break;
            default:
                tiempoSeleccionado = 1800f;
                break;
        }
    }
}
