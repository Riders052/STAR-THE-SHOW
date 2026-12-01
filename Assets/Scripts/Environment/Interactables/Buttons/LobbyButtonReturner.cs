using UnityEngine;
using UnityEngine.Events;

public class LobbyButtonReturner : MonoBehaviour
{
    public int returnPhase;

    public PhaseEndedEventBus phaseEndedEventBus;

    public UnityEvent OnLobbyButtonReturn;

    void OnEnable()
    {
        phaseEndedEventBus.Subscribe(ReturnLobbyButton);
    }

    void OnDisable()
    {
        phaseEndedEventBus.Unsubscribe(ReturnLobbyButton);
    }

    public void ReturnLobbyButton(int phase)
    {
        if(phase == returnPhase)
        {
            OnLobbyButtonReturn?.Invoke();
        }
    }
}
