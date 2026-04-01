using UnityEngine;
using UnityEngine.UIElements;

namespace AcelRPG.UI.HUD
{
    /// <summary> 가상 조이스틱. 터치 드래그로 [-1,1] 범위의 2D 입력값을 생성. </summary>
    public class VirtualJoystick
    {
        private readonly VisualElement _area;
        private readonly VisualElement _bg;
        private readonly VisualElement _handle;
        private readonly float _radius;

        private bool _isDragging;
        private Vector2 _startPos;

        // 현재 조이스틱 입력값. x=좌우, y=전후. PlayerController.SetMoveInput에 전달.
        public Vector2 Value { get; private set; }

        public VirtualJoystick(VisualElement area, VisualElement bg, VisualElement handle)
        {
            _area = area;
            _bg = bg;
            _handle = handle;
            _radius = 50f;

            _area.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _area.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            _area.RegisterCallback<PointerUpEvent>(OnPointerUp);
            _area.RegisterCallback<PointerLeaveEvent>(e => ResetJoystick());
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            _isDragging = true;
            _startPos = evt.localPosition;
            _area.CapturePointer(evt.pointerId);
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (!_isDragging) return;
            Vector2 currentPos = evt.localPosition;
            Vector2 delta = currentPos - _startPos;
            if (delta.magnitude > _radius)
                delta = delta.normalized * _radius;
            _handle.style.translate = new Translate(delta.x, delta.y);
            Value = new Vector2(delta.x / _radius, -delta.y / _radius);
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            ResetJoystick();
            _area.ReleasePointer(evt.pointerId);
        }

        private void ResetJoystick()
        {
            _isDragging = false;
            _handle.style.translate = new Translate(0, 0);
            Value = Vector2.zero;
        }
    }
}
