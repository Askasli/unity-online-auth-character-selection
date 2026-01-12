using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DarkRift.Client.Unity;
using DarkRift;

namespace MultiplayerSample.Networking
{
    public class MessageQueueHandler
    {
        private readonly Queue<(Message message, SendMode mode, float enqueueTime)> highPriorityQueue =
            new Queue<(Message, SendMode, float)>();

        private readonly Queue<(Message message, SendMode mode, float enqueueTime)> normalPriorityQueue =
            new Queue<(Message, SendMode, float)>();
        
        private const float messageTTL = 0.5f; 
        private const int messagesPerTick = 20; 


        private readonly UnityClient client;
        
        public MessageQueueHandler(UnityClient client, int maxMessagesPerSecond = 100)
        {
            this.client = client;
        }
        
        public void EnqueueMessage(Message message, SendMode mode, bool isHighPriority = false)
        {
            float currentTime = Time.realtimeSinceStartup;

            if (isHighPriority)
            {
                highPriorityQueue.Enqueue((message, mode, currentTime));
            }
            else
            {
                normalPriorityQueue.Enqueue((message, mode, currentTime));
            }
            
            TrySendMessages();
        }
        
        public IEnumerator ProcessMessages()
        {
            while (true)
            {
                TrySendMessages();
                yield return null; 
            }
        }

        private void TrySendMessages()
        {
            float currentTime = Time.realtimeSinceStartup;
            int messagesSentThisTick = 0;

            // Process messages until we reach the per-tick limit or both queues are empty
            while (messagesSentThisTick < messagesPerTick &&
                   (highPriorityQueue.Count > 0 || normalPriorityQueue.Count > 0))
            {
                bool sent = false;

                // Process high-priority messages first
                if (highPriorityQueue.Count > 0)
                {
                    var (message, mode, enqueueTime) = highPriorityQueue.Peek();

                    if (currentTime - enqueueTime <= messageTTL)
                    {
                        client.SendMessage(message, mode);
                        message.Dispose();
                        highPriorityQueue.Dequeue();
                        messagesSentThisTick++;
                        sent = true;
                    }
                    else
                    {
                        // TTL expired, drop the message
                        Debug.LogWarning($"[MessageQueueHandler] High priority message TTL expired: Tag={message.Tag}");
                        message.Dispose();
                        highPriorityQueue.Dequeue();
                    }
                }

                // If no high-priority message was sent, process normal-priority queue
                if (!sent && normalPriorityQueue.Count > 0)
                {
                    var (message, mode, enqueueTime) = normalPriorityQueue.Peek();

                    if (currentTime - enqueueTime <= messageTTL)
                    {
                        client.SendMessage(message, mode);
                        message.Dispose();
                        normalPriorityQueue.Dequeue();
                        messagesSentThisTick++;
                    }
                    else
                    {
                        Debug.LogWarning(
                            $"[MessageQueueHandler] Normal priority message TTL expired: Tag={message.Tag}");
                        message.Dispose();
                        normalPriorityQueue.Dequeue();
                    }
                }

                // If nothing was sent and both queues are empty, stop processing
                if (!sent && highPriorityQueue.Count == 0 && normalPriorityQueue.Count == 0)
                {
                    break;
                }
            }
        }
    }
}