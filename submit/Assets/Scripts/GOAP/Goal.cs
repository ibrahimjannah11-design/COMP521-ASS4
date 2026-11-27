// DONE (perhaprs?)
// this was lowk satisfying to write
public abstract class Goal
{
    public abstract string Name 
    { 
        get; 
    }
    public abstract bool IsWanted(WorldState s);
    public abstract bool IsSatisfied(WorldState s);
    public virtual float Heuristic(WorldState s) 
    { 
        return 0f; 
    }
}

public class NoThreatGoal : Goal
{
    public override string Name 
    { 
        get 
        { 
            return "NoThreat"; 
        } 
    }
    public override bool IsWanted(WorldState s)
    { 
        return s.wolfThreatNearby; 
    }
    public override bool IsSatisfied(WorldState s) 
    { 
        return !s.wolfThreatNearby; 
    }
}

public class EliminateWolfGoal : Goal
{
    public override string Name 
    { 
        get 
        { 
            return "EliminateWolf"; 
        } 
    }
    public override bool IsWanted(WorldState s) 
    { 
        return s.wolfVisible && s.rifleCount > 0; 
    }
    public override bool IsSatisfied(WorldState s) 
    { 
        return !s.wolfVisible; 
    }
}

public class RestoreEnergyGoal : Goal
{
    public override string Name 
    { 
        get 
        { 
            return "RestoreEnergy"; 
        } 
    }
    public override bool IsWanted(WorldState s) 
    { 
        return s.energyLow && s.mossKnown; 
    }
    public override bool IsSatisfied(WorldState s) 
    { 
        return !s.energyLow; 
    }
}

public class GetArmedGoal : Goal
{
    public override string Name 
    { 
        get 
        { 
            return "GetArmed"; 
        } 
    }
    public override bool IsWanted(WorldState s) 
    { 
        return s.rifleKnown && s.rifleCount == 0; 
    }
    public override bool IsSatisfied(WorldState s) 
    { 
        return s.rifleCount > 0; 
    }
}

public class IdleGoal : Goal
{
    public override string Name 
    { 
        get 
        { 
            return "Idle"; 
        } 
    }
    public override bool IsWanted(WorldState s) 
    { 
        return s.safe; 
    }
    public override bool IsSatisfied(WorldState s) 
    { 
        return s.idle; 
    }
}



