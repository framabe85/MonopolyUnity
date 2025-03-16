using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceBackground : MonoBehaviour
{
    
    public AudioSource audioSource;

    void Start()
    {
        StartCoroutine(PlaySoundRandomly());
    }

    // Reproduce el sonido aleatorio de alguien tirando dados de 10 a 30 segundos
    private IEnumerator PlaySoundRandomly()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(10, 31));
            audioSource.Play();
        }
    }
}
