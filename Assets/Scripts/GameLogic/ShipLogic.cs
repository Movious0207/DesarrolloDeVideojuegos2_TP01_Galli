using UnityEngine;

using UnityEngine.SceneManagement;

public class ShipLogic : MonoBehaviour
{

    [SerializeField] private float speed = 5.0f;

    [SerializeField] private float rotationSpeed = 100.0f;
    [SerializeField] private float pitchSpeed = 100.0f;
    [SerializeField] private float rollSpeed = 100.0f;

    [SerializeField] private GameObject prefabBullet;
    [SerializeField] private Transform tip;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical"); 
        float verticalInput = GetVerticalInput();      

        float yawInput = Input.GetAxis("Horizontal");  
        float pitchInput = Input.GetAxis("Mouse Y");    
        float rollInput = GetRollInput();               

        HandleRotation(pitchInput, yawInput, rollInput);
        HandleMovement(forwardInput, verticalInput);

        if(Input.GetMouseButtonDown(0))
        {
            Instantiate(prefabBullet, tip.position, tip.rotation);
        }
    }

    private float GetVerticalInput()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            return 1f;
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            return -1f;
        }
        return 0f;
    }

    private float GetRollInput()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            return 1f;
        }
        if (Input.GetKey(KeyCode.E))
        {
            return -1f; 
        }
        return 0f;
    }

    private void HandleRotation(float pitchInput, float yawInput, float rollInput)
    {
        float pitch = -pitchInput * pitchSpeed * Time.deltaTime;
        float yaw = yawInput * rotationSpeed * Time.deltaTime;
        float roll = rollInput * rollSpeed * Time.deltaTime;

        transform.Rotate(pitch, yaw, roll, Space.Self);
    }

    private void HandleMovement(float forwardInput, float verticalInput)
    {
        Vector3 forwardMovement = transform.forward * forwardInput;
        Vector3 verticalMovement = transform.up * verticalInput;
        Vector3 finalMovement = forwardMovement + verticalMovement;

        transform.Translate(finalMovement * (speed * Time.deltaTime), Space.World);
    }
}
