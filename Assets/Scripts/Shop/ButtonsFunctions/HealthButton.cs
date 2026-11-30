using UnityEngine;

public class HealthButton : MonoBehaviour
{
    public PlayerProgressConfig playerProgressConfig;
    public HealthComponent healthComponent;
    public int price;

    public void Function()
    {
        if(playerProgressConfig.playerProgress.coins >= price)
        {
            playerProgressConfig.playerProgress.coins -= price;
            healthComponent.Heal(1);
        }
    }
}
