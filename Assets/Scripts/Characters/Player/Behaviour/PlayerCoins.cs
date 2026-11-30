using TMPro;
using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public PlayerProgressConfig playerProgressConfig;
    public EventBus<int> CoinCollectedEventBus;

    void OnEnable()
    {
        CoinCollectedEventBus?.Subscribe(ChangeCoinsAmount);
    }

    void OnDisable()
    {
        CoinCollectedEventBus?.Unsubscribe(ChangeCoinsAmount);
    }

    public void ChangeCoinsAmount(int amount)
    {
        playerProgressConfig.playerProgress.coins += amount;
    }
}
