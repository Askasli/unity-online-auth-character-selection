using System.Linq;
using MultiplayerSample.Core;
using MultiplayerSample.UI;
using UnityEngine;
using VContainer;

namespace MultiplayerSample.Persistence
{
    public class SaveSlotMenuController : MonoBehaviour
    {
        [Inject] private EventBus _bus;
        [Inject] private CharacterDatabase _charDb;
        [Inject] private CharacterSelectUIController _charSelectUI;
        [Inject] private MenuHandler _menuHandler;

        [SerializeField] private SaveSlotUI slotPrefab;
        [SerializeField] private Transform slotParent;

        private SaveSlotData[] _slots;

        void Start()
        {
            _bus.Subscribe<SaveSlotsUpdatedEvent>(OnSlotsUpdated);
            _bus.Publish(new SaveSlotsUpdatedEvent
            {
                AllSlots = SaveSlotManager.LoadSlots()
            });
        }

        void OnSlotsUpdated(SaveSlotsUpdatedEvent e)
        {
            _slots = e.AllSlots;
            RebuildUI();
        }

        void RebuildUI()
        {
            foreach (Transform c in slotParent)
                Destroy(c.gameObject);

            for (int i = 0; i < _slots.Length; i++)
            {
                var ui = Instantiate(slotPrefab, slotParent);
                ui.Initialize(i, _charDb);
                ui.Setup(_slots[i]);
                
                ui.OnCreateClicked += idx =>
                {
                    Debug.Log($"[Slots] Create slot {idx}");

                    _bus.Publish(new CreateSlotRequestedEvent { SlotIndex = idx });
                    _charSelectUI.SetTargetSlot(idx);

                    _menuHandler.Close(ScreenId.Loading_Screen);
                    _menuHandler.Open (ScreenId.Characters_Selection);
                };
                
                ui.OnLoadClicked += idx =>
                {
                    Debug.Log($"[Slots] Load slot {idx}");

                    var slot = _slots[idx];

                    _bus.Publish(new CharacterSelectedEvent
                    {
                        SlotIndex = idx,
                        Info      = new CharacterInfo { Id = slot.CharacterId }
                    });
                };
                
                
                ui.OnSlotDeleted += idx =>
                {
                    Debug.Log($"[Slots] Delete slot {idx}");

                    SaveSlotManager.DeleteSlot(idx);

                    _bus.Publish(new SaveSlotsUpdatedEvent
                    {
                        AllSlots = SaveSlotManager.LoadSlots()
                    });
                };
            }
        }


        void OnDestroy()
        {
            _bus.Unsubscribe<SaveSlotsUpdatedEvent>(OnSlotsUpdated);
        }
    }
}