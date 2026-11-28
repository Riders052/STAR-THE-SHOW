using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PhaseSpawner : MonoBehaviour
{
    [Header("Progress saving")]
    public PlayerProgressConfig playerProgressConfig;

    [Header("Phase list")]
    public BulletSpawner[] phases;

    public Transform parent;
    public Transform player;

    public int displayPhaseGizmo;

    [Header("Phase settings")]
    public Vector2 spawnArea;

    [Header("Events")]
    public PhaseStartedEventBus phaseStartedEventBus;
    public PhaseInterruptedEventBus phaseInterruptedEventBus;
    public PhaseEndedEventBus phaseEndedEventBus;

    public UnityEvent<int> OnPhaseStarted;
    public UnityEvent<int> OnPhaseCompleted;
    public UnityEvent<int> OnPhaseInterrupted;

    public void InvokeStart(int phase) { OnPhaseStarted?.Invoke(phase); }
    public void InvokeEnd(int phase) { OnPhaseCompleted?.Invoke(phase); }
    public void InvokeInterrupt(int phase) { OnPhaseInterrupted?.Invoke(phase); }

    void OnEnable()
    {
        phaseStartedEventBus.Subscribe(InvokeStart);
        phaseEndedEventBus.Subscribe(InvokeEnd);
        phaseInterruptedEventBus.Subscribe(InvokeInterrupt);
    }

    void OnDisable()
    {
        phaseStartedEventBus.Unsubscribe(InvokeStart);
        phaseEndedEventBus.Unsubscribe(InvokeEnd);
        phaseInterruptedEventBus.Unsubscribe(InvokeInterrupt);
    }


    void Start()
    {
        StartCoroutine(PhasesCoroutine());
    }

    void OnValidate()
    {
        if(displayPhaseGizmo < 0)
        {
            displayPhaseGizmo = 0;
        }

        if(displayPhaseGizmo > phases.Length - 1)
        {
            displayPhaseGizmo = phases.Length - 1;
        }
    }

    public IEnumerator PhasesCoroutine()
    {
        int phaseIndex = 0;

        while (true)
        {
            phaseStartedEventBus.Raise(playerProgressConfig.playerProgress.currPhase);

            yield return phases[phaseIndex].SpawnBullets(transform, spawnArea, this, parent, player);

            phaseIndex = (phaseIndex + 1) % phases.Length;
            playerProgressConfig.playerProgress.currPhase++;

            phaseEndedEventBus.Raise(playerProgressConfig.playerProgress.currPhase);

            yield return new WaitForSeconds(1);
        }
    }

    void OnDrawGizmos()
    {

        phases[displayPhaseGizmo % phases.Length].DrawGizmos(transform, this);
    }

    public void InterruptPhase()
    {
        StopAllCoroutines();

        foreach (Transform child in parent.transform)
        {
            Destroy(child.gameObject);
        }
    }
}
