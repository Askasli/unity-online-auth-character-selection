using UnityEngine;
using VContainer;
using VContainer.Unity;
using MultiplayerSample.Persistence;
using MultiplayerSample.UI; 

public class UILifetimeScope : LifetimeScope
{
    [Header("Scene references")]
    [SerializeField] private MenuHandler                 menuHandler;
    [SerializeField] private SaveSlotMenuController      saveSlotMenu;
    [SerializeField] private CharacterSelectUIController charSelectUI;
    [SerializeField] private LoginUIController           loginUIController;

    protected override void Configure(IContainerBuilder b)
    {
       
        b.RegisterComponent(menuHandler).As<IMenuActionHandler>();
        b.RegisterComponent(saveSlotMenu);
        b.RegisterComponent(charSelectUI);
        b.RegisterComponent(loginUIController);
    }
}