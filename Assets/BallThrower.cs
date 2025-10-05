using UnityEngine;

public class BallThrower : MonoBehaviour
{
    [Header("Ball Settings")]
    public GameObject ballPrefab;          // Drag your Basketball prefab
    public Transform spawnPoint;           // Where the ball appears
    public Vector3 throwForce = new Vector3(0f, 6f, 12f); // Adjust for arc
    public float destroyAfterSeconds = 5f; // Optional: remove ball after time

    [Header("Key Settings")]
    public KeyCode throwKey = KeyCode.Space; // Key to throw the ball

    void Update()
    {
        if (Input.GetKeyDown(throwKey))
        {
            ThrowBall();
        }
    }

    void ThrowBall()
    {
        // Instantiate the ball
        GameObject ball = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);

        // Apply force
        Rigidbody rb = ball.GetComponent<Rigidbody>();
        if(rb != null)
        {
            rb.AddForce(throwForce, ForceMode.Impulse);
        }

        // Optional: destroy the ball after a few seconds
        if(destroyAfterSeconds > 0)
        {
            Destroy(ball, destroyAfterSeconds);
        }
    }
}