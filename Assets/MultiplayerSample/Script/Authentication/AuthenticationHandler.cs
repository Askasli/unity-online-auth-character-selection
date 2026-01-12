using System;
using DarkRift;
using DarkRift.Client;
using MultiplayerGame.Protocol;
using MultiplayerSample.Networking;
using MultiplayerGameModels;
using MultiplayerSample.Core;
using UnityEngine;

public class AuthenticationHandler  : IDisposable
{
    private readonly INetworkService  _network;
    private readonly MessageDispatcher _dispatcher;
    private readonly EventBus          _bus;

    public AuthenticationHandler(INetworkService network,
        MessageDispatcher dispatcher,
        EventBus bus)
    {
        _network    = network;
        _dispatcher = dispatcher;
        _bus        = bus;
        
        _dispatcher.RegisterHandler((ushort)Tag.USER_LOGIN_SUCCESFULL, HandleLoginSuccess);
    }

    #region Outgoing

    public void SendLogin(string playerName)
    {
        var login = new Login { userName = playerName, UserIdentifier = playerName };

        using var writer  = DarkRiftWriter.Create();
        writer.Write(login);

        using var msg = Message.Create((ushort)Tag.USER_LOGIN, writer);
        _network.SendMessage(msg, SendMode.Reliable);

        Debug.Log($"[Auth] Login request sent: {playerName}");
    }

    #endregion


    #region Incoming

    private void HandleLoginSuccess(MessageReceivedEventArgs e)
    {
        using Message msg = e.GetMessage();
        using DarkRiftReader rd = msg.GetReader();

        try
        {
            int playerId = _network.ClientId;
            Debug.Log($"[Auth] Login succeed, my clientId = {playerId}");
            _bus.Publish(new LoginSuccessEvent());
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Auth] Failed to parse USER_LOGIN_SUCCESFULL: {ex}");
        }
    }
    
    

    #endregion
    
    public void Dispose()
    {
        _dispatcher.UnregisterHandler((ushort)Tag.USER_LOGIN_SUCCESFULL, HandleLoginSuccess);
    }
}