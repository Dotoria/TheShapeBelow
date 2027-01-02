using UnityEngine;

namespace Util
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Camera _mainCamera;

        public static Camera MainCamera { get; private set; }

        public void Initialize()
        {
            MainCamera = _mainCamera;
        }
    }
}