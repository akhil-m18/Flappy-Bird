
using UnityEngine;

public class BirdRotation : MonoBehaviour
{
    public float rotationSpeed = 8f;
    public float maxUpAngle = 25f;
    public float maxDownAngle = -60f;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponentInParent<Rigidbody2D>();
    }

    void Update()
    {
        if (rb == null) return;

        float targetAngle;

        if (rb.linearVelocity.y > 0)
        {
            targetAngle = maxUpAngle;
        }
        else
        {
            targetAngle = maxDownAngle;
        }

        float currentAngle = Mathf.LerpAngle(
            transform.localEulerAngles.z,
            targetAngle,
            rotationSpeed * Time.deltaTime
        );

        transform.localRotation = Quaternion.Euler(0, 0, currentAngle);
    }
}
