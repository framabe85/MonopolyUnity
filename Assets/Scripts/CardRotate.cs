using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class CardRotate : MonoBehaviour
{
    public GameObject cardBack;
    public GameObject cardFront;

    public bool isFlipping;
    public Button goBackButton;
    public Button turnButton;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cardBack.SetActive(false);
        isFlipping = false;
        

    }

    // Update is called once per frame
        

    public void StartFlip()
    {
        StartCoroutine(SmoothFlip());
    }



    private IEnumerator SmoothFlip()
    {
        isFlipping = true;

        float duration = 0.8f;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float angle = Mathf.Lerp(0, 90, elapsedTime / duration);
            cardFront.transform.localRotation = Quaternion.Euler(0, angle, 0);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        cardFront.transform.localRotation = Quaternion.Euler(0, 90, 0);
 
        elapsedTime = 0f;
        yield return new WaitForSeconds(0.1f);
        Debug.Log("Activando cardBack...");
        cardFront.SetActive(false);
        cardBack.SetActive(true);
        

        while (elapsedTime < duration)
        {
            float angle = Mathf.Lerp(0, -90, elapsedTime / duration);
            cardBack.transform.localRotation = Quaternion.Euler(0, angle, 0);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        cardBack.transform.localRotation = Quaternion.Euler(0, 0, 0);
        isFlipping = false;
    }
}
