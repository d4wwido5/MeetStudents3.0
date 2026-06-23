using MeetStudents3._0.Hubs;
using MeetStudents3._0.Models;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace MeetStudents3._0
{
    public class ChatTicker
    {
        // Singleton dla ChatTicker
        private readonly static Lazy<ChatTicker> _instance = new Lazy<ChatTicker>(() =>
            new ChatTicker(GlobalHost.ConnectionManager.GetHubContext<MessageHub>().Clients));

        private readonly ConcurrentDictionary<string, int> _loggedUsers = new ConcurrentDictionary<string, int>(); // connectionId -> userId
        private readonly object _updateNotificationsLock = new object();
        private readonly TimeSpan _updateInterval = TimeSpan.FromMilliseconds(5000); // 5 sekund

        private readonly Timer _timer;
        private volatile bool _updatingNotifications = false;

        private ChatTicker(IHubConnectionContext<dynamic> clients)
        {
            Clients = clients;
            _timer = new Timer(UpdateNotifications, null, _updateInterval, _updateInterval);
        }

        // Instancja singleton
        public static ChatTicker Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        public void AddLoggedUser(string connectionId, int userId)
        {
            _loggedUsers.TryAdd(connectionId, userId);
        }

        public void RemoveLoggedUser(string connectionId)
        {
            int value;
            _loggedUsers.TryRemove(connectionId, out value);
        }
        public List<string> GetUserConnections(int userId)
        {
            return _loggedUsers
                .Where(x => x.Value == userId)
                .Select(x => x.Key)
                .ToList();
        }

        private IHubConnectionContext<dynamic> Clients { get; set; }

        private void UpdateNotifications(object state)
        {
            lock (_updateNotificationsLock)
            {
                if (!_updatingNotifications)
                {
                    _updatingNotifications = true;
                    CheckNewMessages();
                    _updatingNotifications = false;
                }
            }
        }

        private void CheckNewMessages()
        {
            using (var context = new MeetsDBEntities())
            {
                foreach (var userGroup in _loggedUsers.GroupBy(u => u.Value))
                {
                    var userId = userGroup.Key;

                    // Pobierz nowe wiadomości dla użytkownika
                    var newMessages = context.MS_Message
                        .Where(m => m.ReceiverID == userId && m.IsRead == false)
                        .Select(m => new
                        {
                            MessageId = m.MessageID, // Dodaj `MessageId`
                            SenderName = m.SenderID, // lub m.Sender.Login, jeśli masz relację
                            MessageText = m.MessageText,
                            SentDateTime = m.SentDateTime
                        })
                        .ToList();

                    if (newMessages.Any())
                    {
                        // Pobierz wszystkie `connectionId` związane z `userId`
                        var connectionIds = _loggedUsers
                            .Where(x => x.Value == userId)
                            .Select(x => x.Key)
                            .ToList();

                        foreach (var connectionId in connectionIds)
                        {
                            // Wyślij powiadomienie o liczbie nowych wiadomości do klienta
                            Clients.Client(connectionId).newMessageNotification(newMessages);
                        }
                    }
                }
            }
        }

        // Metoda do wysyłania wiadomości
        public void SendMessage(int senderId, int receiverId, string messageText)
        {
            using (var context = new MeetsDBEntities())
            {
                // Utwórz nową wiadomość i zapisz ją w bazie danych
                var newMessage = new MS_Message
                {
                    SenderID = senderId,
                    ReceiverID = receiverId,
                    MessageText = messageText,
                    IsRead = false,
                    SentDateTime = DateTime.Now
                };

                context.MS_Message.Add(newMessage);
                context.SaveChanges();

                // Pobierz login nadawcy dla wyświetlenia w czacie
                var senderLogin = context.MS_Users
                    .Where(u => u.User_ID == senderId)
                    .Select(u => u.Login)
                    .FirstOrDefault();

                // Przygotowanie obiektu wiadomości do wysyłki przez SignalR
                var messageToSend = new
                {
                    MessageId = newMessage.MessageID,
                    SenderName = senderLogin,  // Zamiast SenderID ustawiony jest login
                    MessageText = newMessage.MessageText,
                    SentDateTime = newMessage.SentDateTime,
                    SenderId = senderId,
                    ReceiverId = receiverId
                };

                // Pobranie kontekstu SignalR
                var contextHub = GlobalHost.ConnectionManager.GetHubContext<MessageHub>();

                // Wysłanie wiadomości do odbiorcy
                var receiverConnections = GetUserConnections(receiverId);
                if (receiverConnections.Any())
                {
                    foreach (var connectionId in receiverConnections)
                    {
                        Console.WriteLine($"Sending message to receiver connectionId: {connectionId}");
                        contextHub.Clients.Client(connectionId).receiveMessage(messageToSend);
                    }
                }
                else
                {
                    Console.WriteLine($"No active connection found for UserID {receiverId}");
                }

                // Wysłanie wiadomości do nadawcy
                var senderConnections = GetUserConnections(senderId);
                if (senderConnections.Any())
                {
                    foreach (var connectionId in senderConnections)
                    {
                        Console.WriteLine($"Sending message to sender connectionId: {connectionId}");
                        contextHub.Clients.Client(connectionId).receiveMessage(messageToSend);
                    }
                }
            }
        }
    }
}