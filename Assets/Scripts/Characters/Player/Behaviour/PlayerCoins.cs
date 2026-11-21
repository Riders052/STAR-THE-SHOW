using TMPro;
using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public int coins;
    public VoidEventBus CoinCollectedEventBus;
    public TextMeshProUGUI coinCounter;

    void OnEnable()
    {
        CoinCollectedEventBus?.Subscribe(() => { AddCoin(); });
    }

    void OnDisable()
    {
        CoinCollectedEventBus?.Unsubscribe(() => { AddCoin(); });
    }

    public void AddCoin()
    {
        coins++;
        coinCounter.text = coins.ToString();
    }
}
