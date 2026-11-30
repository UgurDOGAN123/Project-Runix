using Runix.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace Runix.UI
{
    public class GameSpeedUI : MonoBehaviour
    {
        [SerializeField] int SpeedID;
        [SerializeField] Color MainColor = Color.white;
        [SerializeField] Color SelectedColor = Color.red;
        [SerializeField] GameSpeedManager speedManager;

        private void OnEnable()
        {
            speedManager.OnSpeedChanced += ChangeGameSpeed;
        }

        private void OnDisable()
        {
            speedManager.OnSpeedChanced -= ChangeGameSpeed;
        }

        void ChangeGameSpeed(int gameSpeed)
        {
            if (SpeedID == gameSpeed)
                GetComponent<Image>().color = SelectedColor;
            else
                GetComponent<Image>().color = MainColor;
        }
    }
}
