using System;
using System.Collections.Generic;

namespace StateTimeline.Samples.Basic.Core
{
    public sealed class SampleStateMachine<TStateId> where TStateId : struct, Enum
    {
        private readonly Dictionary<TStateId, ISampleState<TStateId>> states = new();

        public ISampleState<TStateId> CurrentState { get; private set; }
        public TStateId CurrentStateId { get; private set; }

        public void RegisterState(ISampleState<TStateId> state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            states[state.Id] = state;
        }

        public void Initialize(TStateId startStateId)
        {
            if (!states.TryGetValue(startStateId, out ISampleState<TStateId> state))
            {
                throw new InvalidOperationException("Start state not registered: " + startStateId);
            }

            CurrentStateId = startStateId;
            CurrentState = state;
            CurrentState.Enter();
        }

        public void Tick(float deltaTime)
        {
            CurrentState?.Tick(deltaTime);
        }

        public void SwitchState(TStateId nextStateId)
        {
            if (!states.TryGetValue(nextStateId, out ISampleState<TStateId> state))
            {
                throw new InvalidOperationException("Target state not registered: " + nextStateId);
            }

            if (CurrentState != null && EqualityComparer<TStateId>.Default.Equals(CurrentStateId, nextStateId))
            {
                return;
            }

            CurrentState?.Exit();
            CurrentState = state;
            CurrentStateId = nextStateId;
            CurrentState.Enter();
        }
    }
}
