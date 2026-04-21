using UnityEngine;

public class UranusOrbit : MonoBehaviour
{
    public Transform sun;
    public float rotationSpeed = 14794f;
    public float orbitSpeed = 6.8f;
    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
