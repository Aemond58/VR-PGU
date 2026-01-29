using UnityEngine;

public class Force : MonoBehaviour
{
    public float power = 500.0f;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(new Vector3(0.0f, 0.0f, power));

    }
}
