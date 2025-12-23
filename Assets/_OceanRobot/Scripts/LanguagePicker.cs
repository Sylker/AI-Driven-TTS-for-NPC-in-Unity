using UnityEngine;

public class LanguagePicker : MonoBehaviour
{
    public SpeechConfig speechConfig;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ChangeLanguage(SpeechConfig.Language newLanguage)
    {
        speechConfig.language = newLanguage;
        Debug.Log("Language changed to: " + newLanguage);
        // Next speech operation will use the new language
    }

    // On a dropdown or toggle
    public void OnLanguageDropdownChanged(int index)
    {
        SpeechConfig.Language selected = (SpeechConfig.Language)index;
        ChangeLanguage(selected);
    }
}
