using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float startingSpeed;
    public float cameraSpeed;
    public float startTime;
    public float speedScale;
    private float k = 1.5f;
    private float initialTime;

    void Start()
    {
        cameraSpeed = startingSpeed;
        initialTime = Time.time; // For keeping track of the time of scene reloads
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        { // As long as the player is alive
            transform.position += new Vector3(cameraSpeed * Time.deltaTime, 0, 0);
            if (Time.time - initialTime > startTime)
            { // If enough time has passed since the start of the round
                cameraSpeed += speedScale * Time.deltaTime;
            }
        }
        if (cameraSpeed > k * startingSpeed)
        { // If the camera speed gets fast enough
            speedScale /= 2; // Slow the speed increase
            k += 0.5f; // Set next speed target
        }
    }

    public float getSpeed()
    {
        return cameraSpeed;
    }
}
