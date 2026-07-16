using UnityEngine;

public class BulletLogic : MonoBehaviour
{
    [SerializeField] private float speed = 50f;

    [SerializeField] private float lifeTime = 3.0f;

    [SerializeField] private Rigidbody brigidbody;

    private void Start()
    {
        brigidbody = GetComponent<Rigidbody>();
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        brigidbody.AddForce(transform.forward * speed, ForceMode.Impulse);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Planet")
        {
            Destroy(other.gameObject);
            Destroy(gameObject);   
        }
    }
}
