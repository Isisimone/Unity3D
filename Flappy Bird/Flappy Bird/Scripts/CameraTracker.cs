using UnityEngine;
using UnityEngine.Assertions;

namespace FlappyBird
{

    // Responsable del seguimiento de la cámara al target
    public class CameraTracker : MonoBehaviour
    {
        [SerializeField] Transform targetTransform;
        Vector3 offset;

        void Awake()
        {
            Assert.IsNotNull(targetTransform, "ERROR: falta target");
            // Vector que inicia en el target y va a la cámara
            offset = transform.position - targetTransform.position;
        }

        void LateUpdate()
        {
            // Mantengo fijo la posición inicial en la "y" y la "z"
            transform.position = new Vector3(
                targetTransform.position.x + offset.x,
                transform.position.y,
                transform.position.z);
        }
    }
}
