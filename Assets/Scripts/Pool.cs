using System;
using System.Collections.Generic;
using UnityEngine;


public class Pool<T>
where T : IPoolClient // le type de T doit avoir implémenté le IPoolClient (ou classe enfant qui a implémenté le IPoolCLient)
{
    private GameObject anchor;
    private GameObject prefab;
    private Queue<T> queue = new();

    private int batch;
    public Pool(GameObject anchor, GameObject prefab, int batch) // batch = nbre d'objets qu'on met dans la queue
    {
        this.anchor = anchor;
        this.prefab = prefab;
        this.batch = batch;

        CreateBatch();
    }

    public void Add(T client)
    {
        queue.Enqueue(client);
        client.Fall();
    }

    public T Get()
    {
        if (queue.Count == 0) CreateBatch();
        
        T client = queue.Dequeue();
        client.Arise(anchor.transform.position, anchor.transform.rotation);
        return client;
    }

    private void CreateBatch()
    {
        for (int _ = 0; _ < batch; _++)
        {
            GameObject go = GameObject.Instantiate(prefab);
            if (go.TryGetComponent(out T client))
            {
                Add(client);
            }
            else
            {
                throw new ArgumentException("Prefab hasn't a IPoolClient as component");
            }
        }
    }
}
