using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicJukebox : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip firstSong;
    public AudioClip secondSong;

    void Start()
    {
        StartCoroutine(PlaySongs());
    }

    //Esto te proporciona una playlist que va cambiando entre canciones, es posible extenderlo o cambiarlo como se quiera
    private IEnumerator PlaySongs()
    {
        while (true)
        {
            audioSource.clip = firstSong;
            audioSource.Play();
            yield return new WaitForSeconds(firstSong.length + 1);

            audioSource.clip = secondSong;
            audioSource.Play();
            yield return new WaitForSeconds(secondSong.length + 1);
        }
    }
}
