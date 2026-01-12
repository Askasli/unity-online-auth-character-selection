using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class ListSelectUIController<
        TInfo,
        TSlot, 
        TFilterButton, 
        TFilterValue>
    : MonoBehaviour
    where TSlot         : Component, IItemSlot<TInfo, TSlot>
    where TFilterButton : Component, IFilterButton<TFilterValue>
{
    [Header("Filter UI")]
    [SerializeField] protected TFilterButton[] filters;
    [SerializeField] protected Button          confirmButton;

    [Header("Slots List")]
    [SerializeField] protected TSlot     slotPrefab;
    [SerializeField] protected Transform slotsParent;

    protected List<TInfo> _allItems = new();
    protected List<TSlot> _slots    = new();
    protected TInfo        _selected;
    protected TFilterValue _currentFilter;

    protected virtual void Awake()
    {
        foreach (var fb in filters)
            fb.OnFilterClicked += OnFilterChanged;

        confirmButton.onClick.AddListener(OnInternalConfirm);
        confirmButton.interactable = false;
    }

    protected virtual void OnDestroy()
    {
        foreach (var fb in filters)
            fb.OnFilterClicked -= OnFilterChanged;

        confirmButton.onClick.RemoveListener(OnInternalConfirm);
    }
    public void PopulateItems(IEnumerable<TInfo> items)
    {
        // 1) Unsubscribe + remove old slots
        foreach (var s in _slots) s.OnClicked -= OnSlotClicked;
        foreach (var s in _slots) Destroy(s.gameObject);
        _slots.Clear();

        // 1) Unsubscribe + remove old slots
        _allItems = items.ToList();

        // 3) Create slot instances (initially hidden, will be toggled by filter)
        foreach (var info in _allItems)
        {
            var slot = Instantiate(slotPrefab, slotsParent);
            slot.Setup(info);
            slot.OnClicked += OnSlotClicked;
            slot.gameObject.SetActive(false);
            _slots.Add(slot);
        }

        // 4) Render and auto-select first visible item
        UpdateFilterHighlights();
        RebuildSlots();
        var first = _slots.FirstOrDefault(s => s.gameObject.activeSelf);
        if (first != null) OnSlotClicked(first);
    }

    private void OnFilterChanged(TFilterValue filter)
    {
        _currentFilter = filter;
        UpdateFilterHighlights();
        RebuildSlots();
    }

    protected virtual void UpdateFilterHighlights()
    {
        foreach (var fb in filters)
            fb.SetHighlight(
                EqualityComparer<TFilterValue>.Default
                          .Equals(fb.FilterValue, _currentFilter)
            );
    }

    protected virtual void RebuildSlots()
    {
        foreach (var slot in _slots)
        {
            bool match = FilterMatch(slot.GetInfo());
            slot.gameObject.SetActive(match);
            slot.SetSelected(
                match &&
                _selected != null &&
                EqualityComparer<TInfo>.Default.Equals(slot.GetInfo(), _selected)
            );
        }
        confirmButton.interactable = (_selected != null);
    }

    private void OnSlotClicked(TSlot slot)
    {
        foreach (var s in _slots)
            if (s.gameObject.activeSelf) s.SetSelected(false);

        slot.SetSelected(true);
        _selected = slot.GetInfo();
        OnItemSelected(_selected);
        confirmButton.interactable = true;
    }

    private void OnInternalConfirm()
    {
        if (_selected != null)
            OnConfirm(_selected);
    }

    // Реализуется в подклассах:
    protected abstract bool FilterMatch(TInfo info);
    protected abstract void OnItemSelected(TInfo info);
    protected abstract void OnConfirm(TInfo info);
}
