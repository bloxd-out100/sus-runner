using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    public float speed = 5f;       // Movement speed
    public float jumpForce = 5f;   // Jump strength
    private Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody component attached to the Cube
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Get input from keyboard (WASD or Arrow keys)
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // Create movement vector
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // Move the cube using Rigidbody physics
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    void Update()
    {
        // Jump when Spacebar is pressed
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.linearVelocity.y) < 0.001f)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}