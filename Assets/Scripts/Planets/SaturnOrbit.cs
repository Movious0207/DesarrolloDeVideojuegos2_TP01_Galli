using UnityEngine;

public class SaturnOrbit : MonoBehaviour
{
    public Transform sun;
    public float rotationSpeed = 36840f;
    public float orbitSpeed = 9.6f;
    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
