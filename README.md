# StateTimeline

StateTimeline provides a deterministic, frame-based logic window workflow for action-game states.

## Included

- Runtime config data model (`StateWindowConfig`, `ActionFrameWindow`, `FrameRange`)
- Runtime base state (`BaseState`) with:
  - frame clock
  - cross-frame window compensation
  - window enter/exit dispatch
- Editor tools:
  - inspector timeline preview + drag editing
  - standalone timeline window

## Install

### From disk

In Unity Package Manager:
1. `+` -> `Add package from disk...`
2. Select `Packages/com.statetimeline.core/package.json`

### From git

Use `Add package from git URL...` and point to your repository URL.

## Sample

Import the `Basic` sample from Package Manager.

It includes:
- `Idle/Move/Attack/Dodge` sample states
- sample runtime controller
- sample timeline config factory menu

Menu paths:
- `Window/StateTimeline/State Window Timeline`
- `Assets/StateTimeline/Open State Window Timeline`

