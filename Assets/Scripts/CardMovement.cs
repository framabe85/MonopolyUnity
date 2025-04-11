using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class CardMovement : MonoBehaviour
{
    public GameObject cardBack;
    public GameObject cardFront;
    public bool isFlipping;
  

    private void Start()
    {
        cardBack.SetActive(false);
        isFlipping = false;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isFlipping)
        {
            StartFlip();
        }
       
    }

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
        cardBack.SetActive(true);
        elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float angle = Mathf.Lerp(-90, 0, elapsedTime / duration);
            cardBack.transform.localRotation = Quaternion.Euler(0, angle, 0);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        cardBack.transform.localRotation = Quaternion.Euler(0, 0, 0);
        cardFront.SetActive(false);
        isFlipping = false;
    }



    

}
   




