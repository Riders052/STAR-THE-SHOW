using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Item", menuName = "Game/Item")]
public class Item : ScriptableObject
{
    public PlayerProgressConfig playerProgress;
    public int cost;

    public UnityEvent OnItemBought;
    public UnityEvent OnNotEnoughMoney;

    public void Purchase()
    {
        if(playerProgress.playerProgress.coins >= cost)
        {
            playerProgress.playerProgress.coins -= cost;
            OnItemBought?.Invoke();
        }
        else
        {
            OnNotEnoughMoney?.Invoke();
        }
    }
}
