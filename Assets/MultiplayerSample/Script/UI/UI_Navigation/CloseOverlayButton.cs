using UnityEngine;
using UnityEngine.UI;


namespace MultiplayerSample.UI
{

    [RequireComponent(typeof(Button))]
    public sealed class CloseOverlayButton : MonoBehaviour
    {
        [Tooltip("Screen to close")]
        [SerializeField] private ScreenId target;

        private MenuHandler _handler;
        private Button _button;

        void Awake()
        {
            _handler = GetComponentInParent<MenuHandler>(true);
            
            if (_handler == null)
            {
                Debug.LogError("[CloseOverlayButton] MenuHandler not found in parent hierarchy.", this);
            }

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
                _handler.Close(target);
        }
    }
}