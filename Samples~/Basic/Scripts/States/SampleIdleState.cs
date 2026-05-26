using StateTimeline.Runtime.State;
using StateTimeline.Samples.Basic.Core;

namespace StateTimeline.Samples.Basic.States
{
    public sealed class SampleIdleState : BaseState, ISampleState<SampleStateId>
    {
        private readonly SampleContext context;
        private readonly SampleStateMachine<SampleStateId> stateMachine;

        public SampleStateId Id => SampleStateId.Idle;
        public string Name => "Idle";

        public SampleIdleState(SampleContext context, SampleStateMachine<SampleStateId> stateMachine)
            : base(context != null ? context.IdleConfig : null)
        {
            this.context = context;
            this.stateMachine = stateMachine;
        }

        void ISampleState<SampleStateId>.Enter()
        {
            base.Enter();
        }

        void ISampleState<SampleStateId>.Tick(float deltaTime)
        {
            if (context.IsDodgePressedDown())
            {
                stateMachine.SwitchState(SampleStateId.Dodge);
                return;
            }

            if (context.IsAttackPressed())
            {
                stateMachine.SwitchState(SampleStateId.Attack);
                return;
            }

            if (context.HasMoveInput())
            {
                stateMachine.SwitchState(SampleStateId.Move);
                return;
            }

            base.Tick(deltaTime);
        }

        void ISampleState<SampleStateId>.Exit()
        {
            base.Exit();
        }

        protected override void OnEnterBeforeTimeline()
        {
            context.Play(Name, 0f);
        }

        protected override void OnTickAfterTimeline(float deltaTime)
        {
        }

        protected override void OnExit()
        {
        }
    }
}
