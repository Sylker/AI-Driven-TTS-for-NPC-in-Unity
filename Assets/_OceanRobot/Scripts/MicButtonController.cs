using UnityEngine;

public class MicButtonController : MonoBehaviour
{
    [SerializeField] private OceanRobot oceanRobot;
    [SerializeField] private SpeechToText speechToText;
    [SerializeField] private TextToSpeech textToSpeech;
    [SerializeField] private GameObject micButton;
    [SerializeField] private GameObject recordingIcon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        oceanRobot.OnStopTalking += Reset;
        speechToText.OnStopListening += StopRecording; 
        speechToText.OnTranscript += TextToVoice;
    }

    public void Record ()
    {
        speechToText.StartListening();
        micButton.SetActive(false);
        recordingIcon.SetActive(true);
    }

    public void StopRecording()
    {
        recordingIcon.SetActive(false);
    }

    void TextToVoice (string transcription)
    {
        textToSpeech.AskQuestion(transcription);
    }

    public void Reset ()
    {
        micButton.SetActive(true);
        recordingIcon.SetActive(false);
    }
}
