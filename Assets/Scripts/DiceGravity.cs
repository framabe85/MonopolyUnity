using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceGravity : MonoBehaviour
{
    private Rigidbody rb;
    public float disappearDelay = 5f;
    public bool isThrowing = false;
    private GameManager gameManager;
    private DiceSideCalculator _diceSideCalculator;
    private Vector3 initialPosition;
    public AudioSource audioSource;
    public List<AudioClip> collisionSounds;
    public float volumeScale = 1f;
    public float soundCooldown = 0.1f;
    private bool canPlaySound = true;
    private float force = 15f;
    private float maxForce = 40f;
    private float forceIncreaseRate = 5f;
    public static event System.Action OnDiceThrown = delegate { };
    private Vector3 rotationDirection;
    [SerializeField]
    private AudioSource audioSourceCharge;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        gameObject.SetActive(false);
        gameManager = GameManager.instance;
        initialPosition = transform.position;
        _diceSideCalculator = GetComponent<DiceSideCalculator>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && !isThrowing)
        {
            force = Mathf.Min(force + forceIncreaseRate * Time.deltaTime, maxForce);
            rb.isKinematic = true;
            float rotationIntensity = 25f; // Ajusta este valor según tus necesidades
            rotationDirection = new Vector3(
                Random.Range(-rotationIntensity, rotationIntensity),
                Random.Range(-rotationIntensity, rotationIntensity),
                Random.Range(-rotationIntensity, rotationIntensity)
            );
            Quaternion rotation = Quaternion.Euler(rotationDirection);
            rb.MoveRotation(rb.rotation * rotation);
            if (!audioSourceCharge.isPlaying)
            {
                audioSourceCharge.Play();
            }
        }
        else if (Input.GetKeyUp(KeyCode.Space) && !isThrowing)
        {
            if (!gameObject.activeSelf)
            {
                ActivarYLanzarDado();
            }
            audioSourceCharge.Stop();
            // Lanza el dado cuando se suelta la tecla espacio
            StartCoroutine(LanzarDado());
            force = 0f;
        }
    }

    public void ActivarYLanzarDado()
    {
        gameObject.SetActive(true);
    }

    // Corrutina para lanzar el dado
    private IEnumerator LanzarDado()
    {
        isThrowing = true;
        rb.isKinematic = false;
        Vector3 direccionAleatoria = new Vector3(Random.Range(-1f, 1f), -1, Random.Range(-1f, 1f)).normalized;
        rb.AddForce(direccionAleatoria * force, ForceMode.Impulse);
        Vector3 torque = Random.insideUnitSphere * Random.Range(1f, 3f);
        rb.AddTorque(torque, ForceMode.Impulse);
        OnDiceThrown?.Invoke(); // Dispara el evento OnDiceThrown
        yield return new WaitForSeconds(1f);
        float startTime = Time.time;
        yield return new WaitUntil(() => (Time.time - startTime >= 10f) || (rb.linearVelocity.magnitude < 0.01f && rb.angularVelocity.magnitude < 0.01f));
        yield return new WaitForSeconds(2.5f);
        int diceResult = _diceSideCalculator.GetNumberOnTopFace();
        gameManager.SetDiceResult(diceResult);
        ResetDicePosition();
        gameObject.SetActive(false);
        }

    // Función para restablecer la posición del dado
    private void ResetDicePosition()
    {
        transform.position = initialPosition;
    }

    //Función que reproduce los sonidos del dado a la hora de colisionar con otros objetos
    void OnCollisionEnter(Collision collision)
    {
        if (canPlaySound)
        {
            // Calcula el volumen basado en la velocidad del impacto
            float volume = rb.linearVelocity.magnitude * volumeScale;

            int index = Random.Range(0, collisionSounds.Count);
            AudioClip collisionSound = collisionSounds[index];
            // Reproduce el sonido de la colisión
            audioSource.PlayOneShot(collisionSound, volume);
            StartCoroutine(SoundCooldown());
        }
        IEnumerator SoundCooldown()
        {
            canPlaySound = false;
            yield return new WaitForSeconds(soundCooldown);
            canPlaySound = true;
        }     
    }
}
