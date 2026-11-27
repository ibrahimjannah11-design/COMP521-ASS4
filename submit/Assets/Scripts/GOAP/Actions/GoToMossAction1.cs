using UnityEngine;

//DONE

public class GoToMossAction : GoapAction
{
    public float arrive = 1.5f; //giving spac e to moss to eat
    Moss target;// to be filled/defdined laterrr

    public override string Name { 
        get {
            return "GoToMoss"; 
        } 
    }
    public override float Cost(WorldState s) 
    { 
        return 1f; 
    }              
    public override bool IsApplicable(WorldState s) 
    { 
        return s.mossKnown && s.energyLow && !s.atMoss; 
    }  
    public override WorldState Apply(WorldState s) 
    { 
        s.atMoss = true;
        return s; 
    }           
    
    public override void Begin(Caribou c) 
    { 
        target = c.NearestMoss();
        if (target != null)
        {
            c.MoveTo(target.transform.position);
        }
        
    }
    public override bool Tick(Caribou c) 
    { 
        if (target != null)
        {
            return c.HasArrived(arrive);
        }

        return false;
    }
    public override bool StillValid(Caribou c) 
    { 
        if (target == null)
        {
            return false;

        }

        Wolf w;
        if (c.WolfNearby(out w, c.wolfDangerRadius))
        {
            return false;   // tge moose/caribou/whatever will abandon moss if senses danger
        }
        return true;
    }
}
