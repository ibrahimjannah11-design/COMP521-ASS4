using System.Collections.Generic;
using UnityEngine;

// DONE

public class WolfPack : MonoBehaviour
{
    public static WolfPack Instance { get; private set; }
    public readonly List<Wolf> members = new List<Wolf>();
    public Caribou currentPrey;          
    public float AttackEnergyThreshold = 10f;

    public float followMin = 6f;           
    public float followMax = 15f;      
    public float surroundMin = 2.5f;    
    public float surroundMax = 8f;      
    public float preyLostTime = 5f;     
    float lastSeenTime;

    void Awake() 
    { 
        Instance = this; 
    }

    void Update()
    {
        if (currentPrey != null && Time.time - lastSeenTime > preyLostTime)
        {
            currentPrey = null;
        }
    }

    
    public Vector3 Centre()        
    { 
        if (members.Count == 0) return Vector3.zero;
        Vector3 sum = Vector3.zero;
        foreach (Wolf w in members) sum += w.transform.position;
        return sum / members.Count;
    }

    
    public float FollowDistance(Caribou prey)   
    { 
        return Mathf.Lerp(followMin, followMax, prey.energy / prey.maxEnergy);
    }

    
    public float SurroundRadius(Caribou prey)   
    { 
        return Mathf.Lerp(surroundMin, surroundMax, prey.energy / prey.maxEnergy);
    }

  
    public void ReportPrey(Caribou c) 
    { 
        if (currentPrey == null)
        {
            currentPrey = c;
        }
        if (c == currentPrey)
        {
            lastSeenTime = Time.time;   
        }
    }
}