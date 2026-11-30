using UnityEngine;

[CreateAssetMenu(fileName = "PhaseEndedEventBus", menuName = "Game/Environment/Phases/Phase Ended Event Bus")]
public class PhaseEndedEventBus : EventBus<int> { }

[CreateAssetMenu(fileName = "PhaseInterruptedEventBus", menuName = "Game/Environment/Phases/Phase Interrupted Event Bus")]
public class PhaseInterruptedEventBus : EventBus<int> { }


[CreateAssetMenu(fileName = "PhaseStartedEventBus", menuName = "Game/Environment/Phases/Phase Started Event Bus")]
public class PhaseStartedEventBus : EventBus<int> { }
