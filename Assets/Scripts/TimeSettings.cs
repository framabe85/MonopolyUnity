using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimeSettings : MonoBehaviour
{
    public TMP_Dropdown tiempoDropdown;
    public TMP_InputField customTimeInput; // campo personalizado para ingresar tiempo en minutos
    public static float tiempoSeleccionado = 1800f;

    void Start()
    {
        tiempoDropdown.onValueChanged.AddListener(ActualizarTiempo);
        customTimeInput.onValueChanged.AddListener(ActualizarTiempoPersonalizado);
        ActualizarTiempo(tiempoDropdown.value);
    }

    void ActualizarTiempo(int index)
    {
        switch (index)
        {
            case 0: // 30 MIN
                tiempoSeleccionado = 1800f;
                customTimeInput.gameObject.SetActive(false);
                break;
            case 1: // 45 MIN
                tiempoSeleccionado = 2700f;
                customTimeInput.gameObject.SetActive(false);
                break;
            case 2: // PERSONALIZADO
                customTimeInput.gameObject.SetActive(true);
                break;

            default:
                tiempoSeleccionado = 1800f;
                customTimeInput.gameObject.SetActive(false);
                break;
        }
    }

    void ActualizarTiempoPersonalizado(string input)
    {
        if (float.TryParse(input, out float minutos))
        {
            minutos = Mathf.Clamp(minutos, 1f, 60f); // partida limitada entre 1 y 60 minutos
            tiempoSeleccionado = minutos * 60f;

            // Corrige el valor en el campo de entrada para que no se salga del rango
            customTimeInput.text = minutos.ToString("0");
        }
    }
}
