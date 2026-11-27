using System.Text;
using UnityEngine;

// DONE (plsplsplpsl nbe doen im so over this)
public class PlanDisplay : MonoBehaviour
{
    GUIStyle style;

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 14;
            style.normal.textColor = Color.black;
        }

        foreach (Caribou c in GameManager.Instance.caribou)
        {
            if (c == null)
            {
                continue;
            }


            Vector3 screen = Camera.main.WorldToScreenPoint(c.transform.position + Vector3.up * 3f);
            if (screen.z < 0f)
            {
                continue;                       // behind the camera
            }

            GUI.Label(new Rect(screen.x - 150, Screen.height - screen.y - 40, 300, 80), BuildText(c), style);
        }
    }

    string BuildText(Caribou c)
    {
        GoapAgent brain = c.brain;
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("Goal: " + (brain.CurrentGoal != null ? brain.CurrentGoal.Name : "none"));
        sb.AppendLine("Energy " + (int)c.energy + "  Rifles " + c.rifles);


        if (brain.CurrentAction != null)
        {
            sb.Append("[" + brain.CurrentAction.Name + "]");
        }
        foreach (GoapAction a in brain.CurrentPlan)
        {
            sb.Append(" > " + a.Name);
        }
        return sb.ToString();
    }
}