using UnityEngine;
using UnityEngine.InputSystem;

namespace Util
{
    public class InputController : MonoBehaviour, InputManager.IPlayerActions
    {
        private InputManager _input;
        
        private Vector2 _inputXY;
        public static Vector2 Delta = Vector2.zero;
        
        private Vector2 _mouseInput;
        public static Vector2 Point = Vector2.zero;
        
        private bool _isBlocked;
        
        public void Initialize()
        {
            _input = new InputManager();
            _isBlocked = true;
        }

        public void SetBlocked(bool isBlocked)
        {
            _isBlocked = isBlocked;
            
            if (_isBlocked)
            {
                _input.Player.Move.performed -= OnMove;
                _input.Player.Move.canceled -= OnMoveCanceled;
                _input.Player.Point.performed -= OnPoint;
                _input.Player.Disable();
                
                Delta = Vector2.zero;
            }
            else
            {
                _input.Player.Enable();
                _input.Player.Move.performed += OnMove;
                _input.Player.Move.canceled += OnMoveCanceled;
                _input.Player.Point.performed += OnPoint;
            }
        }
        
        public void OnMove(InputAction.CallbackContext ctx)
        {
            _inputXY = ctx.ReadValue<Vector2>();
        }

        private void OnMoveCanceled(InputAction.CallbackContext ctx)
        {
            _inputXY = Vector2.zero;
        }

        public void OnPoint(InputAction.CallbackContext ctx)
        {
            _mouseInput = ctx.ReadValue<Vector2>();
        }

        private void Update()
        {
            if (_isBlocked)
                return;
            
            Delta = new Vector3(_inputXY.x, _inputXY.y, 0f);
            Point = _mouseInput;
        }
    }
}