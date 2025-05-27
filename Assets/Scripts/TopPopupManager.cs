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

    private Queue<string> messageQueue = new Queue<string>();
    private bool isShowing = false;

    private Vector2 startPosition;
    private Vector2 showPosition;

    void Start()
    {
        showPosition = panelRect.anchoredPosition;
        startPosition = showPosition + new Vector2(0, -100);
    }

    // funcion para mostrar popup en gamemanager
    public void ShowPopup(string message)
    {
        messageQueue.Enqueue(message);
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
            string msg = messageQueue.Dequeue();
            popupText.text = msg;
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
}
