
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public TMP_Text coinText;
    private int coinCount = 0;

    void Start()
    {
        UpdateText();
    }

    public void AddCoin()
    {
        coinCount++;
        UpdateText();
    }

    void UpdateText()
    {
        if (coinText != null)
        {
            coinText.text = "Para: " + coinCount;
        }
    }
}
