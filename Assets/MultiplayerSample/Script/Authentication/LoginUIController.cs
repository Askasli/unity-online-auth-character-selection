using MultiplayerSample.Core;
using MultiplayerSample.Persistence;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace MultiplayerSample.UI
{
    public class LoginUIController : MonoBehaviour
    {
        [SerializeField] private Button loginButton;
        
        private AuthenticationHandler _authHandler;
        private EventBus              _eventBus;

        [Inject] private MenuHandler                   _menuHandler;
        [Inject] private CharacterSelectUIController   _charSelectUI;

        [Inject]
        public void Construct(AuthenticationHandler authHandler, EventBus eventBus)
        {
            _authHandler = authHandler;
            _eventBus    = eventBus;
        }

        private void Awake()
        {
            loginButton.onClick.AddListener(OnLoginButtonClick);
            _eventBus.Subscribe<LoginSuccessEvent>(OnLoginSuccess);
        }

        private void OnDestroy()
        {
            loginButton.onClick.RemoveListener(OnLoginButtonClick);
            _eventBus.Unsubscribe<LoginSuccessEvent>(OnLoginSuccess);
        }

        private void OnLoginButtonClick()
        {
            string userName = GenerateRandomUserName();
            _authHandler.SendLogin(userName);
            Debug.Log($"[LoginUI] Login request sent: {userName}");
        }

        private void OnLoginSuccess(LoginSuccessEvent _)
        {
            Debug.Log("[LoginUI] Login successful, choosing next step");
            bool testMode = SaveSystemConfig.IsTestMode;
            Debug.Log($"[LoginUI] IsTestMode = {testMode}");
            
            if (testMode)
            {
                _menuHandler.Open(ScreenId.Loading_Screen);
                _menuHandler.Close(ScreenId.Connection_Screen);
                return;
            }
            
            var slots = SaveSlotManager.LoadSlots();
            Debug.Log($"[LoginUI] Loaded {slots.Length} slots");
            
            if (slots.Length == 0 || !slots[0].IsOccupied)
            {
                Debug.Log("[LoginUI] No occupied slot → going to Character Selection");
                _eventBus.Publish(new CreateSlotRequestedEvent { SlotIndex = 0 });
                _charSelectUI.SetTargetSlot(0);
                _menuHandler.Open   (ScreenId.Characters_Selection);
                _menuHandler.Close  (ScreenId.Connection_Screen);
            }
            else
            {
                int charId = slots[0].CharacterId;
                Debug.Log($"[LoginUI] Slot 0 occupied (CharacterId={charId}) → sending selection to server");
                
                _eventBus.Publish(new CharacterSelectedEvent
                {
                    SlotIndex = 0,
                    Info      = new CharacterInfo { Id = charId }
                });
            }
        }

        private string GenerateRandomUserName()
        {
            string[] adjectives = { "Swift", "Brave", "Silent", "Fierce", "Clever" };
            string[] nouns      = { "Wolf",  "Eagle", "Tiger",  "Lion",   "Fox"    };
            string adj = adjectives[Random.Range(0, adjectives.Length)];
            string noun = nouns[Random.Range(0, nouns.Length)];
            int num = Random.Range(100, 999);
            return $"{adj}{noun}{num}";
        }
    }
}
