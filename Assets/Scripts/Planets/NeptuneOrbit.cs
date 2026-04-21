using UnityEngine;

public class NeptuneOrbit : MonoBehaviour
{
    public Transform sun;
    public float rotationSpeed = 9719f;
    public float orbitSpeed = 5.4f;
    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(sun.position, Vector3.up, orbitSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
