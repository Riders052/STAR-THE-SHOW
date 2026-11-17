namespace Game.Core
{

    /// <summary>
    /// The class used to represent a state machine, featuring additional logic for managing an internal state.
    /// </summary>
    /// <remarks>
    /// Is itself of type State, so StateMachines can also be used as the type of other StateMachines to create hierarchical state machines
    /// </remarks>
    /// <typeparam name="T">The type of the states in this state machine. Must be State.</typeparam>
    public class StateMachine<T> : State where T : State
    {
        /// <summary>
        /// The default state of the state machine. When this state machine is exited from, its State becomes DefaultState
        /// </summary>
        public T DefaultState { get; private set; }

        /// <summary>
        /// The current state of the state machine.
        /// </summary>
        public T State { get; private set; }

        public StateMachine(){}
        public StateMachine(T startState)
        {
            State = startState;
            DefaultState = startState;
        }

        /// <summary>
        /// Initializes the state machine with a starting state, setting both the current and default states to it.
        /// </summary>
        /// <param name="startState">The starting state.</param>
        public void Init(T startState)
        {
            State = startState;
            DefaultState = startState;
        }

        /// <summary>
        /// Enters the state machine.
        /// </summary>
        public override void Enter()
        {
            State.Enter();
        }

        /// <summary>
        /// Exits the state machine, resetting the current state to the default state.
        /// </summary>
        public override void Exit()
        {
            State.Exit();

            State = DefaultState;
        }

        /// <summary>
        /// Logic of the state machine which runs in Update
        /// </summary>
        public override void Update()
        {
            State.Update();
        }

        /// <summary>
        /// Logic of the state machine which runs in FixedUpdate
        /// </summary>
        public override void FixedUpdate()
        {
            State.FixedUpdate();
        }

        /// <summary>
        /// Updates the state of the state machine. If the current state's exit state isn't null, changes the state to that exit state.
        /// </summary>
        public void UpdateState()
        {
            State exitState = State.ExitState();

            if(exitState != null)
            {
                ChangeState((T)exitState);
            }
        }

        /// <summary>
        /// Changes the state of the state machine to a new one. Exits the state, sets the state to the new state and enters it.
        /// </summary>
        public void ChangeState(T newState)
        {
            State.Exit();

            State = newState;

            State.Enter();
        }
    }   
}
