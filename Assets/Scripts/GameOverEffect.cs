using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Visual effects for Game Over screen
/// Adds fade-in and screen flash effects
/// </summary>
public class GameOverEffect : MonoBehaviour
{
    public Image fadeImage; // Black overlay image for fade effect
    public float fadeDuration = 1.0f;
    
    private void Start()
    {
        // Ensure fade image is transparent at start
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Fade to black effect
    /// </summary>
    public void FadeToBlack()
    {
        if (fadeImage != null)
        {
            StartCoroutine(FadeCoroutine(0f, 0.7f, fadeDuration));
        }
    }

    /// <summary>
    /// Flash effect for impact
    /// </summary>
    public void FlashScreen()
    {
        if (fadeImage != null)
        {
            StartCoroutine(FlashCoroutine());
        }
    }

    private IEnumerator FadeCoroutine(float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        Color c = fadeImage.color;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Use unscaled for pause compatibility
            c.a = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            fadeImage.color = c;
            yield return null;
        }

        c.a = endAlpha;
        fadeImage.color = c;
    }

    private IEnumerator FlashCoroutine()
    {
        Color c = fadeImage.color;
        
        // Quick flash to white
        c = Color.white;
        c.a = 0.8f;
        fadeImage.color = c;
        
        yield return new WaitForSecondsRealtime(0.1f);
        
        // Fade out
        float elapsed = 0f;
        float duration = 0.3f;
        
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(0.8f, 0f, elapsed / duration);
            fadeImage.color = c;
            yield return null;
        }
        
        c.a = 0f;
        fadeImage.color = c;
    }

    /// <summary>
    /// Play full game over effect sequence
    /// </summary>
    public void PlayGameOverSequence()
    {
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        // Flash
        FlashScreen();
        yield return new WaitForSecondsRealtime(0.4f);
        
        // Fade to dark
        FadeToBlack();
    }
}
