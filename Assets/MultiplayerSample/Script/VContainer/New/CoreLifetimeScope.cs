using UnityEngine;
using VContainer;
using VContainer.Unity;
using DarkRift.Client.Unity;
using MultiplayerSample.Core;
using MultiplayerSample.Networking;
using MultiplayerSample.Persistence;


public class CoreLifetimeScope : LifetimeScope
{
    [Header("Static assets")]
    [SerializeField] CharacterDatabase characterDB;
    [SerializeField] UnityClient      unityClientPrefab;
    
    
    protected override void Awake()
    {
        // Живёт всю сессию
        DontDestroyOnLoad(gameObject);
        base.Awake();
    }

    protected override void Configure(IContainerBuilder b)
    {
        Debug.Log("[CoreLifetimeScope] Configure() — registering EventBus and core services");
        
        b.Register<EventBus>(Lifetime.Singleton);
        
        // Network service and message dispatcher
        var clientObj = Instantiate(unityClientPrefab, transform);
        clientObj.name = unityClientPrefab.name;
        var unityClient = clientObj.GetComponent<UnityClient>();
        b.RegisterInstance(unityClient);

        b.Register<INetworkService, NetworkService>(Lifetime.Singleton);
        b.Register<MessageDispatcher>(Lifetime.Singleton);

        // Authentication
        b.Register<AuthenticationHandler>(Lifetime.Singleton);

        // Character selection (IStartable)
        b.RegisterEntryPoint<CharacterSelectionClientHandler>();
        
        // Save system
        b.Register<SaveSlotService>(Lifetime.Singleton);
        b.RegisterEntryPoint<SaveSlotService>();
        
        // Data
        b.RegisterInstance(characterDB).As<CharacterDatabase>();
        b.RegisterEntryPoint<CharacterSpawnService>();
        
    }
}