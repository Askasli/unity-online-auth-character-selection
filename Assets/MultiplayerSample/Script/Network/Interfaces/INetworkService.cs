using System;
using DarkRift;
using DarkRift.Client;

namespace MultiplayerSample.Networking
{
    public interface INetworkService
    {
        int ClientId { get; }
        
        event Action<MessageReceivedEventArgs> OnMessageReceived;
        event Action<DisconnectedEventArgs> OnDisconnected;
        void SendMessage(Message message, SendMode sendMode);
        void EnqueueMessage(Message message, SendMode sendMode, bool isHighPriority = false);
    }
}