using UnityEngine;
using UnityEngine.UI;


namespace MultiplayerSample.UI
{

    [RequireComponent(typeof(Button))]
    public sealed class BackButton : MonoBehaviour
    {
        MenuHandler _handler;

        void Awake()
        {
            _handler = GetComponentInParent<MenuHandler>(true);
            GetComponent<Button>().onClick.AddListener(() => _handler.Back());
        }

        void OnDestroy() =>
            GetComponent<Button>().onClick.RemoveAllListeners();
    }
}