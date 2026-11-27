using UnityEngine;

// DONE

public class PickUpRifleAction : GoapAction
{
    Rifle target;
    public float reach = 2f;
    public override string Name { 
        get { 
            return "PickUpRifle"; 
        } 
    }
    public override float Cost(WorldState s) 
    { 
        return 1f; 
    }                
    public override bool IsApplicable(WorldState s) 
    { 
        return s.atRifle; 
    }       
    public override WorldState Apply(WorldState s) 
    { 
        s.atRifle = false;
        s.rifleCount = Mathf.Min(s.rifleCount+1, 3 ); // leys cap cairbou's rifles to 3 (maybe more if too little?)
        s.rifleKnown = false;
        return s; 
    }            
    public override void Begin(Caribou c)
    {
        
        c.nav.ResetPath();
        target = c.NearestRifle();

        if (target != null && Vector3.Distance(c.transform.position, target.transform.position) > reach){
            target = null;// toooo far
        }
    }
    public override bool Tick(Caribou c) {
        if (target != null)
        {
            c.PickUp(target);
           
        }
        return true;
    }
    public override bool StillValid(Caribou c) {

        // try without this 
        // again, ignore wolf and focus on rifle
        // if (target == null)             // rifle was destroyed
        // {
        //     return false;
        // }

        // if (Vector3.Distance(c.transform.position, target.transform.position) > reach)
        // {
        //     return false;               // not actulaly at the rifle e
        // }

    
        return true;
    }
}
