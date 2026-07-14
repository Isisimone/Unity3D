using UnityEngine;

namespace FlappyBird
{
    public class ButtonInput : MonoBehaviour, IInput
    {
        bool isClicked;

        public bool IsFlappingClicked()
        {
            if (isClicked)
            {
                isClicked = false;
                return true;
            }
            else
                return false;
        }

        public void ButtonClickedFromEditor()
        {
            isClicked = true;
        }
    }
}
