using UnityEngine;
using UnityEngine.EventSystems;

namespace SimpleGame
{
    public sealed class TouchOrbitCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new(0f, 3.2f, -6.5f);
        [SerializeField] private float sensitivity = 0.12f;
        [SerializeField] private float minPitch = 12f;
        [SerializeField] private float maxPitch = 62f;

        private float yaw;
        private float pitch = 28f;

        public void Configure(Transform followTarget)
        {
            target = followTarget;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            UpdateRotationInput();

            var rotation = Quaternion.Euler(pitch, yaw, 0f);
            transform.SetPositionAndRotation(target.position + rotation * offset, rotation);
        }

        private void UpdateRotationInput()
        {
            for (var i = 0; i < Input.touchCount; i++)
            {
                var touch = Input.GetTouch(i);
                if (touch.phase != TouchPhase.Moved || EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    continue;
                }

                yaw += touch.deltaPosition.x * sensitivity;
                pitch = Mathf.Clamp(pitch - touch.deltaPosition.y * sensitivity, minPitch, maxPitch);
            }

            if (Input.touchCount == 0 && Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * sensitivity * 30f;
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sensitivity * 30f, minPitch, maxPitch);
            }
        }
    }
}
