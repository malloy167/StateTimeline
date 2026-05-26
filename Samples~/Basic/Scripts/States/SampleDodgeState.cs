using StateTimeline.Runtime.Config;
using StateTimeline.Runtime.State;
using StateTimeline.Samples.Basic.Core;
using UnityEngine;

namespace StateTimeline.Samples.Basic.States
{
    public sealed class SampleDodgeState : BaseState, ISampleState<SampleStateId>
    {
        private readonly SampleContext context;
        private readonly SampleStateMachine<SampleStateId> stateMachine;

        private Vector3 dodgeDirection;
        private int invincibleActiveCount;
        private int cancelActiveCount;

        public SampleStateId Id => SampleStateId.Dodge;
        public string Name => "Dodge";

        public SampleDodgeState(SampleContext context, SampleStateMachine<SampleStateId> stateMachine)
            : base(context != null ? context.DodgeConfig : null)
        {
            this.context = context;
            this.stateMachine = stateMachine;

            Register(
                WindowActionType.DodgeInvincible,
                onEnter: frame =>
                {
                    invincibleActiveCount++;
                    if (invincibleActiveCount == 1)
                    {
                        Debug.Log("[SampleDodgeWindow] Invincible Enter @ frame " + frame, context.Transform);
                        context.HurtboxFeature?.SetInvincible(true);
                    }
                },
                onExit: frame =>
                {
                    invincibleActiveCount = Mathf.Max(0, invincibleActiveCount - 1);
                    if (invincibleActiveCount == 0)
                    {
                        Debug.Log("[SampleDodgeWindow] Invincible Exit @ frame " + frame, context.Transform);
                        context.HurtboxFeature?.SetInvincible(false);
                    }
                });

            Register(
                WindowActionType.DodgeCancelable,
                onEnter: frame =>
                {
                    cancelActiveCount++;
                    if (cancelActiveCount == 1)
                    {
                        Debug.Log("[SampleDodgeWindow] Cancel Enter @ frame " + frame, context.Transform);
                        context.DodgeFeature?.SetCanCancelDodge(true);
                    }
                },
                onExit: frame =>
                {
                    cancelActiveCount = Mathf.Max(0, cancelActiveCount - 1);
                    if (cancelActiveCount == 0)
                    {
                        Debug.Log("[SampleDodgeWindow] Cancel Exit @ frame " + frame, context.Transform);
                        context.DodgeFeature?.SetCanCancelDodge(false);
                    }
                });
        }

        void ISampleState<SampleStateId>.Enter()
        {
            invincibleActiveCount = 0;
            cancelActiveCount = 0;
            context.HurtboxFeature?.SetInvincible(false);
            context.DodgeFeature?.SetCanCancelDodge(false);

            Vector3 inputDir = context.ReadMoveDirection();
            dodgeDirection = inputDir.sqrMagnitude > 0.0001f ? inputDir.normalized : context.Transform.forward;
            base.Enter();
        }

        void ISampleState<SampleStateId>.Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            float totalDuration = Mathf.Max(0.0001f, TotalDurationSeconds);
            float t = Mathf.Clamp01(ElapsedTimeSeconds / totalDuration);
            float distanceStep = context.DodgeDistance * (1f - t) * deltaTime * 3f;
            context.Transform.position += dodgeDirection * distanceStep;

            if (cancelActiveCount > 0 && context.HasMoveInput())
            {
                stateMachine.SwitchState(SampleStateId.Move);
                return;
            }

            if (!IsNaturallyFinished) return;
            stateMachine.SwitchState(context.HasMoveInput() ? SampleStateId.Move : SampleStateId.Idle);
        }

        void ISampleState<SampleStateId>.Exit()
        {
            invincibleActiveCount = 0;
            cancelActiveCount = 0;
            context.HurtboxFeature?.SetInvincible(false);
            context.DodgeFeature?.SetCanCancelDodge(false);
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
