// IItemSlot.cs
using System;

public interface IItemSlot<TInfo, TSlot>
    where TSlot : class
{
    event Action<TSlot> OnClicked;
    TInfo GetInfo();
    void Setup(TInfo info);
    void SetSelected(bool isSelected);
}