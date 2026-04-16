using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody2D rb;

    public GameObject gameOverImage;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // TURN OFF GAME OVER AT START
        gameOverImage.SetActive(false);
        Time.timeScale = 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pipe") ||
            collision.gameObject.CompareTag("base"))
        {
            // TURN ON GAME OVER
            gameOverImage.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
