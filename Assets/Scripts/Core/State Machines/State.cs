namespace Game.Core
{
    /// <summary>
    /// The class used to represent states in state machines, featuring basic logic for entry, exit and update.
    /// </summary>
    public abstract class State
    {
        /// <summary>
        /// The logic executed when the state is entered
        /// </summary>
        public virtual void  Enter()       { }
        
        /// <summary>
        /// The logic executed in this state per Update
        /// </summary>
        public virtual void  Update()      { }
        
        /// <summary>
        /// The logic executed in this state per FixedUpdate
        /// </summary>
        public virtual void  FixedUpdate() { }

        /// <summary>
        /// The logic determining which state this state must exit into
        /// </summary>
        /// 
        /// <returns>The state this state must exit to. Returns null by default.</returns>
        public virtual State ExitState()   { return null; }

        /// <summary>
        /// The logic executed when the state is exited from
        /// </summary>
        public virtual void  Exit()        { }
    }    
}

