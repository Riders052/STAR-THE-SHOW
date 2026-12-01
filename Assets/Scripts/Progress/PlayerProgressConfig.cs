using System;
using UnityEngine;

[Serializable]
public struct PlayerProgress
{
    public int currPhase;
    public int coins;

    public PlayerProgress(int currPhase, int coins)
    {
        this.currPhase = currPhase;
        this.coins = coins;
    }
}

[CreateAssetMenu(fileName = "PlayerProgressConfig", menuName = "Game/Characters/Player/Player Progress Config")]
public class PlayerProgressConfig : ScriptableObject
{
    public PlayerProgress playerProgress;

    public void ResetPhases()
    {
        playerProgress.currPhase = 0;
    }
}
