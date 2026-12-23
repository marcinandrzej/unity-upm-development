using System;

namespace MA.States
{
    public abstract class StateTransitionGeneric<StateT, AgentT> where StateT : StateGeneric<StateT, AgentT>
    {
        private readonly Func<AgentT, bool> Condition;

        public int Priority { get; private set; }

        public StateT ToState { get; private set; }

        public StateTransitionGeneric(StateT toState, Func<AgentT, bool> condition, int priority)
        {
            Priority = priority;
            ToState = toState;
            Condition = condition ?? ((_) => false);
        }

        public bool CheckCondition(AgentT obj) => Condition.Invoke(obj);
    }
}
