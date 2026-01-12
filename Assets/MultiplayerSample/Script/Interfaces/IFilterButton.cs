// IFilterButton.cs
using System;

public interface IFilterButton<TValue>
{
    event Action<TValue> OnFilterClicked;
    TValue FilterValue { get; }
    void SetHighlight(bool highlighted);
}