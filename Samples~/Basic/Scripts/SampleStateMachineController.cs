using StateTimeline.Runtime.Config;
using StateTimeline.Samples.Basic.Core;
using StateTimeline.Samples.Basic.Gameplay;
using StateTimeline.Samples.Basic.States;
using UnityEngine;

namespace StateTimeline.Samples.Basic
{
    public class SampleStateMachineController : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Animator animator;
        [SerializeField] private SampleHitboxFeature hitboxFeature;
        [SerializeField] private SampleHurtboxFeature hurtboxFeature;
        [SerializeField] private SampleDodgeFeature dodgeFeature;

        [Header("Configs")]
        [SerializeField] private StateWindowConfig idleConfig;
        [SerializeField] private StateWindowConfig moveConfig;
        [SerializeField] private StateWindowConfig attackConfig;
        [SerializeField] private StateWindowConfig dodgeConfig;

        [Header("Motion")]
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float dodgeDistance = 2.2f;

        [Header("Debug")]
        [SerializeField] private bool logStateChanges = true;
        [SerializeField] private string currentState;
        [SerializeField] private SampleStateId currentStateId;

        private SampleStateMachine<SampleStateId> stateMachine;
        private SampleContext context;
        private string lastLoggedState;

        private void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
            if (hitboxFeature == null) hitboxFeature = GetComponent<SampleHitboxFeature>();
            if (hurtboxFeature == null) hurtboxFeature = GetComponent<SampleHurtboxFeature>();
            if (dodgeFeature == null) dodgeFeature = GetComponent<SampleDodgeFeature>();

            context = new SampleContext(
                transform,
                animator,
                moveSpeed,
                dodgeDistance,
                idleConfig,
                moveConfig,
                attackConfig,
                dodgeConfig,
                hitboxFeature,
                hurtboxFeature,
                dodgeFeature);

            stateMachine = new SampleStateMachine<SampleStateId>();
            stateMachine.RegisterState(new SampleIdleState(context, stateMachine));
            stateMachine.RegisterState(new SampleMoveState(context, stateMachine));
            stateMachine.RegisterState(new SampleAttackState(context, stateMachine));
            stateMachine.RegisterState(new SampleDodgeState(context, stateMachine));

            stateMachine.Initialize(SampleStateId.Idle);
            currentStateId = stateMachine.CurrentStateId;
            currentState = stateMachine.CurrentState?.Name;
            lastLoggedState = currentState;
            if (logStateChanges && !string.IsNullOrEmpty(currentState))
            {
                Debug.Log("[SampleStateMachine] Enter: " + currentState, this);
            }
        }

        private void Update()
        {
            stateMachine.Tick(Time.deltaTime);
            currentStateId = stateMachine.CurrentStateId;
            currentState = stateMachine.CurrentState?.Name;

            if (logStateChanges && currentState != lastLoggedState)
            {
                Debug.Log("[SampleStateMachine] Change: " + lastLoggedState + " -> " + currentState, this);
                lastLoggedState = currentState;
            }
        }
    }
}
