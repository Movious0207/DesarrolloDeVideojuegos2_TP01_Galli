using UnityEngine;

public class SunRotation : MonoBehaviour
{
    public Transform sun;
    public float orbitSpeed = 10f;
    public float rotationSpeed = 50f;
    void Update()
    {
        if (sun != null)
        {
            Vector3 sunPos = sun.position;
            transform.RotateAround(sunPos, Vector3.up, orbitSpeed * Time.deltaTime);
        }
        transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
    }
}
