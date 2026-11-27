using UnityEngine;

/// Must ALWAYS show each caribou's current plan and active action.
/// Simple approach: world-space TextMesh above each caribou, or OnGUI labels via WorldToScreenPoint.
public class PlanDisplay : MonoBehaviour
{
    public GoapAgent agent;
    // TODO: build string like "Goal: Survive | Plan: GoToMoss > [EatMoss] > Idle" and mark the active action
    // TODO: also show resource counter and game-over message from GameManager
}
//ughhhhhh when will this assignemnt enddduhhhhhhh
//cant wait for this part tho 