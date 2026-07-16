using UnityEngine;
using UnityEngine.SceneManagement;

public class ShipCollider : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {   
        if(other.tag == "Planet")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);   
        }
    }
}
