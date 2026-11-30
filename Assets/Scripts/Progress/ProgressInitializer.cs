using UnityEngine;

public class ProgressInitializer : MonoBehaviour
{
    public PlayerProgressConfig progress;
    void Start()
    {
        progress.playerProgress = new PlayerProgress(0, 0);
    }
}
