using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SimpleGame
{
    public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform knob;
        [SerializeField] private float radius = 72f;

        private RectTransform rectTransform;

        public Vector2 Value { get; private set; }

        public void Configure(RectTransform knobTransform)
        {
            knob = knobTransform;
        }

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rectTransform,
                    eventData.position,
                    eventData.pressEventCamera,
                    out var localPoint))
            {
                return;
            }

            var clamped = Vector2.ClampMagnitude(localPoint, radius);
            Value = clamped / radius;

            if (knob != null)
            {
                knob.anchoredPosition = clamped;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;

            if (knob != null)
            {
                knob.anchoredPosition = Vector2.zero;
            }
        }
    }
}
