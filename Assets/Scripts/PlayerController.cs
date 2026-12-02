using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // Rigidbody of the player.
    private Rigidbody rb;

    // Variable to keep track of collected "PickUp" objects.
    private int count;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    // Speed at which the player moves.
    public float speed = 0;

    // UI text component to display count of "PickUp" objects collected.
    public TextMeshProUGUI countText;

    // UI object to display winning text.
    public GameObject winTextObject;

    // UI text for the running timer (left side) and the all-time high score (middle right).
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI highScoreText;

    // Seconds to wait on the win/lose text before going back to the main menu.
    public float returnDelay = 2f;

    private float elapsedTime;
    private bool gameOver;

    // Start is called before the first frame update.
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        elapsedTime = 0f;
        gameOver = false;

        SetCountText();
        winTextObject.SetActive(false);

        if (highScoreText != null)
            highScoreText.text = HighScoreManager.HighScoreLabel();
        UpdateTimerText();
    }

    // The timer starts as soon as the game scene starts.
    void Update()
    {
        if (gameOver) return;
        elapsedTime += Time.deltaTime;
        UpdateTimerText();
    }

    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // FixedUpdate is called once per fixed frame-rate frame.
    void FixedUpdate()
    {
        if (gameOver) return;
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameOver) return;

        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }

    // Function to update the displayed count of "PickUp" objects collected.
    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        if (count >= 6)
        {
            Win();
        }
    }

    void UpdateTimerText()
    {
        if (timerText != null)
            timerText.text = "Time\n" + HighScoreManager.Format(elapsedTime);
    }

    void Win()
    {
        if (gameOver) return;
        gameOver = true;

        // Stop the enemy.
        Destroy(GameObject.FindGameObjectWithTag("Enemy"));

        bool newRecord = HighScoreManager.TrySaveBestTime(elapsedTime);

        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text =
            (newRecord ? "New High Score!\n" : "You Win!\n") + HighScoreManager.Format(elapsedTime);

        if (highScoreText != null)
            highScoreText.text = HighScoreManager.HighScoreLabel();

        StartCoroutine(ReturnToMenu());
    }

    void Lose()
    {
        if (gameOver) return;
        gameOver = true;

        // Hide and freeze the player (not destroyed, so the coroutine below can still run).
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        GetComponent<MeshRenderer>().enabled = false;

        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";

        StartCoroutine(ReturnToMenu());
    }

    IEnumerator ReturnToMenu()
    {
        yield return new WaitForSeconds(returnDelay);
        SceneManager.LoadScene("MainMenu");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Lose();
        }
    }
}
