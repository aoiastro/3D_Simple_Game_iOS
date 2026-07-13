using UnityEngine;
using UnityEngine.EventSystems;

namespace SimpleGame
{
    public sealed class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool IsPressed { get; private set; }
        public bool WasPressedThisFrame { get; private set; }

        private void LateUpdate()
        {
            WasPressedThisFrame = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsPressed = true;
            WasPressedThisFrame = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsPressed = false;
        }
    }
}
