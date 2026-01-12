using UnityEngine;

namespace MultiplayerSample.UI
{
    public sealed class ScreenView : MonoBehaviour
    {
        [Tooltip("Unique screen ID")]
        public ScreenId Id;
        [Tooltip("Hide on start?")]
        public bool HideOnStart = true;
        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
} 