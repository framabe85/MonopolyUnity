using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TopPopupManager : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI popupText;
    public CanvasGroup canvasGroup;
    public RectTransform panelRect;
    public AudioSource audioSource;
    public AudioClip cashSound;
    private bool hasPlayedCashSound = false;

    private class PopupData
    {
        public string message;
        public Color backgroundColor;

        public PopupData(string msg, Color bg)
        {
            message = msg;
            backgroundColor = bg;
        }
    }

    private Queue<PopupData> messageQueue = new Queue<PopupData>();

    private bool isShowing = false;

    private Vector2 startPosition;
    private Vector2 showPosition;

    void Start()
    {
        showPosition = panelRect.anchoredPosition;
        startPosition = showPosition + new Vector2(0, -100);
    }

    // funcion para mostrar popup en gamemanager
    public void ShowPopup(string message, Color backgroundColor)
    {
        messageQueue.Enqueue(new PopupData(message, backgroundColor));
        if (!isShowing)
        {
            StartCoroutine(ProcessQueue());
        }
    }

    // cola para los popups y transiciones
    private IEnumerator ProcessQueue()
    {
        isShowing = true;

        while (messageQueue.Count > 0)
        {
            PopupData data = messageQueue.Dequeue();
            popupText.text = data.message;

            if (!hasPlayedCashSound && cashSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(cashSound);
                hasPlayedCashSound = true;
            }

            panel.GetComponent<UnityEngine.UI.Image>().color = data.backgroundColor;
            popupText.color = (data.backgroundColor.grayscale < 0.5f) ? Color.white : Color.black;

            panel.SetActive(true);
            canvasGroup.alpha = 0;
            panelRect.anchoredPosition = startPosition;

            // transiciones de entrada
            float t = 0;
            while (t < 1)
            {
                t += Time.deltaTime * 2f;
                canvasGroup.alpha = Mathf.Lerp(0, 1, t);
                panelRect.anchoredPosition = Vector2.Lerp(startPosition, showPosition, t);
                yield return null;
            }

            yield return new WaitForSeconds(3f);

            // transicioness de salida
            t = 0;
            while (t < 1)
            {
                t += Time.deltaTime * 2f;
                canvasGroup.alpha = Mathf.Lerp(1, 0, t);
                panelRect.anchoredPosition = Vector2.Lerp(showPosition, startPosition, t);
                yield return null;
            }

            panel.SetActive(false);
            yield return new WaitForSeconds(0.2f);
        }

        isShowing = false;
    }

    private bool cashSoundLock = false;

    public void PlayCashSoundOnce()
    {
        if (!cashSoundLock && audioSource != null && cashSound != null)
        {
            audioSource.PlayOneShot(cashSound);
            cashSoundLock = true;

            // desbloquear para futuros cobros tras pequeña pausa opcional
            StartCoroutine(ResetCashSoundLock());
        }
    }

    private IEnumerator ResetCashSoundLock()
    {
        yield return new WaitForSeconds(1f); // espera por si hay varios mensajes
        cashSoundLock = false;
    }

}
