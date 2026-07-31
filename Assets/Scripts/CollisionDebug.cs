using UnityEngine;

public class CollisionDebug : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"COLLISION with: {collision.gameObject.name}");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"TRIGGER with: {other.gameObject.name}");
    }

    void Update()
    {
        Debug.Log($"Position: {transform.position}, isGrounded check needed");
    }
}
