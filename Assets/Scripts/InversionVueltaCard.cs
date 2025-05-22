using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InversionVueltaCard : MonoBehaviour
{
    public GameObject panel;
    public Button botonAumentar;
    public Button botonReducir;
    public Button botonNoInvertir;
    //public Text textoInversion;
    public TMP_InputField textoInversion;

    private int inversionActual = 0;
    private int pasoInversion = 10;
    private Player jugadorActual;
    private System.Action callbackAlCerrar;
    public TMP_Text nombreJugadorText;
    public TMP_Text validadorTexto;



    private void Start()
    {
        panel.SetActive(false); // Ocultamos al principio

        // Asignar los botones
        botonAumentar.onClick.AddListener(AumentarInversion);
        botonReducir.onClick.AddListener(ReducirInversion);
        botonNoInvertir.onClick.AddListener(CancelarInversion);
        textoInversion.onValueChanged.AddListener(delegate { ValidarCantidad(); });
       

    }




    public void MostrarPanel(Player jugador, System.Action callback)
    {
        jugadorActual = jugador;
        nombreJugadorText.text = jugador.TeamName;

        callbackAlCerrar = callback;
        
        panel.SetActive(true);
        textoInversion.text = ""; // resetear campo
        validadorTexto.text = "";
        textoInversion.Select();
        textoInversion.ActivateInputField();

    }
   
    void AumentarInversion()
    {
        if (jugadorActual == null) return;

        string texto = textoInversion.text;
        if (int.TryParse(texto, out int cantidad))
        {
            int maximo = Mathf.FloorToInt(jugadorActual.Money * 0.2f);

            if (cantidad > 0 && cantidad <= maximo)
            {
                jugadorActual.Money -= cantidad;
                jugadorActual.InvestmentAmount += cantidad;

                GameManager.instance.investmentCard.UpdatePlayerCard(jugadorActual);

                panel.SetActive(false);
                callbackAlCerrar?.Invoke();
            }
            // Si es inválido, simplemente no hacemos nada
        }
        // Si no es un número, tampoco hacemos nada
    }


    void ReducirInversion()
    {
        if (jugadorActual == null) return;

        string texto = textoInversion.text;
        if (int.TryParse(texto, out int cantidad))
        {
            if (cantidad > 0)
            {
                if (cantidad <= jugadorActual.InvestmentAmount)
                {
                    jugadorActual.Money += cantidad;
                    jugadorActual.InvestmentAmount -= cantidad;

                    GameManager.instance.investmentCard.UpdatePlayerCard(jugadorActual);

                    Debug.Log($"{jugadorActual.TeamName} reduce su inversión en {cantidad}€.");

                    //validadorTexto.text = "✅ Reducción realizada";
                    //validadorTexto.color = Color.green;

                    panel.SetActive(false);
                    callbackAlCerrar?.Invoke();
                }
                else
                {
                    validadorTexto.text = $"Solo puedes reducir hasta lo invertido";
                    validadorTexto.color = Color.red;
                }
            }
            else
            {
                validadorTexto.text = "Introduce una cantidad mayor que cero";
                validadorTexto.color = Color.red;
            }
        }
        else
        {
            validadorTexto.text = "Introduce una cantidad válida";
            validadorTexto.color = Color.red;
        }
    }



    void CancelarInversion()
    {
        Debug.Log($"{jugadorActual.TeamName} decidió no invertir.");
        panel.SetActive(false);
        callbackAlCerrar?.Invoke();
    }


    void ActualizarTexto()
    {
        textoInversion.text = "Inversión: $" + inversionActual;
    }

    void ValidarCantidad()
    {
        if (jugadorActual == null) return;

        string texto = textoInversion.text;

        if (int.TryParse(texto, out int cantidad))
        {
            if (cantidad == 0)
            {
                validadorTexto.text = "No puedes invertir ni reducir 0€";
                validadorTexto.color = Color.red;
                //botonAumentar.interactable = false;
                //botonReducir.interactable = false;
                return;
            }
            int maximo = Mathf.FloorToInt(jugadorActual.Money * 0.2f);
            if (cantidad > 0 && cantidad <= maximo)
            {
                validadorTexto.text = $"Inversión válida";
                validadorTexto.color = Color.green;
            }
            else
            {
                validadorTexto.text = $"No puedes invertir más del 20% del saldo";
                validadorTexto.color = Color.red;
            }
        }
        else
        {
            validadorTexto.text = "Introduce una cantidad válida";
            validadorTexto.color = Color.red;
        }
    }

}