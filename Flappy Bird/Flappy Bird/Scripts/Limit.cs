using UnityEngine;
using UnityEngine.Assertions;

namespace FlappyBird
{

    // Responsable de la condición de choque -> pérdida (GameOver)
    public class Limit : MonoBehaviour
    {
        [SerializeField] GameManager gameManager;

        void Awake()
        {
            Assert.IsNotNull(gameManager, "ERROR: falta GameManager");
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag(Constants.BIRD_TAG))
                gameManager.GameOver();
        }
    }
}
