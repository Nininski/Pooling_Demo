using UnityEngine;

public class CreatureBehaviour : MonoBehaviour, IPoolClient
{
    [HideInInspector] public SpawnPoints sp;
    public void Arise(Vector3 position, Quaternion rotation)
    {
        gameObject.SetActive(true);
        
        transform.SetPositionAndRotation(position, rotation); // cf transform.position = position; transform.rotation = rotation;
    }

    public void Fall()
    {
        gameObject.SetActive(false);
    }

    public void Teleport()
    {
        sp.Teleport(this);
    }

}
