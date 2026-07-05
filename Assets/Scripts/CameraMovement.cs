using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float startingSpeed;
    private float cameraSpeed;
    public float startTime;
    public float speedScale;

    void Start()
    {
        cameraSpeed = startingSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            transform.position += new Vector3(cameraSpeed * Time.deltaTime, 0, 0);
        }
        if (Time.time > startTime)
        {
            cameraSpeed += speedScale * Time.deltaTime;
        }
        // Debug.Log($"Game Time: {Time.time} seconds");
    }

    public float getSpeed()
    {
        return cameraSpeed;
    }
}
