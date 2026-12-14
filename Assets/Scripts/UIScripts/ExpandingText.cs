using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ExpandingText : MonoBehaviour
{
    [Tooltip("The time between each letter being written out to the player")]
    [SerializeField, Range(0, 1f)] private float timeBetweenLetters;
    
    private TextMeshProUGUI text;
    private float timer;
    private bool active;
    
    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.maxVisibleCharacters = 0;
    }

    private void Update()
    {
        if (active)
        {
            timer += Time.deltaTime;
            RollOutText(timer);
            if (text.maxVisibleCharacters == text.text.Length)
                active = false;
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
            if (text.text[text.maxVisibleCharacters].Equals(' ') ||
                text.text[text.maxVisibleCharacters].Equals('"') &&
                text.maxVisibleCharacters != text.text.Length)
                text.maxVisibleCharacters++;
            text.maxVisibleCharacters++;
        }
    }

    public void ResetVisibleCharacters()
    {
        active = true;
        text.maxVisibleCharacters = 0;
    }

    public void Skip()
    {
        text.maxVisibleCharacters = text.text.Length;
        active = false;
    }
}
