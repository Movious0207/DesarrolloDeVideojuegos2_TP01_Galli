using UnityEngine;
using UnityEngine.SceneManagement;

public class ShipCollider : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
