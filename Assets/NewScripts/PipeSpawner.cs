using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 1.8f;
    public float minY = -2f;
    public float maxY = 2f;

    float timer;

    void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.IsStarted)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            float y = Random.Range(minY, maxY);

            Instantiate(
                pipePrefab,
                new Vector3(transform.position.x, y, 0f),
                Quaternion.identity
            );
        }
    }
}