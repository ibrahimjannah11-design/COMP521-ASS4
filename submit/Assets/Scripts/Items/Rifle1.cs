using UnityEngine;
using System.Collections.Generic;

// DONE
public class Rifle : MonoBehaviour
{
    public static List<Rifle> All = new List<Rifle>();

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }

    // this is called when soemthng else collides with rifle
    void OnTriggerEnter(Collider other)
    {
        Caribou c = other.GetComponent<Caribou>();

        if (c != null)
        {
            c.PickUp(this);
        }
    }
}