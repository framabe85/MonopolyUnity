using UnityEngine;
using TMPro;

public class DifficultyManager : MonoBehaviour
{
    public TMP_Dropdown difficultyDropdown;

    void Start()
    {
        // Cargar dificultad guardada
        int savedDifficulty = PlayerPrefs.GetInt("GameDifficulty", 1);
        difficultyDropdown.value = savedDifficulty;
    }

    public void OnDifficultyChanged(int value)
    {
        Debug.Log("Dificultad cambiada a: " + value);
        PlayerPrefs.SetInt("GameDifficulty", value);
        PlayerPrefs.Save();
    }
}