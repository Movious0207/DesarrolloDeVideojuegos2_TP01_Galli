using UnityEngine;

public class VenusOrbit : MonoBehaviour
{
    public Transform sun;
    public float rotationSpeed = 6.52f;
    public float orbitSpeed = 35f;
    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
