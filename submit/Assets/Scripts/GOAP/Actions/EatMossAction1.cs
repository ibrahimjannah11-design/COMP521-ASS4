using UnityEngine;

// DONE
// wow these actions were actuallt fun to write

public class EatMossAction : GoapAction
{
    public override string Name { 
        get { 
            return "EatMoss"; 
        } 
    }

    public float eatDuration = 1f;      
    public float reach = 2f;           
    Moss target;
    float timer;

    public override float Cost(WorldState s)
    {
        return 1f;
    }

   
    public override bool IsApplicable(WorldState s)
    {
        return s.atMoss && s.energyLow;
    }

    
    
    public override WorldState Apply(WorldState s)
    {
        s.energyLow = false;
        s.atMoss = false;
        s.mossKnown = false;
        return s;
    }


    public override void Begin(Caribou c)
    {
        target = c.NearestMoss();
        timer = eatDuration;
        c.nav.ResetPath();              // stop walking while eating
    }


    public override bool Tick(Caribou c)
    {
        timer -= Time.deltaTime;
        if (timer > 0f)
        {
            return false;               // still eating
        }

        c.Eat(target);                  // restores energy and destroys the moss
        return true;
    }

    
    public override bool StillValid(Caribou c)
    {
        if (target == null)             //moss was destroyed
        {
            return false;
        }

        if (Vector3.Distance(c.transform.position, target.transform.position) > reach)
        {
            return false;               // not actulaly at the moss
        }

        Wolf w;
        if (c.WolfNearby(out w, c.wolfDangerRadius))
        {
            return false;               // wolf showed u,p stop eating e
        }

        return true;
    }
}