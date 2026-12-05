using Runix.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace Runix.UI
{
    public class GameSpeedUI : MonoBehaviour
    {
        [SerializeField] float SpeedID;
        [SerializeField] Color MainColor = Color.white;
        [SerializeField] Color SelectedColor = Color.red;
        [SerializeField] GameSpeedManager speedManager;
        Image myImage;

        private void Awake()
        {
            myImage = GetComponent<Image>();
        }

        private void OnEnable()
        {
            speedManager.OnSpeedChanged += ChangeGameSpeed;
        }

        private void OnDisable()
        {
            speedManager.OnSpeedChanged -= ChangeGameSpeed;
        }

        void ChangeGameSpeed(float gameSpeed)
        {
            if (SpeedID == gameSpeed)
                myImage.color = SelectedColor;
            else
                myImage.color = MainColor;
        }
    }
}
