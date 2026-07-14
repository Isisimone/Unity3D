using UnityEngine;
using UnityEngine.Assertions;

namespace FlappyBird
{

    // Responsable de detectar la condición de Victory
    public class VictoryVolume : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;

        void Awake()
        {
            Assert.IsNotNull(gameManager, "ERROR: falta gameManager");
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag(Constants.BIRD_TAG))
            {
                gameManager.Victory();
            }
        }
    }
}
