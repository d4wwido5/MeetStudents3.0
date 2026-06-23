using MeetStudents3._0.Controllers;
using MeetStudents3._0.Controllers.CONTRACTS;
using MeetStudents3._0.Models;
using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.Transactions;

namespace MeetStudents3._0.Hubs
{
    public class MessageHub : Hub
    {
        private readonly ChatTicker _chatTicker;

        private static Dictionary<int, string> UserConnections = new Dictionary<int, string>();


        public MessageHub() : this(ChatTicker.Instance)
        {

        }

        public MessageHub(ChatTicker chatTicker)
        {
            _chatTicker = chatTicker;
        }

        public override Task OnConnected()
        {
            var userCookie = Context.Request.Cookies["UserID"];
            var sessionUserId = userCookie?.Value;

            if (int.TryParse(sessionUserId, out int parsedUserId))
            {
                _chatTicker.AddLoggedUser(Context.ConnectionId, parsedUserId);
            }

            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            Console.WriteLine($"Removing connectionId {Context.ConnectionId}.");
            _chatTicker.RemoveLoggedUser(Context.ConnectionId);
            return base.OnDisconnected(stopCalled);
        }

        public async Task CheckForNewMessages(int userId, DateTime lastCheckTime)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var newMessages = context.MS_Message
                        .AsNoTracking()
                        .Where(m => m.ReceiverID == userId && m.SentDateTime > lastCheckTime)
                        .OrderBy(m => m.SentDateTime)
                        .Select(m => new
                        {
                            SenderName = context.MS_Users.Where(u => u.User_ID == m.SenderID).Select(u => u.Login).FirstOrDefault(),
                            MessageText = m.MessageText,
                            SentDateTime = m.SentDateTime
                        })
                        .ToList();

                    if (newMessages.Any())
                    {
                        // Wysyłamy nowe wiadomości do klienta
                        await Clients.Caller.SendAsync("ReceiveMessages", newMessages);
                    }
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    throw new ValidationException(ex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId)
                    };
                    throw new ValidationException("Błąd podczas wykonywania polecenia sprawdzania nowych wiadomości.", exc);
                }
                #endregion
            }
        }

        public async Task<int> GetUnreadMessagesCount(int userId)
        {
            using (var context = new MeetsDBEntities())
            {
                int unreadCount = await context.MS_Message
                    .AsNoTracking().Where(m => m.ReceiverID == userId && !m.IsRead)
                    .CountAsync();

                return unreadCount;
            }
        }

        public void MarkMessagesAsRead(int userId, int otherUserId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var unreadMessages = context.MS_Message.Where(m => m.ReceiverID == userId && m.SenderID == otherUserId && !m.IsRead).ToList();

                    foreach (var message in unreadMessages)
                    {
                        message.IsRead = true;
                    }

                    context.SaveChanges();
                    scope.Complete();
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    scope.Dispose();
                    throw new ValidationException(ex.Message);
                }
                catch (Exception exc)
                {
                    scope.Dispose();
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(otherUserId), otherUserId)
                    };
                    throw new ValidationException("Błąd podczas wykonywania polecenia pobierania historii wiadomości.", exc);
                }
                #endregion
            }
        }

        public void SendMessageToUser(int senderId, int receiverId, string messageText)
        {
            _chatTicker.SendMessage(senderId, receiverId, messageText);
        }

        /// <summary>
        /// Metoda do pobierania listy ostatnich rozmów dla bieżącego użytkownika
        /// </summary>
        /// <param name="currentUserId"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public static List<object> GetChatList(int currentUserId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var chatList = context.MS_Message
                                    .AsNoTracking().Where(m => m.SenderID == currentUserId || m.ReceiverID == currentUserId)
                                    .GroupBy(m => m.SenderID == currentUserId ? m.ReceiverID : m.SenderID)
                                    .Select(g => new
                                    {
                                        UserID = g.Key,
                                        LastMessage = g.OrderByDescending(m => m.SentDateTime).FirstOrDefault(),
                                        HasUnreadMessages = g.Any(m => m.ReceiverID == currentUserId && !m.IsRead)
                                    })
                                    .Join(
                                        context.MS_Users,
                                        m => m.UserID,
                                        u => u.User_ID,
                                        (m, u) => new
                                        {
                                            Login = u.Login,
                                            UserID = u.User_ID,
                                            LastMessageText = m.LastMessage.MessageText,
                                            LastMessageTime = m.LastMessage.SentDateTime,
                                            HasUnreadMessages = m.HasUnreadMessages
                                        }
                                    )
                                    .OrderByDescending(m => m.LastMessageTime)
                                    .ToList<object>();

                    scope.Complete();
                    return chatList;
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    scope.Dispose();
                    throw new ValidationException(ex.Message);
                }
                catch (Exception exc)
                {
                    scope.Dispose();
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(currentUserId), currentUserId)
                    };
                    throw new ValidationException("Błąd podczas wykonywania polecenia pobierania listy ostatnich rozmów.", exc);
                }
                #endregion
            }
        }

        // Metoda do pobierania wiadomości z wybranym użytkownikiem
        public List<CustomMessage> GetMessageHistory(int currentUserId, int otherUserId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var currentUser = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == currentUserId) ?? throw new ValidationException("Nie znaleziono bieżącego użytkownika");

                    var messages = (from m in context.MS_Message.AsNoTracking()
                                    join u in context.MS_Users.AsNoTracking()
                                    on m.SenderID equals u.User_ID
                                    where (m.SenderID == currentUser.User_ID && m.ReceiverID == otherUserId) ||
                                          (m.SenderID == otherUserId && m.ReceiverID == currentUser.User_ID)
                                    orderby m.SentDateTime
                                    select new CustomMessage
                                    {
                                        SenderName = m.SenderID == currentUserId ? "Ty" : u.Login,
                                        MessageText = m.MessageText,
                                        SentDateTime = m.SentDateTime
                                    })
                        .ToList();

                    scope.Complete();
                    return messages;
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    scope.Dispose();
                    throw new ValidationException(ex.Message);
                }
                catch (Exception exc)
                {
                    scope.Dispose();
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(currentUserId), currentUserId),
                        new Tuple<string, object>(nameof(otherUserId), otherUserId)
                    };
                    throw new ValidationException("Błąd podczas wykonywania polecenia pobierania historii wiadomości.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda wyszukuje użytkowników na liście czatów
        /// </summary>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public List<Users> GetSearchedUsersList(string searchKey)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (string.IsNullOrEmpty(searchKey))
                        throw new ValidationException("Brak frazy do wyszukania.");

                    var result = context.MS_Users.AsNoTracking().Where(u => u.Login.Contains(searchKey)).ToList();

                    var finalResult = result.Select(x => new Users(x, 0)).ToList();
                    scope.Complete();
                    return finalResult;
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    scope.Dispose();
                    throw new ValidationException(ex.Message);
                }
                catch (Exception)
                {
                    scope.Dispose();
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(searchKey), searchKey)
                    };
                    throw new Exception("Błąd podczas wykonywania polecenia wyszukiwania czatu z użytkownikiem.");
                }
                #endregion
            }
        }

        /// <summary>
        /// dodawanie nowego czatu
        /// </summary>
        /// <param name="senderId"></param>
        /// <param name="receiverId"></param>
        /// <exception cref="ValidationException"></exception>
        public void AddNewChat(int senderId, int receiverId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    // sprawdzenie czy czat istnieje
                    var existingChat = context.MS_Message.AsNoTracking().FirstOrDefault(c =>
                        (c.ReceiverID == receiverId && c.SenderID == senderId) ||
                        (c.SenderID == receiverId && c.ReceiverID == senderId));

                    if (existingChat == null)
                    {
                        var maxMessageId = context.MS_Message.AsNoTracking().Max(c => c.MessageID);
                        var nextMessageId = maxMessageId + 1;

                        MS_Message message = new MS_Message();
                        message.Init();
                        message.MessageID = nextMessageId;
                        message.SenderID = senderId;
                        message.ReceiverID = receiverId;
                        context.MS_Message.Add(message);
                        context.SaveChanges();
                    }
                    scope.Complete();
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    scope.Dispose();
                    throw new ValidationException(ex.Message);
                }
                catch (Exception exc)
                {
                    scope.Dispose();
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(senderId), senderId),
                        new Tuple<string, object>(nameof(receiverId), receiverId)
                    };
                    throw new ValidationException("Błąd podczas wykonywania polecenia dodawania nowego chatu.", exc);
                }
                #endregion
            }
        }

        public void DeleteChat(int userId, int selectedUserId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var messagesList = context.MS_Message.Where(c => c.SenderID == userId && c.ReceiverID == selectedUserId).ToList();

                    if (messagesList.Count > 0)
                    {
                        context.MS_Message.RemoveRange(messagesList);
                        context.SaveChanges();
                    }
                    scope.Complete();
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    scope.Dispose();
                    throw new ValidationException(ex.Message);
                }
                catch (Exception)
                {
                    scope.Dispose();
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(selectedUserId), selectedUserId)
                    };
                    throw new Exception("Błąd podczas wykonywania polecenia wyszukiwania czatu z użytkownikiem.");
                }
                #endregion
            }
        }

        public bool CheckIfChatExist(int receiverId, int userId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var messages = context.MS_Message.AsNoTracking().Where(c => (c.SenderID == receiverId || c.SenderID == userId) && c.ReceiverID == userId && c.ReceiverID == receiverId).ToList();

                    if (messages.Count > 0)
                        return true;
                    else
                        return false;
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    throw new ValidationException(ex.Message);
                }
                catch (Exception)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(receiverId), receiverId)
                    };
                    throw new Exception("Błąd podczas wykonywania polecenia sprawdzania czy czat z użytkownikiem istnieje.");
                }
                #endregion
            }
        }
    }
    public class CustomMessage
    {
        public string SenderName { get; set; }
        public string MessageText { get; set; }
        public DateTime SentDateTime { get; set; }
    }
}