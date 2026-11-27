using UnityEngine;
// DONE
//ugh so maany functions, ermmmmmmmmmill explain in doc cba here
public static class SteeringBehaviours
{
    public static Vector3 Seek(Vector3 pos, Vector3 vel, Vector3 target, float maxSpeed){ 
        
        Vector3 toTarget = target - pos;
        toTarget.y = 0f;                                 
        Vector3 desiredVelocity = toTarget.normalized * maxSpeed;

        
        return desiredVelocity - vel;
    }

    public static Vector3 Flee(Vector3 pos, Vector3 vel, Vector3 threat, float maxSpeed){ 
        Vector3 awayThreat = pos - threat;
        awayThreat.y = 0f;                                  

        Vector3 desiredVelocity = awayThreat.normalized * maxSpeed;
        return desiredVelocity - vel;
    }

    public static Vector3 Arrive(Vector3 pos, Vector3 target, Vector3 vel, float slowRadius, float maxSpeed){ 
        Vector3 toTarget = target - pos;
        toTarget.y = 0f;
        float dist = toTarget.magnitude;
        float speed = maxSpeed * Mathf.Min(dist / slowRadius, 1f);  
        Vector3 desired = toTarget.normalized * speed;
        
         return desired - vel;
    }
    public static Vector3 Pursue(Vector3 pos, Vector3 vel, Vector3 targetPos, Vector3 targetVel, float maxSpeed){ 
       float lookAheadTime = Vector3.Distance(pos, targetPos) / maxSpeed;    
        Vector3 predicted = targetPos + targetVel * lookAheadTime;


        return Seek(pos, vel, predicted, maxSpeed);
    }
    public static Vector3 Wander(Vector3 pos, Vector3 vel, ref float wanderAngle, float maxSpeed, float circleDistance = 3f, float circleRadius = 1.5f, float angleJitter = 0.5f){
        wanderAngle += Random.Range(-angleJitter, angleJitter);          //s mall  drift

        Vector3 forward = vel;
        forward.y = 0f;
        if (forward.sqrMagnitude > 0.001f) forward = forward.normalized;
        else forward = Vector3.forward;                                

        Vector3 circleCentre = pos + forward * circleDistance;       
        Vector3 carrot = circleCentre + new Vector3(Mathf.Cos(wanderAngle), 0f, Mathf.Sin(wanderAngle)) * circleRadius;
        return Seek(pos, vel, carrot, maxSpeed);
    }
    public static Vector3 Separation(Vector3 pos, System.Collections.Generic.IList<Vector3> neighbours, float radius, float maxSpeed){ 
        Vector3 total = Vector3.zero;
        foreach (Vector3 n in neighbours)
        {
            Vector3 away = pos - n;
            away.y = 0f;
            float d = away.magnitude;
            if (d > 0.001f && d < radius)
                total += away.normalized * (radius - d) / radius;        
        }
        return total * maxSpeed;
    }
    public static Vector3 Cohesion(Vector3 pos, Vector3 vel, Vector3 packcentre, float maxSpeed){ 
        return Seek(pos, vel, packcentre, maxSpeed);
    }
    public static Vector3 Alignment(Vector3 vel, Vector3 avgPackVel){ 
        Vector3 diff = avgPackVel -vel;
        diff.y = 0f;
        return diff;
    }
    public static Vector3 ObstacleAvoidance(Vector3 pos, Vector3 vel, float lookAhead, float agentRadius, LayerMask obstacles, float maxSpeed){
        Vector3 dir = vel;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return Vector3.zero;              
        dir = dir.normalized;

        RaycastHit hit;
        if (Physics.SphereCast(pos, agentRadius, dir, out hit, lookAhead, obstacles))
        {
            Vector3 normal = hit.normal;
            normal.y = 0f;
            float urgency = 1f - hit.distance / lookAhead;               // 1 = touchiong, 0 = far
            return normal.normalized * maxSpeed * urgency;
        }
        return Vector3.zero;
    }
    public static Vector3 KeepDistance(Vector3 pos, Vector3 vel, Vector3 target, float desiredDist, float maxSpeed) {
        Vector3 toTarget = target - pos;
        toTarget.y = 0f;
        float error = toTarget.magnitude - desiredDist;                  
        float speed = Mathf.Clamp(error / desiredDist, -1f, 1f) * maxSpeed;
        Vector3 desired = toTarget.normalized * speed;                   
        return desired - vel;
    }

    public static Vector3 Blend((Vector3 force, float weight)[] forces, float maxForce) { 
        Vector3 total = Vector3.zero;

        foreach (var f in forces)
        { 
            Vector3 scaled = f.force * f.weight;
            float remaining = maxForce - total.magnitude;
            if (remaining <= 0f) break;                                  
            total += Vector3.ClampMagnitude(scaled, remaining);
        }


        return total;
    } 
}
