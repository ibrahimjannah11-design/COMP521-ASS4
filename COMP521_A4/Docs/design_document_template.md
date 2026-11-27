# COMP 521 A4 – AI Design

## 1. Wolf steering design
- Behaviours used (seek, pursue, separation, cohesion, ...), weights per state
- State machine (Roam / Follow / Surround / Attack / Scatter) and transitions
- Distance functions: FollowDistance(energy), SurroundRadius(energy), attack threshold: formula + justification

## 2. Caribou GOAP
### World state vector
| Field | Type | Meaning | How computed from the scene |
|---|---|---|---|

### Goals
### Actions
| Action | Preconditions | Postconditions | Cost | When is it useful? |
|---|---|---|---|---|

### Planner
- Search (A*), heuristic, replanning triggers
- How the plan / active action is displayed
