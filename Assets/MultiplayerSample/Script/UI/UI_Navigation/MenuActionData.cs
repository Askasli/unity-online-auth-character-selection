using UnityEngine;

namespace MultiplayerSample.UI
{
   
    public readonly struct MenuActionData
    {
        public MenuActionType Type     { get; }
        public string         TargetId { get; }   
        public Object         Payload  { get; }  

        public MenuActionData(MenuActionType type, string targetId, Object payload = null)
        {
            Type     = type;
            TargetId = targetId;
            Payload  = payload;
        }
    }
}