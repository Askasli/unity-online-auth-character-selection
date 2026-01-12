// CharacterSlotUI.cs
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class CharacterSlotUI : MonoBehaviour,
    IItemSlot<CharacterInfo, CharacterSlotUI>
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Button slotButton;

    public event Action<CharacterSlotUI> OnClicked;
    private CharacterInfo _info;
    private Color _defaultBgColor;

    void Awake()
    {
        if (slotButton == null)
            Debug.LogError("[CharacterSlotUI] SlotButton is not assigned.", this);
        else
            slotButton.onClick.AddListener(HandleClick);

        if (backgroundImage != null)
            _defaultBgColor = backgroundImage.color;
    }

    private void HandleClick() => OnClicked?.Invoke(this);

    void OnDestroy()
    {
        if (slotButton != null)
            slotButton.onClick.RemoveListener(HandleClick);
        OnClicked = null;
    }

    public void Setup(CharacterInfo info)
    {
        _info = info;
        if (iconImage  != null) iconImage.sprite = info.Icon;
        if (nameText   != null) nameText.text   = info.Name;
        SetSelected(false);
    }

    public CharacterInfo GetInfo() => _info;

    public void SetSelected(bool isSelected)
    {
        if (backgroundImage != null)
            backgroundImage.color = isSelected
                ? Color.white
                : _defaultBgColor;
        if (nameText != null)
            nameText.color = isSelected
                ? Color.yellow
                : Color.white;
    }

  
}