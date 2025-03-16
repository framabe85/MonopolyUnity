using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Vector3 offScreenPosition = new Vector3(-840, -600, 0);
    public Vector3 onScreenPosition = new Vector3(-840, -470, 0);
    public float speed;
    private bool isMouseOver = false;

    private void Update()
    {
        if (isMouseOver)
        {
            // Mover la tarjeta a la posición en pantalla
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, onScreenPosition, speed * Time.deltaTime);
        }
        else
        {
            // Mover la tarjeta a la posición fuera de pantalla
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, offScreenPosition, speed * Time.deltaTime);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isMouseOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMouseOver = false;
    }
}
