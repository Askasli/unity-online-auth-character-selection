using VContainer;
using VContainer.Unity;
using UnityEngine;

public class HubSceneScope : LifetimeScope
{
    [SerializeField] HubSpawnPoint spawnPoint;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(spawnPoint);
    }
}