using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject engelPrefab; // Üreteceğimiz engelin şablonu
    public float spawnRate = 2f;   // Kaç saniyede bir engel çıkacak?
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime; // Zamanı say

        // Eğer geçen zaman 'spawnRate' değerini (2 saniye) geçerse
        if (timer >= spawnRate)
        {
            // Spawner'ın olduğu yerde yeni bir engel yarat
            Instantiate(engelPrefab, transform.position, Quaternion.identity);
            timer = 0f; // Zamanlayıcıyı sıfırla
        }
    }
}