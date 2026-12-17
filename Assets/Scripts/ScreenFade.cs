using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ScreenFade : MonoBehaviour
{
    [SerializeField] private float duration;
    
    [Header("Set if scene should NOT fade in")]
    [SerializeField] private bool shouldNotFadeIn;
    
    private SpriteRenderer spriteRenderer;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (shouldNotFadeIn)
        {
            return;
        }
        Fade(true);
    }

    public void Fade(bool fadeIn)
    {
        StartCoroutine(fadeIn ? FadeScreen(0) : FadeScreen(1));
    }
    IEnumerator FadeScreen(float targetAlpha)
    {
        float fadeSpeed = 1 / duration;
        while (Mathf.Abs(spriteRenderer.color.a - targetAlpha) > 0.001f)
        {
            spriteRenderer.color = new Color(
                spriteRenderer.color.r,
                spriteRenderer.color.g,
                spriteRenderer.color.b,
                Mathf.MoveTowards(spriteRenderer.color.a, targetAlpha, fadeSpeed * Time.deltaTime));
            yield return null;
        }
        
    }
    
}
