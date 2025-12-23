using System;
using UnityEngine;
using System.Collections;

public class OceanRobot : MonoBehaviour
{
    [SerializeField] private bool wellcomeMessage;
    [SerializeField] private GameObject soundWaves;

    private Animator animator;
    private AudioSource audioSource;
    private TextToSpeech textToSpeech;

    public event Action OnStopTalking;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TryGetComponent(out animator);
        TryGetComponent(out audioSource);
        TryGetComponent(out textToSpeech);
        
        textToSpeech.OnComplete += Talk;

        // Hello World
        if (wellcomeMessage)
            textToSpeech.AskQuestion("Crie uma frase de boas vindas");
    }

    public void Talk (AudioClip clip)
    {
        StartCoroutine(StartTalking(clip));
    }

    IEnumerator StartTalking (AudioClip clip)
    {
        audioSource.clip = clip;
        animator.SetBool("Talking", true);
        yield return new WaitForSeconds(.5f);
        audioSource.Play();
        soundWaves.SetActive(true);

        yield return new WaitForSeconds(clip.length);

        StopTalking();
    }

    public void StopTalking ()
    {
        animator.SetBool("Talking", false);
        soundWaves.SetActive(false);
        OnStopTalking?.Invoke();
    }

    private void OnDestroy()
    {
        textToSpeech.OnComplete -= Talk;
    }
}