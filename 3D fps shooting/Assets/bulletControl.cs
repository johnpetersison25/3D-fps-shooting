using UnityEngine;

public class BulletControl : MonoBehaviour
{
    public Rigidbody bulletRb;
    [SerializeField] float bulletSpeed = 50f;

    void Start()
    {
        // Give bullet forward velocity once when spawned
        bulletRb.linearVelocity = transform.forward * bulletSpeed;

        // Auto destroy after 2 seconds
        Destroy(gameObject, 2f);
    }

    void OnTriggerEnter(Collider other)
    {
        // Destroy when hitting something
        Destroy(gameObject);
    }
}
