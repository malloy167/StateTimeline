# StateTimeline Overview

StateTimeline separates **window data** from **state behavior**:

- Data assets describe frame windows and action tags.
- States decide how each action tag maps to gameplay behavior.

This keeps critical combat timing deterministic while avoiding direct dependence on Unity Animation Events for core logic.
