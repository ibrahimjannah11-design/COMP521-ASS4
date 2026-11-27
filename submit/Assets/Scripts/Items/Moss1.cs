using UnityEngine;
using System.Collections.Generic;

// DONE
public class Moss : MonoBehaviour
{
    public float energyRestored = 40f;

    public static List<Moss> All = new List<Moss>();

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }
}
