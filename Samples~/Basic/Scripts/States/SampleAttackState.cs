using StateTimeline.Runtime.Config;
using StateTimeline.Runtime.State;
using StateTimeline.Samples.Basic.Core;
using UnityEngine;

namespace StateTimeline.Samples.Basic.States
{
    public sealed class SampleAttackState : BaseState, ISampleState<SampleStateId>
    {
        private readonly SampleContext context;
        private readonly SampleStateMachine<SampleStateId> stateMachine;
        private int hitboxActiveCount;

        public SampleStateId Id => SampleStateId.Attack;
        public string Name => "Attack";

        public SampleAttackState(SampleContext context, SampleStateMachine<SampleStateId> stateMachine)
            : base(context != null ? context.AttackConfig : null)
        {
            this.context = context;
            this.stateMachine = stateMachine;

            Register(
                WindowActionType.AttackHitbox,
                onEnter: frame =>
                {
                    hitboxActiveCount++;
                    if (hitboxActiveCount == 1)
                    {
                        Debug.Log("[SampleAttackWindow] Enter @ frame " + frame, context.Transform);
                        context.HitboxFeature?.SetHitboxActive(true);
                    }
                },
                onExit: frame =>
                {
                    hitboxActiveCount = Mathf.Max(0, hitboxActiveCount - 1);
                    if (hitboxActiveCount == 0)
                    {
                        Debug.Log("[SampleAttackWindow] Exit @ frame " + frame, context.Transform);
                        context.HitboxFeature?.SetHitboxActive(false);
                    }
                });
        }

        void ISampleState<SampleStateId>.Enter()
        {
            hitboxActiveCount = 0;
            context.HitboxFeature?.SetHitboxActive(false);
            base.Enter();
        }

        void ISampleState<SampleStateId>.Tick(float deltaTime)
        {
            if (context.IsDodgePressedDown())
            {
                stateMachine.SwitchState(SampleStateId.Dodge);
                return;
            }

            base.Tick(deltaTime);

            if (!IsNaturallyFinished) return;
            stateMachine.SwitchState(context.HasMoveInput() ? SampleStateId.Move : SampleStateId.Idle);
        }

        void ISampleState<SampleStateId>.Exit()
        {
            hitboxActiveCount = 0;
            context.HitboxFeature?.SetHitboxActive(false);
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
