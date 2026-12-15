using System;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI textBox;
    [SerializeField] private Button nextButton;
    [SerializeField] List<string> dialogue;

    [Header("Default text button")] [SerializeField]
    private string defaultButtonText;
    [Header("Text for last button")] 
    [SerializeField] private string lastButtonText;
    [Header("Events")]
    [SerializeField] private UnityEvent onStartDialogue;
    [SerializeField] private UnityEvent onEndDialogue;
    private int currentIndex = -1;
    private ExpandingText expanding;
    private void OnEnable()
    {
        expanding = textBox.GetComponent<ExpandingText>();
        if (expanding != null)
            nextButton.onClick.AddListener(FillText);
    }
    
    public void NextDialogue()
    {
        // If dialogue wasn't started: run the onStartDialogue-event, and add this dialogue to the Next-Button
        if (currentIndex < 0)
        {
            onStartDialogue?.Invoke();
            nextButton?.onClick.AddListener(NextDialogue);
        }
        
        // Move to the next item in the list of dialogue-lines
        currentIndex++;
        // If we're not at the end of the list yet: update text in text-box
        if (currentIndex < dialogue.Count)
        {
            textBox.text = dialogue[currentIndex];
            if (currentIndex == 0)
            {
                TMPro.TextMeshProUGUI buttonText = nextButton.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                buttonText.text = defaultButtonText;
            }
            if (currentIndex == dialogue.Count - 1)
            {
                TMPro.TextMeshProUGUI buttonText = nextButton.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                buttonText.text = lastButtonText;
            }
        }
        // If we are at the end of the list: run the onEndDialogue-event, reset the index (so that the dialogue can be restarted) and remove this dialog from the next-button
        else
        {
            textBox.text = "";
            onEndDialogue?.Invoke();
            currentIndex = -1;
            nextButton?.onClick.RemoveListener(NextDialogue);
        }
    }

    private void FillText()
    {
        expanding.Skip();
    }
}