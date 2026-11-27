using UnityEngine;
using UnityEngine.AI;

public class SpawnManager : MonoBehaviour
{
    public GameObject treePrefab, mossPrefab, riflePrefab, wolfPrefab, caribouPrefab;
    public LayerMask blockingMask;          

    public int N = 10;    // may change l8r

    public bool TryFindFreePosition(float radius, out Vector3 pos)
    {
        pos = Vector3.zero;
        Vector2 size = GameManager.Instance.arenaSize;
        for (int n=0; n<N; n++)
        {
            // random point inside the arena 
            Vector3 p = new Vector3(Random.Range(-size.x / 2f, size.x / 2f), 0f, Random.Range(-size.y / 2f, size.y / 2f));
            NavMeshHit hit;

            if (NavMesh.SamplePosition(p, out hit, 2f, NavMesh.AllAreas) && !Physics.CheckSphere(hit.position, radius, blockingMask))
            {
                pos = hit.position;
                return true;
            }
        }
        
        return false;
    }

    public bool SpawnAtFreePosition(GameObject prefab, float radius)
    {
        Vector3 pos;
        if (!TryFindFreePosition(radius, out pos)) {
            return false;
        }

        Instantiate(prefab, pos, Quaternion.identity);
        Physics.SyncTransforms();   // make the new collider visibke to the next overlap check

        return true;
    }

    public bool SpawnInitialTrees(int n) {
        bool p = false;
        for (int i=0; i<n; i++)
        {
            if (SpawnAtFreePosition(treePrefab, 1.5f))
            {
                p = true;
            }
            
        }
        return p;
    }
    public bool SpawnTrees()  {
        bool p = false;
        for (int i=0; i<3; i++)
        {
            if (SpawnAtFreePosition(treePrefab, 1.5f))
            {
                p = true;
            }
        }
        return p;
    }
    public bool SpawnMoss()   {

        return SpawnAtFreePosition(mossPrefab, 1f);
    }
    public bool SpawnRifle()  {
        return SpawnAtFreePosition(riflePrefab, 0.5f);
    }
    public void SpawnWolfPack(int n)
    {
        for (int i=0; i<n; i++)
        {
            if (SpawnAtFreePosition(wolfPrefab, 1.5f))
            {
                p = true;
            }
        }
    }
    public void SpawnCaribou(int n)  
    { 
        for (int i=0; i<n; i++)
        {
            if (SpawnAtFreePosition(wolfPrefab, 1.5f))
            {
                p = true;
            }
        }
    }
}
