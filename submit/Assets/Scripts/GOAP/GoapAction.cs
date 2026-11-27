// abstract cklass for actions, nothing too interseting lowk
// DONE (obv lololol)
public abstract class GoapAction
{
    public abstract string Name {
        get; 
    }

    public abstract float Cost(WorldState s);

    public abstract bool IsApplicable(WorldState s);

    public abstract WorldState Apply(WorldState s);

    public abstract void Begin(Caribou c);

    public abstract bool Tick(Caribou c);

    public abstract bool StillValid(Caribou c);

    public virtual void Abort(Caribou c) { }
}
