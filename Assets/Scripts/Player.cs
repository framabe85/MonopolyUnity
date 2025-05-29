using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Player : MonoBehaviour
{
    public int Money { get; set; }
    public int Happiness { get; set; }
    public TextMeshProUGUI MoneyText;
    public TextMeshProUGUI HappinessText;
    private int regularJobBonus = 0; //si cae en casilla de trabajo y lo acepta
    private int turnsSinceBonus = 0;
    public string jobSource = ""; // "JobOffer1" o "JobOffer2"

    private int stepsSinceLastJobPay = 0;
    private int happinessLostThisCycle = 0;

    public Image iconTrabajo;
    public Image iconBici;
    public Image iconCiber;
    public Image iconSeguro;
    public Image iconFinan;

    public Color CardColor { get; set; }


    public string TeamName { get; set; }
    public float InvestmentAmount { get; set; } = 0;

    public void Initialize(int initialMoney, int initialHappiness)
    {
        Money = initialMoney;
        Happiness = initialHappiness;
        if (MoneyText != null) MoneyText.text = Money.ToString();
        if (HappinessText != null) HappinessText.text = Happiness.ToString();

        Color apagado = new Color(1, 1, 1, 0.25f);

        if (iconTrabajo != null) iconTrabajo.color = apagado;
        if (iconBici != null) iconBici.color = apagado;
        if (iconCiber != null) iconCiber.color = apagado;
        if (iconSeguro != null) iconSeguro.color = apagado;
        if (iconFinan != null) iconFinan.color = apagado;
    }

    void Update()
    {
        if (MoneyText != null) MoneyText.text = Money.ToString() + "€";
        if (HappinessText != null) HappinessText.text = Happiness.ToString();
    }

    public bool HasLost()
    {
        bool hasLost = Money <= 0;

        // Si el jugador ha perdido, mostrar la imagen
        if (hasLost)
        {
            // Obtener el índice del jugador
            int playerIndex = GameManager.instance.playersList.IndexOf(this);
            if (playerIndex >= 0 && playerIndex < GameManager.instance.lostImages.Count)
            {
                GameManager.instance.lostImages[playerIndex].gameObject.SetActive(true);
            }
        }

        return hasLost;
    }

    public void SetRegularJobBonus(int newBonus, string origin)
    {
        regularJobBonus = newBonus;
        jobSource = origin;
        turnsSinceBonus = 0;
    }

    public int GetRegularJobBonus()
    {
        return regularJobBonus;
    }

    public void ResetJobStepCounter()
    {
        stepsSinceLastJobPay = 0;
        happinessLostThisCycle = 0;
    }

    public int GetHappinessLostThisCycle()
    {
        return happinessLostThisCycle;
    }

    public void IncrementJobStepCounter()
    {
        stepsSinceLastJobPay++;
    }

    public bool ShouldLoseHappinessFromJob()
    {
        return stepsSinceLastJobPay % 2 == 0;
    }

    public void DecreaseHappinessFromJob()
    {
        Happiness -= 1;
        happinessLostThisCycle += 1;
    }

    public bool HasRegularJob()
    {
        return regularJobBonus > 0;
    }

    public void ReceiveInitialHalfJobPayment()
    {
        int halfPay = regularJobBonus / 2;
        Money += halfPay;
        Debug.Log("Cobro inicial por aceptar trabajo: " + halfPay + "€");
    }


    public void ProcessTurn()
    {
        if (regularJobBonus > 0)
        {
            turnsSinceBonus++;
            if (turnsSinceBonus >= 3)
            {
                Money += regularJobBonus;
                turnsSinceBonus = 0;
                Debug.Log($"Bonus de {regularJobBonus}€ por trabajo");
            }
        }
    }

   


}
