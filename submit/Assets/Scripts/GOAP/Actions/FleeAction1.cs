using UnityEngine;
using UnityEngine.AI;

// DONE

public class FleeAction : GoapAction
{
    public float fleeDistance = 20f;
    public float safeMargin = 1.2f;

    public override string Name
    {
        get
        {
            return "Flee";
        }
    }

    public override float Cost(WorldState s)
    {
        return 1f;
    }

    public override bool IsApplicable(WorldState s)
    {
        return s.wolfThreatNearby;
    }

    public override WorldState Apply(WorldState s)
    {
        //s.wolfDangerRadius = false;   -> no need

        s.wolfThreatNearby = false;
        s.safe = true;

        return s;
    }

    public override void Begin(Caribou c)
    {
        RunFromNearestWolf(c);
    }

    public override bool Tick(Caribou c)
    {
        Wolf w;

        if (!c.WolfNearby(
                out w,
                c.wolfDangerRadius * safeMargin))
        {
            return true;
        }

        RunFromNearestWolf(c);

        return false;
    }

    public override bool StillValid(Caribou c)
    {
        return true;
    }

    public void RunFromNearestWolf(Caribou c)
    {
        Wolf w;

        if (!c.WolfNearby(
                out w,
                c.wolfDangerRadius * safeMargin))
        {
            return;
        }

        Vector3 away =
            c.transform.position -
            w.transform.position;

        away.y = 0f;

        Vector3 goal =
            c.transform.position +
            away * fleeDistance;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
                goal,
                out hit,
                10f,
                NavMesh.AllAreas))
        {
            c.MoveTo(hit.position);
        }
    }
}