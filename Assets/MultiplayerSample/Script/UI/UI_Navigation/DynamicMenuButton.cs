// ──────────────────────────────────────────────────────────────
// File: DynamicMenuButton.cs
// ──────────────────────────────────────────────────────────────

using UnityEngine;
using UnityEngine.EventSystems;

namespace MultiplayerSample.UI
{
    [RequireComponent(typeof(BoxCollider2D))] 
    public class DynamicMenuButton : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("Screen to close")]
        [SerializeField] ScreenId targetScreen;

        private MenuHandler _handler;

        void Awake()
        {
            _handler = GetComponentInParent<MenuHandler>(true);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            var current = _handler.CurrentScreen;
            if (current != ScreenId.None)
                _handler.Close(current);

      
            _handler.Open(targetScreen);
        }
    }
}