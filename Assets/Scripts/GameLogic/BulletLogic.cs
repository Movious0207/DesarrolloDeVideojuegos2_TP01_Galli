using UnityEngine;

public class BulletLogic : MonoBehaviour
{
    public float speed = 50f;

    void Start()
    {
        Destroy(gameObject,1f);
    }

    void Update()
    {
        Vector3 nextposition = transform.forward * speed * Time.deltaTime;

        transform.position += nextposition;
    }

    void OnTriggerEnter(Collider other)
    {


        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
