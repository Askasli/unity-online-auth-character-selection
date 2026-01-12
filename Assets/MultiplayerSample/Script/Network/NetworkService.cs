using System;
using System.Collections;
using DarkRift;
using DarkRift.Client;
using DarkRift.Client.Unity;

namespace MultiplayerSample.Networking
{
    public class NetworkService : INetworkService, IDisposable
    {
        
        public int ClientId => _client.ID;
        public event Action<MessageReceivedEventArgs> OnMessageReceived;
        public event Action<DisconnectedEventArgs> OnDisconnected;

        private readonly UnityClient _client;
        private readonly MessageQueueHandler _queueHandler;
        private readonly MessageDispatcher _dispatcher;
        
        public NetworkService(UnityClient client, MessageDispatcher dispatcher)
        {
            _client = client;
            _dispatcher = dispatcher;
            _queueHandler = new MessageQueueHandler(_client);

            _client.MessageReceived += HandleMessageReceived;
            _client.Disconnected += HandleDisconnected;
        }

        public void SendMessage(Message message, SendMode sendMode)
        {
            _client.SendMessage(message, sendMode);
        }

        public void EnqueueMessage(Message message, SendMode sendMode, bool isHighPriority = false)
        {
            _queueHandler.EnqueueMessage(message, sendMode, isHighPriority);
        }

        public IEnumerator ProcessMessagesCoroutine()
        {
            return _queueHandler.ProcessMessages();
        }

        private void HandleMessageReceived(object sender, MessageReceivedEventArgs e)
        {
            _dispatcher.Dispatch(e); 
            OnMessageReceived?.Invoke(e); 

        }

        private void HandleDisconnected(object sender, DisconnectedEventArgs e)
        {
            OnDisconnected?.Invoke(e);
        }

        public void Dispose()
        {
            if (_client != null)
            {
                _client.MessageReceived -= HandleMessageReceived;
                _client.Disconnected -= HandleDisconnected;
            }
        }
    }
}