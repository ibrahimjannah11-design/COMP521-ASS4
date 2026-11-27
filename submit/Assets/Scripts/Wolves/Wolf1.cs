using UnityEngine;
using System.Collections.Generic;

// DONE

public enum WolfState { Roam, Follow, Surround, Attack, Scatter }

public class Wolf : MonoBehaviour
{
    public float maxSpeed = 5f; 
    public float maxForce = 10f;
    public float visionRange = 25f;
    public float gunshotDetectRange = 30f;
    public float scatterDuration = 3f;
    public float stopSpeed = 0.3f;        
    public float attackRange = 1.5f;      
    public float agentRadius = 0.5f;
    public float separationRadius = 2.5f; 
    public LayerMask obstacleMask; 

    public WolfState state = WolfState.Roam;
    Vector3 velocity;
    float wanderAngle;
    float scatterTimer;
    Vector3 lastShotPos;
    //static List<Wolf> All = new List<Wolf>();
    readonly List<Vector3> otherWolfPositions = new List<Vector3>();
// / FIX ROTATION
    public Vector3 modelCorrection = new Vector3(90f, 0f, 0f);

    void Start()
    {
        
        
        GameManager.Instance.wolves.Add(this);
        WolfPack.Instance.members.Add(this);

        // fix rotation
        transform.rotation = Quaternion.Euler(modelCorrection);
    }

    void Update()
    {
        if (GameManager.Instance.gameOver) {
            return;
        }

        UpdateState(); 
        Vector3 f = ComputeSteering(); 
        f.y = 0f;


        velocity += f * Time.deltaTime;                      
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);  
        velocity.y = 0f;

        transform.position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(velocity) * Quaternion.Euler(modelCorrection);
    }


    void UpdateState() {

        WolfPack pack = WolfPack.Instance;
        if (state == WolfState.Scatter)
        {
            scatterTimer-=Time.deltaTime;
            if (scatterTimer <= 0f)
            {
                state = WolfState.Roam;
            } 
            return;
        }
        Caribou seen = SeePrey();
        if (seen!= null)
        {
            pack.ReportPrey(seen);  //add prey to pack
        }

        Caribou prey = pack.currentPrey;

        switch (state)
        {
            
     
            case WolfState.Roam:
           
                if (pack.currentPrey != null)
                {
                    state = WolfState.Follow;   // follow prey if existd
                }
                break;
            

            case WolfState.Follow:
            
                if (pack.currentPrey == null)
                {
                    state = WolfState.Roam;
                    break;
                }

                if (pack.currentPrey.nav.velocity.magnitude < stopSpeed)
                {
                    state = WolfState.Surround; // surroundif prey stoppde
                }
                break;
            

            case WolfState.Surround:
            
                if (pack.currentPrey == null)
                {
                    state = WolfState.Roam;
                    break;
                }
                if (pack.currentPrey.nav.velocity.magnitude >= stopSpeed)
                {
                    state = WolfState.Follow;
                }

                else if (prey.energy <= pack.AttackEnergyThreshold)
                {
                    state = WolfState.Attack;
                }
                break;

            case WolfState.Attack:

                if (prey == null)
                {
                    state = WolfState.Roam;
                    break;

                }

                if (Vector3.Distance(transform.position, prey.transform.position) <= attackRange)
                {
                    prey.Die();
                    pack.currentPrey = null;
                    state = WolfState.Roam;
                }
                break;
            
        }
    }

    Vector3 ComputeSteering() //ugh so looooong
    {
        WolfPack pack = WolfPack.Instance;
        Vector3 pos = transform.position;

        
        otherWolfPositions.Clear();
        foreach (Wolf w in pack.members)
        {
            if (w != this) 
            {
                otherWolfPositions.Add(w.transform.position);
            }
        }
            

        Vector3 avoid = SteeringBehaviours.ObstacleAvoidance(pos, velocity, 5f, agentRadius, obstacleMask, maxSpeed);
        Vector3 separate = SteeringBehaviours.Separation(pos, otherWolfPositions, separationRadius, maxSpeed);
        Caribou prey = pack.currentPrey;

        switch (state)
        {
            case WolfState.Roam:
            {
                Vector3 wander = SteeringBehaviours.Wander(pos, velocity, ref wanderAngle, maxSpeed);

                Vector3 cohere = SteeringBehaviours.Cohesion(pos, velocity, pack.Centre(), maxSpeed);

                return SteeringBehaviours.Blend(new (Vector3, float)[] {
                    (avoid, 1f), (separate, 0.8f), (cohere, 0.5f), (wander, 0.6f) }, maxForce);
            }

            case WolfState.Follow:
            {
                if (prey == null) 
                {
                    return Vector3.zero;
                }
                Vector3 keep = SteeringBehaviours.KeepDistance(pos, velocity, prey.transform.position, pack.FollowDistance(prey), maxSpeed);
                Vector3 cohere = SteeringBehaviours.Cohesion(pos, velocity, pack.Centre(), maxSpeed);
                return SteeringBehaviours.Blend(new (Vector3, float)[] {
                    (avoid, 1f), (keep, 1f), (separate, 0.5f), (cohere, 0.2f) }, maxForce);
            }

            case WolfState.Surround:
            {
                
                if (prey == null) 
                {
                    return Vector3.zero;
                }
                Vector3 keep = SteeringBehaviours.KeepDistance(pos, velocity, prey.transform.position, pack.SurroundRadius(prey), maxSpeed);
                return SteeringBehaviours.Blend(new (Vector3, float)[] {
                    (avoid, 1f), (separate, 1f), (keep, 1f) }, maxForce);
            }

            case WolfState.Attack:
            {
                if (prey == null) 
                {
                    return Vector3.zero;
                }
                Vector3 chase = SteeringBehaviours.Pursue(pos, velocity, prey.transform.position, prey.nav.velocity, maxSpeed);
                return SteeringBehaviours.Blend(new (Vector3, float)[] {
                    (avoid, 1f), (chase, 1f), (separate, 0.3f) }, maxForce);
            }

            case WolfState.Scatter:
            {
                Vector3 flee = SteeringBehaviours.Flee(pos, velocity, lastShotPos, maxSpeed);
                return SteeringBehaviours.Blend(new (Vector3, float)[] {
                    (avoid, 1f), (flee, 1f) }, maxForce);
            }
        }
        return Vector3.zero;
    }

    Caribou SeePrey()   
    {
        Vector3 eye = transform.position + Vector3.up * 0.5f;
        foreach (Caribou c in GameManager.Instance.caribou)
        {
            Vector3 toPrey = c.transform.position + Vector3.up * 0.5f - eye;
            float dist = toPrey.magnitude;
            if (dist > visionRange) continue;

            if (!Physics.Raycast(eye, toPrey.normalized, dist, obstacleMask))
            {
                return c;
    
            }
        }
         
        return null;
    }
    
    public void OnGunshot(Vector3 origin) 
    { 
        if (Vector3.Distance(transform.position, origin) <= gunshotDetectRange)
        {
            state = WolfState.Scatter;
            scatterTimer = scatterDuration;
            lastShotPos = origin;
        }
    }
   
    public void Die() { 
        GameManager.Instance.NotifyWolfDied(this); 
        WolfPack.Instance.members.Remove(this);
        Destroy(this.gameObject); 
    }
}
