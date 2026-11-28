using TMPro;
using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public PlayerProgressConfig playerProgressConfig;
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
        playerProgressConfig.playerProgress.coins++;
        coinCounter.text = playerProgressConfig.playerProgress.coins.ToString();
    }
}
