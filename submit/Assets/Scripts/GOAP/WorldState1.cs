using System;

// DONE

public struct WorldState : IEquatable<WorldState>
{
    public bool wolfThreatNearby;    
    public bool wolfVisible;         
    public bool energyLow;           
    public bool mossKnown;           
    public bool atMoss;             
    public bool rifleKnown;          
    public bool atRifle;
    public int  rifleCount;          
    public bool safe;                
    //public bool CanSeeWolf; eredundatn
    public bool idle;
    

    public bool Equals(WorldState o) 
    {
        return wolfThreatNearby == o.wolfThreatNearby
            && wolfVisible == o.wolfVisible
            && energyLow == o.energyLow
            && mossKnown == o.mossKnown
            && atMoss == o.atMoss
            && rifleKnown == o.rifleKnown
            && atRifle == o.atRifle
            && rifleCount == o.rifleCount
            && safe == o.safe
            && idle == o.idle;

        // ughh theres gott abe a better way to do this but idk
    }
    public override bool Equals(object obj) 
    { 
        return obj is WorldState w && Equals(w); 
    }
    public override int GetHashCode() 
    { 
        int bits = 0;
        if (wolfThreatNearby) bits |= 1 << 0;
        if (wolfVisible)      bits |= 1 << 1;
        if (energyLow)        bits |= 1 << 2;
        if (mossKnown)        bits |= 1 << 3;
        if (atMoss)           bits |= 1 << 4;
        if (rifleKnown)       bits |= 1 << 5;
        if (atRifle)          bits |= 1 << 6;
        if (safe)             bits |= 1 << 7;
        if (idle)             bits |= 1 << 8;

        //again theres gotta be a vetetr way to do this

        return bits * 31 + rifleCount;
    }
}
