using UnityEngine;

public class Bouncer : MonoBehaviour
{
    public float bounceForce = 500f;

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody otherRigidbody = collision.gameObject.GetComponent<Rigidbody>();
        if (otherRigidbody != null)
        {
            otherRigidbody.AddForce(Vector3.up * bounceForce);
        }
    }
}