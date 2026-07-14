using UnityEngine;

namespace FlappyBird
{
    public class KeyboardInput : MonoBehaviour, IInput
    {
        public bool IsFlappingClicked()
        {
            return Input.GetKeyDown(KeyCode.Space);
        }
    }
}
