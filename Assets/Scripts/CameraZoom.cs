using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public GameManager gameManager;
    private float zoom;
    private float zoomMultiplier = 4f;
    private float minZoom =30f;
    private float maxZoom = 90f;
    private float velocity =0f;
    private float smoothTime = 0.25f;
    private bool isReturning = false;
    [SerializeField] private Camera cam;
    [SerializeField] private GameObject dice;
    [SerializeField] private Rigidbody diceRB;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    List<GameObject> activeCards = new List<GameObject>();
    private bool diceThrown = false;
    void Start()
    {
        zoom = cam.fieldOfView;
        originalPosition = cam.transform.position;
        originalRotation = cam.transform.rotation;
        DiceGravity.OnDiceThrown += () => diceThrown = true;
    }

    void Update()
    {
        if (diceThrown && dice.activeInHierarchy && diceRB.linearVelocity.magnitude < 0.01f && dice.GetComponent<DiceGravity>().isThrowing)  // Si el dado existe y se ha detenido
        {
            cam.cullingMask &= ~(1 << LayerMask.NameToLayer("InvisibleToCamera"));
            float scroll = 0.05f;
            zoom -= scroll * zoomMultiplier;
            zoom = Mathf.Clamp(zoom, minZoom, maxZoom);
            cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, zoom, ref velocity, smoothTime);
            cam.transform.LookAt(diceRB.transform.position);
            isReturning = false;
            if (cam.fieldOfView == zoom) // Si la cámara ha terminado de hacer zoom
            {
                diceThrown = false;
            }
        }
        else if (!isReturning)  // Si el dado no existe o está en movimiento
        {
            StartCoroutine(ReturnToOriginalPosition());
            cam.cullingMask |= (1 << LayerMask.NameToLayer("InvisibleToCamera"));
        }
    }

    // Esto es para hacer la transicion más suave y que vuelva a la ubicación global original
    IEnumerator ReturnToOriginalPosition()
    {
        isReturning = true;
        yield return new WaitForSeconds(0.05f);  
        cam.transform.position = originalPosition;
        cam.transform.rotation = originalRotation;
        cam.fieldOfView = 60f;
    }
}
