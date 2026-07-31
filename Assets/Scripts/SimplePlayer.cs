using UnityEngine;

public class SimplePlayer : MonoBehaviour
{
    void Start()
    {
        // 确保有 Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        // 确保有 Collider
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            gameObject.AddComponent<CapsuleCollider>();
        }
        
        // 设置 Rigidbody
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.freezeRotation = true;
        
        // 设置位置
        transform.position = new Vector3(0, 1, 0);
        
        Debug.Log("SimplePlayer initialized!");
    }
    
    void Update()
    {
        // 简单移动
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        
        Vector3 move = new Vector3(h, 0, v) * 5 * Time.deltaTime;
        transform.Translate(move);
    }
    
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"Collided with: {collision.gameObject.name}");
    }
}
