using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ExpandingText : MonoBehaviour
{
    [Tooltip("The time between each letter being written out to the player")]
    [SerializeField, Range(0, 1f)] private float timeBetweenLetters;

    [SerializeField] private Button button;
    public TextMeshProUGUI textObject { get; private set; }
    private float timer;
    private bool active;
    
    private void Start()
    {
        textObject = GetComponent<TextMeshProUGUI>();
        textObject.maxVisibleCharacters = 0;
        button.onClick.AddListener(ResetVisibleCharacters);
    }

    private void Update()
    {
        if (active)
        {
            timer += Time.deltaTime;
            RollOutText(timer);
            if (textObject.maxVisibleCharacters == textObject.text.Length)
            {
                active = false;
                timer = 0;
            }
        }
    }

    private void OnEnable()
    {
        StartShowingText();
    }

    private void StartShowingText()
    {
        timer = 0;
        active = true;
    }

    private void RollOutText(float t)
    {
        
        if (t >= timeBetweenLetters)
        {
            timer = 0;
            if (textObject.text[textObject.maxVisibleCharacters].Equals(' ') ||
                textObject.text[textObject.maxVisibleCharacters].Equals('"') &&
                textObject.maxVisibleCharacters != textObject.text.Length)
                textObject.maxVisibleCharacters++;
            textObject.maxVisibleCharacters++;
        }
    }
    
    public void ResetVisibleCharacters()
    {
        active = true;
        textObject.maxVisibleCharacters = 0;
        Debug.Log(active + " status of active");
        Debug.Log(textObject.maxVisibleCharacters + " amount of visibleCharacters");
    }
}
