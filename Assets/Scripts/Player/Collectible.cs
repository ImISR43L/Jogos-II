using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Pontuação")]
    public int points = 10;

    [Header("Animação")]
    public Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 1f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Rotação
        transform.Rotate(rotationSpeed * Time.deltaTime);

        // Flutuação
        Vector3 tempPos = startPosition;
        tempPos.y += Mathf.Sin(Time.time * Mathf.PI * floatFrequency) * floatAmplitude;
        transform.position = tempPos;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddPoints(points);
            Destroy(gameObject);
        }
    }
}