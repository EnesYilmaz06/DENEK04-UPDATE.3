using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 5f; // Engelin sola kayma hızı

    void Update()
    {
        // Engeli her saniye 'speed' hızında sola kaydır
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // Engel ekranın solundan tamamen çıkınca kendini yok et (Oyun kasmasın diye)
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}