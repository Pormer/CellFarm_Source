using System;
using UnityEngine;

namespace InputSystem
{
    public class PlayerInputMono : MonoBehaviour
    {
        [SerializeField] private PlayerInputSO inputData;

        private void Update()
        {
            inputData.InputUpdate();
        }

        private void OnDestroy()
        {
            inputData.ClearEvents();
        }
    }
}