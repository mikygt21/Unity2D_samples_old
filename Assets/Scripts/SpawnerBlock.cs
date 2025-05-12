using UnityEngine;

public class SpawnerBlock : MonoBehaviour
{
    [SerializeField] GameObject objectToSpawn;
    [SerializeField] Transform spawnTr;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Instantiate(objectToSpawn, spawnTr.position, Quaternion.identity);
            GetComponent<BoxCollider2D>().enabled = false;
        }
    }
    
}
