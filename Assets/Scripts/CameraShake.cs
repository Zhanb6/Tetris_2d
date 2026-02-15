using UnityEngine;
using System.Collections;

/// <summary>
/// Camera shake effect for visual feedback
/// Called when lines are cleared or game over occurs
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 originalPosition;
    private bool isShaking = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        originalPosition = transform.localPosition;
    }

    /// <summary>
    /// Shake the camera with specified intensity and duration
    /// </summary>
    /// <param name="duration">How long the shake lasts</param>
    /// <param name="magnitude">How intense the shake is</param>
    public void Shake(float duration = 0.2f, float magnitude = 0.1f)
    {
        if (!isShaking)
        {
            StartCoroutine(DoShake(duration, magnitude));
        }
    }

    private IEnumerator DoShake(float duration, float magnitude)
    {
        isShaking = true;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalPosition + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Return to original position
        transform.localPosition = originalPosition;
        isShaking = false;
    }

    /// <summary>
    /// Small shake for line clears
    /// </summary>
    public void ShakeLight()
    {
        Shake(0.15f, 0.08f);
    }

    /// <summary>
    /// Medium shake for multiple line clears
    /// </summary>
    public void ShakeMedium()
    {
        Shake(0.25f, 0.15f);
    }

    /// <summary>
    /// Heavy shake for game over
    /// </summary>
    public void ShakeHeavy()
    {
        Shake(0.4f, 0.25f);
    }
}
