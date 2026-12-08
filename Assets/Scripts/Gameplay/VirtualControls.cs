using UnityEngine;
using UnityEngine.EventSystems;

namespace ShamlyFC.Gameplay
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public RectTransform handle;
        public float radius = 65f;
        public Vector2 Value { get; private set; }
        private RectTransform rect;

        private void Awake() { rect = transform as RectTransform; }
        public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }
        public void OnDrag(PointerEventData eventData)
        {
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out local)) return;
            Value = Vector2.ClampMagnitude(local / Mathf.Max(1f, radius), 1f);
            if (handle != null) handle.anchoredPosition = Value * radius;
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }

    public class VirtualActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public string action = "Shoot";
        public bool Pressed { get; private set; }
        public bool ConsumePress()
        {
            if (!Pressed) return false;
            Pressed = false;
            return true;
        }
        public void OnPointerDown(PointerEventData eventData) { Pressed = true; }
        public void OnPointerUp(PointerEventData eventData) { Pressed = false; }
    }
}
