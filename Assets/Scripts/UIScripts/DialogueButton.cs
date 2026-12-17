using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class DialogueButton : MonoBehaviour
{
    [SerializeField] private Dialogue dialogueObject;
    
    private Button button;
    private TMPro.TextMeshProUGUI textBox;
    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        textBox = dialogueObject.GetTextBox();
        button.onClick.AddListener(ButtonPress);
    }
    
    private void ButtonPress()
    {
        textBox = dialogueObject.GetTextBox();
        int currentVisibleChars = dialogueObject.GetTextBox().maxVisibleCharacters;
        if (currentVisibleChars < textBox.text.Length)
        {
            textBox.maxVisibleCharacters = textBox.text.Length;
        }
        else
        {
            dialogueObject.NextDialogue();
        }
    }
}
