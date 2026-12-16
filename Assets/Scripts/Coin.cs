using UnityEngine;

public class Coin : MonoBehaviour
{
    public float speed = 5f;
    private bool collected;

    private void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
        if (transform.position.x < -15f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || player.IsDead) return;

        collected = true;
        CoinManager manager = FindFirstObjectByType<CoinManager>();
        if (manager != null) manager.AddCoin();

        GameAudio.Instance.PlayCoin();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
