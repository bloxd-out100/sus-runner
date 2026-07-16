using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;


    public AudioClip coinSound;
    public GameObject coinEffect;


    public int score = 0;


    public int winScore = 10;     // coins needed to win
    public float gameTime = 60f;  // time limit in seconds


    public float rotationSpeed = 10f; // multiplier for smooth rotation


    // new: sounds for lose and time up
    public AudioClip loseSound;
    public AudioClip timeUpSound;


    public GameObject endGameUI;
    public TextMeshProUGUI endGameText;


    private float timer;


    private Rigidbody rb;
    private AudioSource audioSource;
    private bool isGrounded;


    // new: prevent multiple end triggers
    private bool gameEnded = false;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();


        timer = gameTime;
    }


    void Update()
    {
        if (gameEnded) return;


        HandleRotation();
        MovePlayer();
        Jump();
        RunTimer();
    }


    // Modified: forward movement is relative to camera forward (projected on horizontal plane)
    void MovePlayer()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");


        Camera cam = Camera.main;
        Vector3 move;


        if (cam != null)
        {
            Vector3 camForward = cam.transform.forward;
            camForward.y = 0f;
            camForward.Normalize();


            Vector3 camRight = cam.transform.right;
            camRight.y = 0f;
            camRight.Normalize();


            move = camForward * z + camRight * x;
        }
        else
        {
            move = new Vector3(x, 0, z);
        }


        if (move.sqrMagnitude > 1f) move.Normalize();


        transform.Translate(move * moveSpeed * Time.deltaTime, Space.World);
    }


    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }


    void RunTimer()
    {
        timer -= Time.deltaTime;


        if (timer <= 0 && !gameEnded)
        {
            EndGame(timeUp: true);
        }
    }


    // changed: accept timeUp flag and play time-up sound when appropriate
    void EndGame(bool timeUp = false)
    {
        if (gameEnded) return;
        gameEnded = true;


        if (timeUp)
        {
            audioSource?.PlayOneShot(timeUpSound);

            if (score >= 10)
            {
                Debug.Log("YOU WIN!");
            }
            else
            {
                Debug.Log("YOU LOSE!");
            }
        }


        // Activate end game UI
        if (endGameUI != null)
        {
            endGameUI.SetActive(true);
            if (endGameText != null)
            {
                if (score >= 10)
                {
                    endGameText.text = "YOU WIN";
                }
                else
                {
                    endGameText.text = "YOU LOSE";
                }
            }
        }


        Time.timeScale = 0f;
    }


    private void OnTriggerEnter(Collider other)
    {
        // lose immediately if touching a hazard trigger
        if (other.CompareTag("myHarzard"))
        {
            TriggerLose();
            return;
        }


        if (other.CompareTag("Coin"))
        {
            score++;


            audioSource.PlayOneShot(coinSound);


            GameObject effect = Instantiate(coinEffect, other.transform.position, Quaternion.identity);
            Destroy(effect, 1f);


            Destroy(other.gameObject);


            Debug.Log("Score: " + score);
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        // lose immediately if colliding with a hazard (e.g., wall tagged "myHarzard")
        if (collision.gameObject.CompareTag("myHarzard"))
        {
            TriggerLose();
            return;
        }


        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }


    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }


    // New: handle rotation toward mouse/touch hold point on horizontal plane at player's Y
    void HandleRotation()
    {
        if (!TryGetPointerPosition(out Vector2 screenPos))
            return;


        Camera cam = Camera.main;
        if (cam == null)
            return;


        Ray ray = cam.ScreenPointToRay(screenPos);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));


        if (plane.Raycast(ray, out float enter))
        {
            Vector3 worldPoint = ray.GetPoint(enter);
            Vector3 dir = worldPoint - transform.position;
            dir.y = 0f; // ignore vertical difference so player stays upright


            if (dir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }
    }


    bool TryGetPointerPosition(out Vector2 screenPos)
    {
        // Mouse held (Right click only)
        if (Input.GetMouseButton(1))
        {
            screenPos = Input.mousePosition;
            return true;
        }


        // Touch held (Moved or Stationary)
        if (Input.touchCount > 0)
        {
            foreach (Touch t in Input.touches)
            {
                if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    screenPos = t.position;
                    return true;
                }
            }
        }


        screenPos = default;
        return false;
    }


    // New helper to immediately end the game as a loss
    void TriggerLose()
    {
        if (gameEnded) return;
        gameEnded = true;


        audioSource?.PlayOneShot(loseSound);
        Debug.Log("YOU LOSE! Hit hazard.");


        // Activate end game UI
        if (endGameUI != null)
        {
            endGameUI.SetActive(true);
            if (endGameText != null)
            {
                endGameText.text = "YOU LOSE";
            }
        }


        Time.timeScale = 0f;
    }


    // Method for the play again button
    public void RestartGame()
    {
        Time.timeScale = 1f; // Reset time scale so the game isn't frozen after reload
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

