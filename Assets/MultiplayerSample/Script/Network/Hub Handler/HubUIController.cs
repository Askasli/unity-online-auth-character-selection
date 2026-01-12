using UnityEngine;
using MultiplayerSample.Core;
using MultiplayerSample.Persistence;
using VContainer;

public class HubUIController : MonoBehaviour
{
    [Inject] EventBus _bus;

    void Awake()
    {
        _bus.Publish(new HubSceneLoadedEvent());
        _bus.Subscribe<PlayerSpawnedEvent>(OnPlayerSpawned);
        _bus.Subscribe<PlayerDespawnedEvent>(OnPlayerDespawned);

        _bus.Publish(new HubSceneLoadedEvent());
    }

    void OnDestroy()
    {
        _bus.Unsubscribe<PlayerSpawnedEvent>(OnPlayerSpawned);
        _bus.Unsubscribe<PlayerDespawnedEvent>(OnPlayerDespawned);
    }

    void OnPlayerSpawned(PlayerSpawnedEvent e)
    {
        Debug.Log("Player spawned");
    }

    void OnPlayerDespawned(PlayerDespawnedEvent e)
    {
     
    }
}