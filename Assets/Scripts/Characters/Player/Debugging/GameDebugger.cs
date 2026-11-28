using UnityEngine;
using UnityEngine.InputSystem;

public class GameDebugger : MonoBehaviour
{
    PlayerInput input;

    public GameObject Menu, parent;
    public PhaseSpawner phaseSpawner;

    public PhaseInterruptedEventBus phaseInterruptedEventBus;

    void Awake()
    {
        input = GetComponent<PlayerInput>();
    }

    void Update()
    {
        if (input.actions["StartAttacks"].WasPressedThisFrame())
        {
            phaseSpawner.StartCoroutine(phaseSpawner.PhasesCoroutine());
        }

        if (input.actions["StopAttacks"].WasPressedThisFrame() && phaseSpawner.PhasesCoroutine() != null)
        {
            phaseInterruptedEventBus.Raise(phaseSpawner.playerProgressConfig.playerProgress.currPhase);
        }

        if (input.actions["OpenMenu"].WasPressedThisFrame())
        {
            Menu.SetActive(true);
        }

        if (input.actions["CloseMenu"].WasPressedThisFrame())
        {
            Menu.SetActive(false);
        }
    }
}
