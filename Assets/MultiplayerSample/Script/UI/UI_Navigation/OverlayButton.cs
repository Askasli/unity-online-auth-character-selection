using UnityEngine;
using UnityEngine.UI;



namespace MultiplayerSample.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class OverlayButton : MonoBehaviour
    {
        [Tooltip("Which ScreenId to open as an overlay")]
        private ScreenId target;

        private MenuHandler _handler;
        private Button _button;

        void Awake()
        {
            _handler = GetComponentInParent<MenuHandler>(true);
            if (_handler == null)
                Debug.LogError("OverlayButton: MenuHandler was not found in parent objects!");
            
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnClick);
        }

        void OnDestroy()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            if (_handler != null)
                _handler.Overlay(target);
        }
    }
}