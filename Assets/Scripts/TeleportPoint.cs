using UnityEngine;

public class TeleportPoint : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out CreatureBehaviour creature)) // plutot que de chercher un composant, on cherche un composant qui a implémenté une interface 
        {
            creature.Teleport();
        }
    }
}
