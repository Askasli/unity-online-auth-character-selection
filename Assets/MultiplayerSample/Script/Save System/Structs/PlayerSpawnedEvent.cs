namespace MultiplayerSample.Persistence
{
    public struct PlayerSpawnedEvent
    {
        public int PlayerId;
        public string UserName;
    }
    
    public struct PlayerDespawnedEvent
    {
        public int PlayerId;
    }
    
    public struct HubSceneLoadedEvent { }
    
    
}
