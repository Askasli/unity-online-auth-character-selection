using System;
using MultiplayerSample.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace MultiplayerSample.Persistence
{
    public sealed class SaveSlotService : IStartable, IDisposable
    {
        readonly EventBus _bus;

        int _pendingSlot   = -1;
        int _pendingChar   = -1;
        public int SelectedCharacterId { get; private set; } = -1;
        public int SelectedSlotIndex  { get; private set; } = -1;

        [Inject]
        public SaveSlotService(EventBus bus) => _bus = bus;

        public void Start()
        {
            _bus.Subscribe<CharacterSelectedEvent>         (OnSelected);
            _bus.Subscribe<CharacterSelectionConfirmedEvent>(OnConfirmed);
        }

        void OnSelected(CharacterSelectedEvent e)
        {
            _pendingSlot = e.SlotIndex;
            _pendingChar = e.Info.Id;
            Debug.Log($"[SaveSlotService] Pending slot={_pendingSlot}, char={_pendingChar}");
        }

        void OnConfirmed(CharacterSelectionConfirmedEvent e)
        {
            if (_pendingSlot < 0 || e.CharacterId != _pendingChar)
                return;
            
            SaveSlotManager.SaveSlot(_pendingSlot, new SaveSlotData
            {
                IsOccupied  = true,
                CharacterId = e.CharacterId,
                Level       = 1
            });

            _bus.Publish(new SaveSlotsUpdatedEvent
            {
                AllSlots = SaveSlotManager.LoadSlots()
            });

            SelectedCharacterId = e.CharacterId;
            SelectedSlotIndex  = _pendingSlot;
            
            SceneManager.LoadScene("Hub");

            _pendingSlot = _pendingChar = -1;
        }

        public void Dispose()
        {
            _bus.Unsubscribe<CharacterSelectedEvent>         (OnSelected);
            _bus.Unsubscribe<CharacterSelectionConfirmedEvent>(OnConfirmed);
        }
    }
}
