using UnityEngine;

public class DestructibleBlock : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Destroy(transform.parent.gameObject);
            collision.attachedRigidbody.linearVelocityY = 0f;
        }
    }    
}
