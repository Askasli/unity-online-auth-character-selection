using System.Linq;
using MultiplayerSample.Core;
using MultiplayerSample.Persistence;
using UnityEngine;
using VContainer;              

public class CharacterSelectUIController :
    ListSelectUIController<
        CharacterInfo,
        CharacterSlotUI,
        ClassFilterButton,
        ClassType>
{
    [Inject] private CharacterDatabase _db;   
    [Inject] private EventBus          _bus;  

    [SerializeField] private PreviewPanel previewPanel;

    private int _slotIndex = -1;             

    protected override void Awake()
    {
        base.Awake();

        // Сonverting SO to DTO
        var infos = _db.allDefinitions.Select(def => new CharacterInfo {
            Id            = def.id,
            Name          = def.charName,
            Class         = def.classType,
            Icon          = def.icon,
            PreviewPrefab = def.previewPrefab,
            Description   = def.description
        });

        _currentFilter = ClassType.All;
        previewPanel.InitPools(infos);
        PopulateItems(infos);
    }
    
    public void SetTargetSlot(int slotIndex) => _slotIndex = slotIndex;
    protected override bool FilterMatch(CharacterInfo i) =>
        _currentFilter == ClassType.All || i.Class == _currentFilter;

    protected override void OnItemSelected(CharacterInfo i) =>
        previewPanel.Show(i);

    protected override void OnConfirm(CharacterInfo info)
    {
        Debug.Log($"[CharacterSelect] Confirm slot {_slotIndex}, char {info.Name}");

        _bus.Publish(new CharacterSelectedEvent
        {
            SlotIndex = _slotIndex,
            Info      = info          
        });

        _slotIndex = -1;
    }
}