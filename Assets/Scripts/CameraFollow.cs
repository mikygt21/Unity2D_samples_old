using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform objectToFollow;
    [SerializeField] float cameraFollowSpeed = 2.5f;

    float initialZ = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialZ = transform.position.z;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 followedPosition = objectToFollow.position;
        transform.position = Vector3.Lerp(transform.position, new Vector3(followedPosition.x, followedPosition.y, initialZ), cameraFollowSpeed * Time.deltaTime);
    }
}
