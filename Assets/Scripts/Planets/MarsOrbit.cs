using UnityEngine;

public class MarsOrbit : MonoBehaviour
{
    public Transform sun;
    public float rotationSpeed = 866f;
    public float orbitSpeed = 24.1f;
    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
