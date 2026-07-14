using UnityEngine;
using UnityEngine.Assertions;

namespace FlappyBird
{
    // Responsable de detección de puntos 
    public class ScoreVolume : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;

        void Awake()
        {
            Assert.IsNotNull(gameManager, "ERROR: falta GameManager");
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag(Constants.BIRD_TAG))
                gameManager.AddScore();
        }
    }
}
