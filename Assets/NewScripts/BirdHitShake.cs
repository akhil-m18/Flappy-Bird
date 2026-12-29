
using UnityEngine;
using System.Collections;

public class BirdHitShake : MonoBehaviour
{
    public float shakeDuration = 0.2f;
    public float shakeAngle = 18f;
    public float shakeSpeed = 35f;

    private Quaternion originalRotation;
    private Coroutine shakeCoroutine;

    void Awake()
    {
        originalRotation = transform.localRotation;
    }

    public void PlayShake()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float strength = Mathf.Lerp(
                shakeAngle, 0f, elapsed / shakeDuration
            );

            float angle = Mathf.Sin(elapsed * shakeSpeed) * strength;

            transform.localRotation =
                originalRotation * Quaternion.Euler(0f, 0f, angle);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localRotation = originalRotation;
        shakeCoroutine = null;
    }
}
