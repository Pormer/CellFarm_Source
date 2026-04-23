using System;
using UnityEngine;

namespace InputSystem
{
    [CreateAssetMenu(fileName = "PlayerInput", menuName = "SO/Input", order = 0)]
    public class PlayerInputSO : ScriptableObject
    {
        public event Action<bool> OnTouch;
        public event Action<bool> OnHolding;

        public Vector2 TouchPosition { get; private set; }

        public void InputUpdate()
        {
            if (Input.touchCount <= 0) return;

            var touch = Input.GetTouch(0);
            
            // Check if touch started
            if (touch.phase == TouchPhase.Began)
            {
                TouchPosition = touch.rawPosition;
                OnTouch?.Invoke(true);
            }
            //Check if touch ended
            else if (touch.phase == TouchPhase.Ended)
            {
                OnTouch?.Invoke(false);
                OnHolding?.Invoke(false);
            }
            //Check holding
            else if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                TouchPosition = touch.position;
                OnHolding?.Invoke(true);
            }
        }

        public void ClearEvents()
        {
            OnTouch = null;
            OnHolding = null;
        }
    }
}