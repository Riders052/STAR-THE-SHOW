using UnityEngine;

public class SpeedButton : MonoBehaviour
{
    public PlayerProgressConfig playerProgressConfig;

    public int price;

    public void Function()
    {
        if(playerProgressConfig.playerProgress.coins >= price)
        {
            playerProgressConfig.playerProgress.coins -= price;
        }
    }
}
