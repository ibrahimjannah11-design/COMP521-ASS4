using UnityEngine;
using UnityEngine.AI;


// DOME

public class IdleAction : GoapAction
{
    public float idleDuration = 3f;
    public float wanderRadius = 6f;
    NavMeshHit hit;
    float timer;

    public override string Name {
        get {
            return "Idle";
        }
    }

    public override float Cost(WorldState s)
    {
        return 1f;
    }

    public override bool IsApplicable(WorldState s)
    {
        return s.safe;
    }

    public override WorldState Apply(WorldState s)
    {
        s.idle = true;
        return s;
    }            // i dont think anything hsould change idk

    public override void Begin(Caribou c) //move randomly till times up
    {
        timer = idleDuration;

        Vector2 offset = Random.insideUnitCircle * wanderRadius;
        Vector3 spot = c.transform.position + new Vector3(offset.x, 0f, offset.y);

        if (UnityEngine.AI.NavMesh.SamplePosition(
                spot,
                out hit,
                wanderRadius,
                UnityEngine.AI.NavMesh.AllAreas))
        {
            c.MoveTo(hit.position);
        }
    }

    public override bool Tick(Caribou c)
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            return true;
        }

        return false;
    }

    public override bool StillValid(Caribou c)
    { // keep drifting aorund till sense danger

        Wolf w;

        if (c.WolfNearby(out w, c.wolfDangerRadius))
        {
            return false;
        }

        return true;
    }
}