
using UnityEngine;
using UnityEngine.EventSystems;


namespace MultiplayerSample.UI
{
    [RequireComponent(typeof(BoxCollider2D))] // or Collider/UI‑Raycaster
    public sealed class MenuButton : MonoBehaviour, IPointerClickHandler
    {
        [Header("Screens to open")]
        [SerializeField] private ScreenId[] openScreens;

        [Header("Screens to close")]
        [SerializeField] private ScreenId[] closeScreens;

        [Header("Close all other screens?")]
        [SerializeField] private bool closeOthers = false;

        MenuHandler _handler;

        void Awake() =>
            _handler = GetComponentInParent<MenuHandler>(true);

        public void OnPointerClick(PointerEventData _)
        {
            // 1) Close an explicit list of screens
            foreach (var id in closeScreens)
                _handler.Close(id);

            // 2) Open requested screens
            foreach (var id in openScreens)
            {
                if (closeOthers)
                    _handler.Switch(id); // Close all others and open this one
                else
                    _handler.Open(id);   // Add on top (overlay)
            }
        }
    }
}