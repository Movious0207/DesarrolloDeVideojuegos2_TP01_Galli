using UnityEngine;

public class ShipLogic : MonoBehaviour
{

    public float turnSpeed = 100f;
    public float speed = 5f;
    [SerializeField] private GameObject prefabBullet;
    [SerializeField] private Transform tip;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float xrotation;
        float yrotation;

        if(Input.GetKey(KeyCode.W))
        {
            Vector3 nextPosition = transform.forward * speed * Time.deltaTime;

            transform.position += nextPosition;
        }

        if(Input.GetMouseButtonDown(0))
        {
            Instantiate(prefabBullet, tip.position, tip.rotation);
        }

        xrotation = Input.GetAxis("Mouse X");
        yrotation = Input.GetAxis("Mouse Y");

        transform.Rotate(-yrotation * turnSpeed * Time.deltaTime ,xrotation * turnSpeed * Time.deltaTime,0);
    }
}
