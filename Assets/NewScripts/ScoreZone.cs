using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private bool scored = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (scored) return;

        if (other.GetComponentInParent<Bird>() != null)
        {
            scored = true;

            GameManager.Instance.AddScore(1);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayScore();
        }
    }
}