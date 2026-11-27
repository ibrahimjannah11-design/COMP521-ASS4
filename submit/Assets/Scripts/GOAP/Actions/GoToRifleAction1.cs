using UnityEngine;

// DONE

public class GoToRifleAction : GoapAction
{
    public float arrive = 1.5f; 
    Rifle target;
    int riflesPrior;
    public override string Name { 
        get { 
            return "GoToRifle"; 
        } 
    }
    public override float Cost(WorldState s) 
    { 
        return 1f; 
    }                 
    public override bool IsApplicable(WorldState s) 
    { 
        return s.rifleKnown && !s.atRifle;    // caribou doesnt need evergy to go (to like m,aximize their survivability)
    }
    public override WorldState Apply(WorldState s) 
    { 
        s.atRifle = true;
        return s; 
    }            
    public override void Begin(Caribou c) 
    {
        riflesPrior = c.rifles;
        target = c.NearestRifle();
        if (target != null)
        {
            c.MoveTo(target.transform.position);
        }
    }
    public override bool Tick(Caribou c) 
    {
        if (c.rifles > riflesPrior)
        {
            return true;
        }
        if (target != null)
        {
            return c.HasArrived(arrive);
        }

        return false;
    }
    public override bool StillValid(Caribou c) 
    {
        if (target != null || c.rifles > riflesPrior)
        {
            return true;

        }


        // unlike w gotomoss, caribu can still go to rifle since liketheyre gonna defend themselves idk might change later (lol reword this !!)
        return false;
    }
}
