using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

// Responsable de:
//      Canvas: Menú, HUD y botón de Play
//      Game Flow: Inicio, fin del juego
//      Puntuación

namespace FlappyBird
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] TMP_Text scoretMP_Text;
        [SerializeField] GameObject panel;
        [SerializeField] TMP_Text endTmp_Text;
        [SerializeField] TMP_Text endMessage;
        [SerializeField] Bird bird;
        [SerializeField] Button playButton;
        int score;

        void Awake()
        {
            Assert.IsNotNull(scoretMP_Text, "ERROR: falta scoretMP_Text");
            Assert.IsNotNull(panel, "ERROR: falta panel");
            Assert.IsNotNull(endTmp_Text, "ERROR: falta endTmp_Text");
            Assert.IsNotNull(endMessage, "ERROR: falta endMessage");
            Assert.IsNotNull(bird, "ERROR: falta bird");
            Assert.IsNotNull(playButton, "ERROR: falta playButton");

            panel.gameObject.SetActive(false);
            scoretMP_Text.gameObject.SetActive(false);
            playButton.gameObject.SetActive(true);
        }

        public void AddScore()
        {
            score++;
            scoretMP_Text.text = score.ToString();
        }

        public void GameOver()
        {
            SetupPanel(Constants.GAMEOVER_MESSAGE);
        }

        public void Victory()
        {
            SetupPanel(Constants.VICTORY_MESSAGE);
        }

        void SetupPanel(string message)
        {
            scoretMP_Text.gameObject.SetActive(false);
            endMessage.text = message;
            endTmp_Text.text = score.ToString();
            panel.SetActive(true);
            bird.SetActive(false);
            playButton.gameObject.SetActive(true);
        }

        public void StartGameFromEditor()
        {
            playButton.gameObject.SetActive(false);
            bird.SetActive(true);
            scoretMP_Text.gameObject.SetActive(true);
            score = 0;
            scoretMP_Text.text = score.ToString();
            panel.SetActive(false);
        }
    }
}
