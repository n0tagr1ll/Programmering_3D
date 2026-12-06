using UnityEngine;
using TMPro;

public class CoinCountManager : MonoBehaviour
{
    public static CoinCountManager Instance;

    public int coins = 0;
    public TMP_Text coinText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        else
        {
            Destroy(gameObject);
        }

        UpdateCoinUI();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateCoinUI();
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = coins.ToString();
        }
    }
}
