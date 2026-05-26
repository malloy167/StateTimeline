# StateTimeline Basic Sample

This sample demonstrates how to use `BaseState + StateWindowConfig` in a practical state flow.

Included:
- Minimal dictionary-based sample state machine.
- Four states: `Idle`, `Move`, `Attack`, `Dodge`.
- Window actions: `AttackHitbox`, `DodgeInvincible`, `DodgeCancelable`.
- Frame-number logs on window enter/exit.

## Quick Start

1. Create a `Cube` in scene as the player.
2. Add components:
   - `Animator`
   - `SampleStateMachineController`
   - `SampleHitboxFeature`
   - `SampleHurtboxFeature`
   - `SampleDodgeFeature`
3. Assign animator controller:
   - Use `Samples/Basic/Animations/PlayerStateMachine.controller`
   - Required state names: `Idle`, `Move`, `Attack`, `Dodge`
4. Assign configs in `SampleStateMachineController`:
   - `Attack Config`: `Samples/Basic/Configs/Sample_AttackConfig`
   - `Dodge Config`: `Samples/Basic/Configs/Sample_DodgeConfig`
   - `Idle/Move` configs can be left empty in this sample

You can also generate configs from menu:
- `Assets/StateTimeline/Samples/Create Basic Window Configs`

## Input

- `WASD`: move
- `Left Mouse (Press)`: attack
- `Space (PressDown)`: dodge (highest priority)

## Notes

- Sample state machine is only for demonstration.
- You can replace it with your own project state machine.
