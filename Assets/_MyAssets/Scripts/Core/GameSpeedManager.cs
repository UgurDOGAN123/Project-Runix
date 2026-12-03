using System;
using UnityEngine;

namespace Runix.Managers
{
    public class GameSpeedManager : MonoBehaviour
    {
        [SerializeField] float currentSpeed = 1;
        [SerializeField] GameObject EscPanel;

        public event Action<float> OnSpeedChanged;
        private void Start()
        {
            ChangeGameSpeed(1);
        }
        private void OnDestroy()
        {
            Time.timeScale = 1;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                EscPanelActive();
            }
            if (EscPanel.activeInHierarchy)
                return;

            if (Input.GetKeyDown(KeyCode.Tab))
            {
                NextSpeed();
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                if (Time.timeScale != 0)
                    ChangeGameSpeed(0);
                else
                    ChangeGameSpeed(currentSpeed);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                ChangeGameSpeed(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                ChangeGameSpeed(1.5f);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                ChangeGameSpeed(2);
            }
        }

        // tab fonk
        void NextSpeed()
        {
            if (currentSpeed != 3)
                ChangeGameSpeed(currentSpeed + 1);
            else
                ChangeGameSpeed(1);
        }

        //space, 1,2,3 fonk
        public void ChangeGameSpeed(float speed)
        {
            if (speed != 0)
                currentSpeed = speed;

            Time.timeScale = speed;
            OnSpeedChanged?.Invoke(speed);
        }

        //esc fonk
        void EscPanelActive()
        {
            EscPanel.SetActive(!EscPanel.activeInHierarchy);
            if (EscPanel.activeInHierarchy)
            {
                ChangeGameSpeed(0);
            }
            else
            {
                ChangeGameSpeed(currentSpeed);
            }
        }
    }
}
