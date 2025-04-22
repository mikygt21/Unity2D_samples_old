using UnityEngine;

public class SampleScript : MonoBehaviour
{
    [SerializeField] private float rotationAmount = 45f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Rotate(0f, 0f, rotationAmount);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, rotationAmount * Time.deltaTime);
    }
}
