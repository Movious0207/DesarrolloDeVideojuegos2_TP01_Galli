using UnityEngine;

public class EarthOrbit : MonoBehaviour
{
    public Transform sun;
    public float rotationSpeed = 1674f;
    public float orbitSpeed = 29.8f;
    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
