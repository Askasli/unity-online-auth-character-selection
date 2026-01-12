// 1) События

namespace MultiplayerSample.Persistence
{
    public struct CreateSlotRequestedEvent
    {
        public int SlotIndex;
    }

    public struct CharacterSelectedEvent
    {
        public int SlotIndex;
        public CharacterInfo Info;
    }

    public struct SaveSlotsUpdatedEvent
    {
        public SaveSlotData[] AllSlots;
    }
    
    public struct CharacterSelectionConfirmedEvent
    {
        public int CharacterId { get; set; }
    }
}