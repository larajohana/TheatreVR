using UnityEngine;
using TMPro;
using Meta.WitAi.Dictation;
using Meta.WitAi.Events;

public class DictationManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WitDictation _witDictation;
    [SerializeField] private TMP_Text _transcriptionText;
    
    private void OnEnable()
    {
        // Connect via VoiceEvents
        _witDictation.VoiceEvents.OnStartListening.AddListener(OnStartListening);
        _witDictation.VoiceEvents.OnStoppedListening.AddListener(OnStoppedListening);
        _witDictation.VoiceEvents.OnPartialTranscription.AddListener(OnPartialTranscription);
        _witDictation.VoiceEvents.OnFullTranscription.AddListener(OnFullTranscription);
    }

    private void OnDisable()
    {
        // Disconnect events
        _witDictation.VoiceEvents.OnStartListening.RemoveListener(OnStartListening);
        _witDictation.VoiceEvents.OnStoppedListening.RemoveListener(OnStoppedListening);
        _witDictation.VoiceEvents.OnPartialTranscription.RemoveListener(OnPartialTranscription);
        _witDictation.VoiceEvents.OnFullTranscription.RemoveListener(OnFullTranscription);
    }

    private void OnStartListening()
    {
        _transcriptionText.text = "Listening...";
    }

    private void OnStoppedListening()
    {
        if (string.IsNullOrEmpty(_transcriptionText.text)) 
        {
            _transcriptionText.text = "Processing...";
        }
    }

    private void OnPartialTranscription(string text)
    {
        _transcriptionText.text = text;
    }

    private void OnFullTranscription(string text)
    {
        _transcriptionText.text = text;
    }
}