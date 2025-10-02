using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SpawnPoints : MonoBehaviour
{
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private GameObject prefab;

    private Pool<CreatureBehaviour> pool;

    [SerializeField] private Transform target;



    void Start()
    {
        pool = new(gameObject, prefab, 10);
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(cooldown);
            CreatureBehaviour creature = pool.Get();
            creature.sp = this;
            creature.GetComponent<NavMeshAgent>().SetDestination(target.position);

        }

    }

    public void Teleport(CreatureBehaviour creature)
    {
        pool.Add(creature);
    }
    
}
