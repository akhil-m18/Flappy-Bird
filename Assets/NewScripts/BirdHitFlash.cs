
using UnityEngine;
using System.Collections;

public class BirdHitFlash : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    public void PlayFlash()
    {
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        spriteRenderer.color = Color.cyan;

        yield return new WaitForSecondsRealtime(0.1f);

        spriteRenderer.color = originalColor;
    }
}
