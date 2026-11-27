using System.Collections.Generic;
using UnityEngine;

// DONE
public class GoapAgent : MonoBehaviour
{
    Caribou body;
    GoapPlanner planner = new GoapPlanner();
    List<GoapAction> allActions;
    Queue<GoapAction> currentPlan = new Queue<GoapAction>();
    GoapAction currentAction;
    Goal currentGoal;
    public float replanInterval = 0.5f;
    public float lowEnergyFraction = 0.4f;
    public float atItemDistance = 2f;
    float replanTimer;

   
   
    public IEnumerable<GoapAction> CurrentPlan { get { return currentPlan; } }
    public GoapAction CurrentAction { get { return currentAction; } }
    public Goal CurrentGoal { get { return currentGoal; } }

    void Awake() { body = GetComponent<Caribou>(); }

    void Start()
    {
        allActions = new List<GoapAction>
        {
            new EatMossAction(), new FleeAction(), new GoToMossAction(), new GoToRifleAction(), new IdleAction(), 
            new PickUpRifleAction(), new IdleAction(), new PickUpRifleAction(), new ShootWolfAction()
        };//wowowo so long

        goals = new List<Goal>
        {
            new NoThreatGoal(), new EliminateWolfGoal(), new RestoreEnergyGoal(), new GetArmedGoal(), new IdleGoal()
        };
    }

    void Update()
    {
        //ermmm might have to rework 
        if (currentAction != null)
        {
            if (!currentAction.StillValid(body))
            {
                currentAction.Abort(body);
                currentAction = null;
                currentPlan.Clear();
            }

            else if (currentAction.Tick(body))
            {
                currentAction = null;
            }
        }

       // fheck if theres a better plan occasionally (is that how u spell it)
       replanTimer -= Time.deltaTime;
        if (replanTimer <= 0f)
        {
            replanTimer = replanInterval;
            Replan(false);
        }


    }

  

    public WorldState BuildWorldState() 
    { 
        WorldState s = new WorldState();
        Wolf w;
        Moss moss = body.NearestMoss();
        Rifle rifle = body.NearestRifle();

        s.wolfThreatNearby = body.WolfNearby(out w, body.wolfDangerRadius);
        s.wolfVisible = body.CanSeeWolf(out w);
        s.energyLow = body.energy < lowEnergyFraction * body.maxEnergy;
        s.mossKnown = moss != null;
        s.atMoss = moss != null && IsAt(moss.transform.position);
        s.rifleKnown = rifle != null;
        s.atRifle = rifle != null && IsAt(rifle.transform.position);
        s.rifleCount = Mathf.Min(body.rifles, 3);      //recall:max 3 like in the um action
        s.safe = !s.wolfThreatNearby;
        s.idle = false;
        return s;
    }


    bool IsAt(Vector3 point)
    {
        Vector3 diff = point - body.transform.position;
        diff.y = 0f;
        return diff.magnitude <= atItemDistance;
    }



    Goal ChooseGoal(WorldState s) //pick cheapest
    { 
        Goal g = null;

    }
    void Replan() 
    {
        WorldState state = BuildWorldState();

        foreach (Goal g in goals)
        {
            if (!g.IsWanted(state) || g.IsSatisfied(state))
            {
                continue;
            }

            List<GoapAction> plan = planner.Plan(state, g, allActions);
            if (plan == null || plan.Count == 0)
            {
                continue;                               // cant reach try next
            }

            if (!force && currentGoal != null && g.Name == currentGoal.Name)
            {
                return;                                 // same goal as prior1
            }

            if (currentAction != null)
            {
                currentAction.Abort(body);
            }
            currentAction = null;
            currentPlan = new Queue<GoapAction>(plan);
            currentGoal = g;
            return;
        }
    }
}
