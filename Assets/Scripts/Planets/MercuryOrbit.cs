using UnityEngine;

public class MercuryOrbit : MonoBehaviour
{
    public Transform sun;
    public float rotationSpeed = 10.83f;
    public float orbitSpeed = 47.4f;
    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
