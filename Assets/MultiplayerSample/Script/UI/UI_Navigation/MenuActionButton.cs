using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;            

namespace MultiplayerSample.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class MenuActionButton : MonoBehaviour
    {
        [Header("Core")] [SerializeField] MenuActionType actionType = MenuActionType.OpenMenu;
        [SerializeField] string targetId; 

        [Header("Optional")] public UnityEvent onClickExtra;

        IMenuActionHandler _handler;

        public void Inject(IMenuActionHandler h) => _handler = h;

        void Awake() => GetComponent<Button>().onClick.AddListener(OnClick);
        void OnDestroy() => GetComponent<Button>().onClick.RemoveListener(OnClick);

        void OnClick()
        {
            _handler?.Handle(new MenuActionData(actionType, targetId));
            onClickExtra?.Invoke();
        }
    }
}