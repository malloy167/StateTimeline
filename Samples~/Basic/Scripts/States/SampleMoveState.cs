using StateTimeline.Runtime.State;
using StateTimeline.Samples.Basic.Core;
using UnityEngine;

namespace StateTimeline.Samples.Basic.States
{
    public sealed class SampleMoveState : BaseState, ISampleState<SampleStateId>
    {
        private readonly SampleContext context;
        private readonly SampleStateMachine<SampleStateId> stateMachine;

        public SampleStateId Id => SampleStateId.Move;
        public string Name => "Move";

        public SampleMoveState(SampleContext context, SampleStateMachine<SampleStateId> stateMachine)
            : base(context != null ? context.MoveConfig : null)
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

            if (!context.HasMoveInput())
            {
                stateMachine.SwitchState(SampleStateId.Idle);
                return;
            }

            base.Tick(deltaTime);

            Vector3 moveDir = context.ReadMoveDirection();
            context.Transform.position += moveDir * context.MoveSpeed * deltaTime;

            if (moveDir.sqrMagnitude > 0.0001f)
            {
                Quaternion target = Quaternion.LookRotation(moveDir, Vector3.up);
                context.Transform.rotation = Quaternion.Slerp(context.Transform.rotation, target, deltaTime * 16f);
            }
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
