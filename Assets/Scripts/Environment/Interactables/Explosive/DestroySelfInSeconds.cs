using UnityEngine;

public class DestroySelfInSeconds : MonoBehaviour
{
    public float seconds;
    bool destroying=false;

    void Update()
    {
        if(seconds != 0 && !destroying)
        {
            Destroy(gameObject, seconds);
            destroying = true;
        }
    }

    public void SetSeconds(float seconds)
    {
        this.seconds = seconds;
    }
}
