// ClassFilterButton.cs
using System;
using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Button))]
public class ClassFilterButton : MonoBehaviour, IFilterButton<ClassType>
{
    [SerializeField] private ClassType filterClass;
    [SerializeField] private Image     iconImage;

    public event Action<ClassType> OnFilterClicked;
    public ClassType FilterValue => filterClass;

    private Button _button;
    void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(() => OnFilterClicked?.Invoke(filterClass));
        if (iconImage == null) iconImage = GetComponent<Image>();
    }

    public void SetHighlight(bool highlighted)
    {
        if (iconImage == null) return;
        var c = iconImage.color;
        c.a = highlighted ? 1f : .5f;
        iconImage.color = c;
    }
}