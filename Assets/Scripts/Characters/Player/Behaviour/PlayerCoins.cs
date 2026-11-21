using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public int coins;
    public VoidEventBus CoinCollectedEventBus;

    void OnEnable()
    {
        CoinCollectedEventBus?.Subscribe(() => { AddCoin(); });
    }

    void OnDisable()
    {
        CoinCollectedEventBus?.Unsubscribe(() => { AddCoin(); });
    }

    public void AddCoin() => coins++;
}
