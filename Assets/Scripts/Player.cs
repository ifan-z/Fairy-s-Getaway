using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float playerSpeed;
    private Rigidbody2D rb;
    private Vector2 playerDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        bool up = Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed;
        bool down = Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed;
        float directionY = 0;
        if (up && !down) directionY = 1f;
        if (down && !up) directionY = -1f;
        playerDirection = new Vector2(0, directionY).normalized;
    }

    void FixedUpdate() {
        rb.linearVelocity = new Vector2(0, playerDirection.y * playerSpeed);
    }
}
