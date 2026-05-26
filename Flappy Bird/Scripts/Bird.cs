using UnityEngine;
using UnityEngine.Assertions;

// Responsable del pájaro:
//      Movimiento (aleteo)
//      Detección del input 
//      Reseteo de posición
public class Bird : MonoBehaviour
{
    [SerializeField, Range(0, 10), Tooltip("Velocidad de aleteo m/s")] float speedY = 3f;
    [SerializeField, Range(0, 100), Tooltip("Velocidad horizontal m/s")] float speedX = 10f;
    [SerializeField, Range(0.5f, 10f)] float rotationMultiplier = 3;
    new Rigidbody rigidbody;
    Vector3 initialPosition;
    Quaternion initialRotation;
    bool isFlapping;

    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        Assert.IsNotNull(rigidbody, "ERROR: falta rigidbody");

        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    void Update()
    {
        UpdateInput();
        UpdateRotation();
    }

    void UpdateInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) & !isFlapping)
            isFlapping = true;
    }

    void UpdateRotation()
    {
        transform.rotation = Quaternion.Euler(
            0,
            0,
            rigidbody.linearVelocity.y * rotationMultiplier);
    }

    void FixedUpdate()
    {
        rigidbody.linearVelocity = new Vector3(speedX,
                                               rigidbody.linearVelocity.y,
                                               rigidbody.linearVelocity.z);

        if (isFlapping)
        {
            isFlapping = false;
            rigidbody.AddForce(Vector3.up * speedY, ForceMode.VelocityChange);
        }
    }

    public void SetActive(bool newValue)
    {
        if (newValue)
        {
            transform.position = initialPosition;
            transform.rotation = initialRotation;
            enabled = true;
        }
        else
        {
            enabled = false;
        }
    }
}
