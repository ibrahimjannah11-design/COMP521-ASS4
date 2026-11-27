using UnityEngine;
using UnityEngine.AI;

// DONE (i thinnnnk)

[RequireComponent(typeof(NavMeshAgent), typeof(GoapAgent))]
public class Caribou : MonoBehaviour
{
    public float maxEnergy = 100f;
    public float energy = 100f;
    public float drainPerSecondNearWolf = 5f;
    public float wolfDangerRadius = 15f;
    public int rifles;

    public NavMeshAgent nav;
    public GoapAgent brain;
    public LayerMask obstacleMask; // thi s is for trees blockingbview
    public Wolf seen;

    void Awake()
    {
        nav = GetComponent<NavMeshAgent>();
        brain = GetComponent<GoapAgent>();
    }

    void Start()
    {
        GameManager.Instance.caribou.Add(this);
    }

    void Update()
    {
        Wolf nearestWolf;

        if (WolfNearby(out nearestWolf, wolfDangerRadius))
        {
            this.energy -= drainPerSecondNearWolf * Time.deltaTime;
            this.energy = Mathf.Clamp(energy, 0f, maxEnergy);
        }
    }

    public bool WolfNearby(out Wolf nearest, float radius)
    {
        nearest = null;

        float closest = float.MaxValue;

        foreach (Wolf w in GameManager.Instance.wolves)
        {
            float d =
                Vector3.Distance(
                    w.transform.position,
                    this.transform.position);

            if (d <= radius && d < closest)
            {
                nearest = w;
                closest = d;
            }
        }

        return nearest != null;
    }

    public bool CanSeeWolf(out Wolf seen)
    {
        // visiibility functionnn

        seen = null;

        float closest = float.MaxValue;

        Vector3 eye =
            transform.position +
            Vector3.up * 0.5f;

        foreach (Wolf w in GameManager.Instance.wolves)
        {
            Vector3 toWolf =
                (w.transform.position + Vector3.up * 0.5f)
                - eye;

            float d = toWolf.magnitude;

            if (d < closest &&
                !Physics.Raycast(
                    eye,
                    toWolf.normalized,
                    d,
                    obstacleMask))
            {
                seen = w;
                closest = d;
            }

            // omg this is kinda like 557 wowowoow crazy
        }

        return seen != null;
    }

    public Moss NearestMoss()
    {
        Moss nearest = null;
        float closest = float.MaxValue;

        foreach (Moss m in Moss.All)
        {
            float d =
                Vector3.Distance(
                    m.transform.position,
                    this.transform.position);

            if (d < closest)
            {
                nearest = m;
                closest = d;
            }
        }

        return nearest;
    }

    public Rifle NearestRifle()
    {
        Rifle nearest = null;
        float closest = float.MaxValue;

        foreach (Rifle r in Rifle.All)
        {
            float d =
                Vector3.Distance(
                    r.transform.position,
                    this.transform.position);

            if (d < closest)
            {
                nearest = r;
                closest = d;
            }
        }

        return nearest;
    }

    public void MoveTo(Vector3 p)
    {
        nav.SetDestination(p);
    }

    public bool HasArrived(float tol)
    {
        if (nav.pathPending)
        {
            return false;
        }

        // compare on the ground plane only !! ignore height

        Vector3 toDest =
            nav.destination - transform.position;

        toDest.y = 0f;

        if (toDest.magnitude <= tol)
        {
            return true;
        }

        // unweachable

        if (nav.pathStatus != NavMeshPathStatus.PathComplete
            && nav.velocity.sqrMagnitude < 0.01f)
        {
            return true;
        }

        return false;
    }

    public void Eat(Moss m)
    {
        this.energy =
            Mathf.Min(
                maxEnergy,
                this.energy + m.energyRestored);

        Destroy(m.gameObject);
    }

    public void PickUp(Rifle r)
    {
        this.rifles++;
        Destroy(r.gameObject);
    }

    public void ShootWolf(Wolf target)
    {
        if (this.rifles > 0)
        {
            this.rifles--;

            foreach (Wolf w in GameManager.Instance.wolves)
            {
                w.OnGunshot(this.transform.position);
            }

            target.Die();
        }
    }

    public void Die()
    {
        GameManager.Instance.NotifyCaribouDied(this);
        Destroy(this.gameObject);
    }
}
