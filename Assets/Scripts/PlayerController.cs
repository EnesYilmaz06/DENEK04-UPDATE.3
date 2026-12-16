using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float jumpForce = 10f;

    [Header("Can Sistemi")]
    [Min(1)] public int maxLives = 3;
    [Min(0.1f)] public float hitProtectionDuration = 1.2f;
    public TMP_Text livesText;

    [Header("Game Over UI")]
    public GameObject gameOverText;
    public GameObject restartButton;

    private Rigidbody2D rb;
    private SpriteRenderer playerSprite;
    private Color normalColor;
    private PlayerLives lives;
    private bool isGrounded;
    private bool isDead;

    public bool IsDead { get { return isDead; } }
    public int CurrentLives { get { return lives == null ? maxLives : lives.CurrentLives; } }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponentInChildren<SpriteRenderer>();
        if (playerSprite != null)
            normalColor = playerSprite.color;

        lives = new PlayerLives(maxLives, hitProtectionDuration);
        isGrounded = false;
        isDead = false;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        if (gameOverText != null) gameOverText.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false);
        UpdateLivesText();
    }

    private void Update()
    {
        if (isDead || Time.timeScale <= 0f)
            return;

        UpdateDamageVisual();

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            GameAudio.Instance.PlayJump();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.name == "Zemin")
            isGrounded = true;

        HandleObstacle(collision.gameObject.GetComponentInParent<Obstacle>());
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Zemin")
            isGrounded = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleObstacle(other.GetComponentInParent<Obstacle>());
    }

    private void HandleObstacle(Obstacle obstacle)
    {
        if (isDead || obstacle == null || !obstacle.gameObject.activeInHierarchy)
            return;

        bool tookDamage = lives.TryTakeDamage(Time.timeAsDouble);

        // Ayni engel bir daha hasar veremez. Oyuncunun collider'i acik kalir;
        // boylece koruma sirasinda zeminden dusmez ve para toplayabilir.
        obstacle.gameObject.SetActive(false);
        Destroy(obstacle.gameObject);

        if (!tookDamage) return;

        UpdateLivesText();
        if (lives.IsDead)
            Die();
        else
            GameAudio.Instance.PlayHit();
    }

    private void UpdateLivesText()
    {
        if (livesText == null) return;
        livesText.text = "CAN: " + lives.CurrentLives + " / " + lives.MaxLives;
        livesText.color = lives.CurrentLives <= 1
            ? new Color(1f, 0.35f, 0.4f)
            : new Color(0.3f, 1f, 0.9f);
    }

    private void UpdateDamageVisual()
    {
        if (playerSprite == null) return;

        Color color = normalColor;
        if (lives.IsProtected(Time.timeAsDouble))
            color.a *= Mathf.Lerp(0.35f, 1f, Mathf.PingPong(Time.time * 5f, 1f));
        playerSprite.color = color;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        if (playerSprite != null) playerSprite.color = normalColor;
        GameAudio.Instance.PlayGameOver();

        // Orijinal projedeki dusme animasyonu korunur.
        rb.gravityScale = 3f;
        rb.freezeRotation = false;
        rb.constraints = RigidbodyConstraints2D.None;
        rb.linearVelocity = new Vector2(0f, -5f);
        rb.angularVelocity = 180f;
        StartCoroutine(StopGameAfterDeath());
    }

    private IEnumerator StopGameAfterDeath()
    {
        yield return new WaitForSecondsRealtime(1.2f);
        if (gameOverText != null) gameOverText.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);
        Time.timeScale = 0f;
    }
}
