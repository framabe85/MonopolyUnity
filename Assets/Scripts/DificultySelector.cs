using TMPro;
using System;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;

public class DificultySelector : MonoBehaviour
{
    public static DificultySelector Instance { get; private set; }

    public TMP_Dropdown myDropdown; // Referencia al Dropdown en el Inspector
    public int selectedIndex;  // Índice seleccionado en el Dropdown
    public string selectedText; // Texto seleccionado en el Dropdown

    public int initMout;  //capital inicial segun la dificultad
    public int initHappines;  //felicidad inical segun la dificultad
    
    
    
    void Start()
    {    
        

        // Verificar si el Dropdown está asignado
        if (myDropdown != null)
        {
            // Añadir listener para detectar cambios en el Dropdown
            myDropdown.onValueChanged.AddListener(delegate {
                DropdownValueChanged(myDropdown.value);
            });
        }
        else
        {
            Debug.LogError("¡El Dropdown no está asignado! Arrastra el componente en el Inspector.");
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this; // Asignar la instancia Singleton
        }
        else
        {
            Debug.LogWarning("Ya existe una instancia de DifficultySelector. Eliminando duplicado.");
            Destroy(gameObject); // Evitar duplicados
        }
    }

    public void DropdownValueChanged(int index)
    {
        // Verificar que el índice sea válido
        if (myDropdown != null && index >= 0 && index < myDropdown.options.Count)
        {
            // Actualizar índice y texto seleccionado
            selectedIndex = index;
            selectedText = myDropdown.options[index].text;
            DificultyParams(selectedText);
            // Imprimir en consola
            Debug.Log("Has seleccionado: " + selectedText);
        }
        else
        {
            Debug.LogError("Índice inválido o Dropdown no asignado.");
        }
    }

    //private void Update()
    //{
    //    // Evitar errores llamando a imprimeResultado solo si myDropdown no es null
    //    if (myDropdown != null && selectedIndex >= 0 && selectedIndex < myDropdown.options.Count)
    //    {
           
    //        DificultyParams(selectedIndex);//llamamos a la funcion que asigna las consecuencias de la dificultad

    //    }
    //}

    


    public void DificultyParams(string text)
    {
        switch (text)
        {
            case "FACIL":
                this.initMout = 6000;
                this.initHappines = 1000;
                break;
            case "MEDIO":
                this.initMout = 3000;
                this.initHappines = 500;
                break;
            case "DIFICIL":
                this.initMout = 1000;
                this.initHappines = 100;
                break;
            
            default:
                this.initMout = 6000;
                this.initHappines = 1000;
                break;
        }
    }

    
}
