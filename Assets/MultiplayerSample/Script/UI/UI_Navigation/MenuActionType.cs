namespace MultiplayerSample.UI
{
   
    public enum MenuActionType
    {
        OpenMenu,
        CloseMenu,
        SelectItem,
        ToggleMenu, 
        TriggerEvent
    }
    
    public enum ScreenId
    {
        None        = 0,
        MainMenu    = 1,
        Characters_Selection  = 2,
        Settings    = 3,
        FindGame_Survive_Mode = 4,
        Player_Information  = 5,
        Character_Loading = 6,
        Loading_Screen = 7,
        Connection_Screen = 8,
        PopupNotify = 101,
    }

}