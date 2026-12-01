using UnityEngine;

[CreateAssetMenu(fileName ="GameState", menuName = "Game/Game State")]
public class GameState : ScriptableObject
{
    public PlayerProgress progress;
    public LocationData location;

    public void UpdateProgress(PlayerProgress progress)
    {
        this.progress = progress;
    }

    public void UpdateLocation(LocationSwitchEvent locationData)
    {
        location = locationData.locationData;
    }
}
