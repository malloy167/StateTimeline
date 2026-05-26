using StateTimeline.Runtime.Config;
using StateTimeline.Samples.Basic.Gameplay;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StateTimeline.Samples.Basic
{
    public sealed class SampleContext
    {
        public Transform Transform { get; }
        public Animator Animator { get; }
        public float MoveSpeed { get; }
        public float DodgeDistance { get; }

        public StateWindowConfig IdleConfig { get; }
        public StateWindowConfig MoveConfig { get; }
        public StateWindowConfig AttackConfig { get; }
        public StateWindowConfig DodgeConfig { get; }

        public SampleHitboxFeature HitboxFeature { get; }
        public SampleHurtboxFeature HurtboxFeature { get; }
        public SampleDodgeFeature DodgeFeature { get; }

        public SampleContext(
            Transform transform,
            Animator animator,
            float moveSpeed,
            float dodgeDistance,
            StateWindowConfig idleConfig,
            StateWindowConfig moveConfig,
            StateWindowConfig attackConfig,
            StateWindowConfig dodgeConfig,
            SampleHitboxFeature hitboxFeature,
            SampleHurtboxFeature hurtboxFeature,
            SampleDodgeFeature dodgeFeature)
        {
            Transform = transform;
            Animator = animator;
            MoveSpeed = moveSpeed;
            DodgeDistance = dodgeDistance;
            IdleConfig = idleConfig;
            MoveConfig = moveConfig;
            AttackConfig = attackConfig;
            DodgeConfig = dodgeConfig;
            HitboxFeature = hitboxFeature;
            HurtboxFeature = hurtboxFeature;
            DodgeFeature = dodgeFeature;
        }

        public bool HasMoveInput()
        {
            return ReadMoveDirection().sqrMagnitude > 0.0001f;
        }

        public Vector3 ReadMoveDirection()
        {
            float x = 0f;
            float z = 0f;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed) x -= 1f;
                if (keyboard.dKey.isPressed) x += 1f;
                if (keyboard.sKey.isPressed) z -= 1f;
                if (keyboard.wKey.isPressed) z += 1f;
            }
#else
            if (Input.GetKey(KeyCode.A)) x -= 1f;
            if (Input.GetKey(KeyCode.D)) x += 1f;
            if (Input.GetKey(KeyCode.S)) z -= 1f;
            if (Input.GetKey(KeyCode.W)) z += 1f;
#endif

            Vector3 dir = new Vector3(x, 0f, z);
            return dir.sqrMagnitude > 1f ? dir.normalized : dir;
        }

        public bool IsAttackPressed()
        {
#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            return mouse != null && mouse.leftButton.isPressed;
#else
            return Input.GetMouseButton(0);
#endif
        }

        public bool IsDodgePressedDown()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }

        public void Play(string stateName, float normalizedTime = 0f)
        {
            if (Animator == null || string.IsNullOrEmpty(stateName)) return;
            Animator.CrossFadeInFixedTime(stateName, 0.08f, 0, normalizedTime);
        }
    }
}
