using UnityEngine;

// DONE

public class ShootWolfAction : GoapAction
{
    Wolf victim; // rip wolfie
    public override string Name { 
        get {
            return "ShootWolf"; 
        } 
    }
    public override float Cost(WorldState s) 
    { 
        return 0.5f; // !! make cheaper than flee so its proiritized
    }                 
    public override bool IsApplicable(WorldState s) 
    { 
        return s.rifleCount > 0 && s.wolfVisible; 
    }       
    public override WorldState Apply(WorldState s) 
    { 
        s.rifleCount--;
        s.wolfVisible = false;
        s.wolfThreatNearby = false;
        
        return s; 
    }            
    public override void Begin(Caribou c) 
    {
        c.nav.ResetPath();
        c.CanSeeWolf(out victim); 
    }
    public override bool Tick(Caribou c) 
    {
        if (victim != null)
        {
            c.ShootWolf(victim);
            return true;
        } 
        return false;
    }
    public override bool StillValid(Caribou c) 
    { 
        if (victim != null && c.rifles >0)
        {
            return true;
        }
        return false; 
    }
}
