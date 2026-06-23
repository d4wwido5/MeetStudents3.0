using MeetStudents3._0.Controllers.CONTRACTS;
using MeetStudents3._0.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Transactions;

namespace MeetStudents3._0.Controllers
{
    public class EventServices : IEventServices
    {
        /// <summary>
        /// zwraca listę nagłówków eventów [MS_Event_Header]
        /// </summary>
        /// <param name="sortExpression"></param>
        /// <param name="iD"></param>
        /// <param name="searchKeys"></param>
        /// <param name="name"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<EventHeader> GetEventsList(string sortExpression, int iD, string searchKeys, string name, string userID)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    string user = "";
                    if (!string.IsNullOrEmpty(userID))
                    {
                        var msUsers = context.MS_Users.AsNoTracking().FirstOrDefault(x => x.Login == userID);
                        if (msUsers != null)
                            user = msUsers.User_ID.ToString();
                    }

                    IQueryable<MS_Event_Header> result = context.MS_Event_Header.AsNoTracking();

                    if (string.IsNullOrEmpty(user) && iD == 0 && string.IsNullOrEmpty(searchKeys) && string.IsNullOrEmpty(name))
                    {
                        result = result.OrderBy(c => c.Created_Date);
                    }
                    else
                    {
                        string prediction = CreatePrediction(iD, searchKeys, name, user);
                        object[] predictionParams = CreatePredictionParam(iD, searchKeys, name, user);

                        result = result.Where(prediction, predictionParams);
                    }

                    //sortowanie
                    if (!string.IsNullOrEmpty(sortExpression))
                    {
                        bool isDescending = sortExpression.EndsWith(" DESC", StringComparison.OrdinalIgnoreCase);
                        string sortBy = sortExpression.Split(' ')[0];

                        switch (sortBy)
                        {
                            case "ID":
                                result = isDescending ? result.OrderByDescending(r => r.Event_ID) : result.OrderBy(r => r.Event_ID);
                                break;
                            case "Type":
                                result = isDescending ? result.OrderByDescending(r => r.Type) : result.OrderBy(r => r.Type);
                                break;
                            case "Name":
                                result = isDescending ? result.OrderByDescending(r => r.Name) : result.OrderBy(r => r.Name);
                                break;
                            case "Description":
                                result = isDescending ? result.OrderByDescending(r => r.Description) : result.OrderBy(r => r.Description);
                                break;
                            case "User_ID":
                                result = isDescending ? result.OrderByDescending(r => r.Created_By_ID) : result.OrderBy(r => r.Created_By_ID);
                                break;
                        }
                    }

                    var finalResult = result.ToList().Select(h => new EventHeader(h)).ToList();
                    scope.Complete();
                    return finalResult;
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
                        new Tuple<string, object>(nameof(sortExpression), sortExpression),
                        new Tuple<string, object>(nameof(iD), iD),
                        new Tuple<string, object>(nameof(searchKeys), searchKeys),
                        new Tuple<string, object>(nameof(name), name),
                        new Tuple<string, object>(nameof(userID), userID)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.GetEventList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania listy eventów - GetEventsList", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// zlicza ilość rekordów z listy eventów [MS_Event_Header]
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="searchKeys"></param>
        /// <param name="name"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int CountEventsList(int iD, string searchKeys, string name, string userID)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    int result = 0;

                    string user = "";
                    if (!string.IsNullOrEmpty(userID))
                    {
                        var msUsers = context.MS_Users.AsNoTracking().FirstOrDefault(x => x.Login == userID);
                        if (msUsers != null)
                            user = msUsers.User_ID.ToString();
                    }

                    if (string.IsNullOrEmpty(user) && iD != 0 && string.IsNullOrEmpty(searchKeys) && string.IsNullOrEmpty(name))
                    {
                        result = context.MS_Event_Header.AsNoTracking().Count();
                    }
                    else
                    {
                        string prediction = CreatePrediction(iD, searchKeys, name, user);
                        object[] predictionParams = CreatePredictionParam(iD, searchKeys, name, user);

                        result = context.MS_Event_Header.AsNoTracking().Where(prediction, predictionParams).Count();
                    }

                    scope.Complete();
                    return result;
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    scope.Dispose();
                    throw new ValidationException(fex.Message);
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(iD), iD),
                        new Tuple<string, object>(nameof(searchKeys), searchKeys),
                        new Tuple<string, object>(nameof(name), name),
                        new Tuple<string, object>(nameof(userID), userID)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.CountEventsList", paramList, ex);
                    throw new Exception("Błąd podczas wykonywania polecenia zliczania listy eventów -", ex);
                }
                #endregion
            }
        }

        private string CreatePrediction(int iD, string searchKeys, string name, string userID)
        {
            StringBuilder prediction = new StringBuilder();
            int count = 0;

            if (!string.IsNullOrEmpty(searchKeys))
            {
                prediction.Append("(Event_ID.ToString().Contains(@" + count + ")"
                                 + " OR Name.Contains(@" + count + ")"
                                 + " OR Description.Contains(@" + count + ")"
                                 + " OR City.Contains(@" + count + ")"
                                 + " OR Location.Contains(@" + count + "))");
                count++;

                string[] keys = searchKeys.Split(' ');

                if (keys.Length > 1)
                {
                    prediction.Append(" OR (");
                    bool firstRow = true;

                    foreach (string key in keys)
                    {
                        if (!firstRow)
                        {
                            prediction.Append(" AND ");
                        }

                        prediction.Append("(Event_ID.ToString().Contains(@" + count + ")"
                                         + " OR Name.Contains(@" + count + ")"
                                         + " OR Description.Contains(@" + count + ")"
                                         + " OR Event_Date.ToString().Contains(@" + count + ")"
                                         + " OR City.Contains(@" + count + ")"
                                         + " OR Location.Contains(@" + count + "))");
                        count++;
                        firstRow = false;
                    }
                    prediction.Append(")");
                }
            }

            if (iD != 0)
            {
                if (prediction.Length > 0)
                {
                    prediction.Append(" AND ");
                }
                prediction.Append("Event_ID == @" + count);
                count++;
            }

            if (!string.IsNullOrEmpty(name))
            {
                if (prediction.Length > 0)
                {
                    prediction.Append(" AND ");
                }
                prediction.Append("Name.Contains(@" + count + ")");
                count++;
            }

            if (!string.IsNullOrEmpty(userID))
            {
                if (prediction.Length > 0)
                {
                    prediction.Append(" AND ");
                }
                prediction.Append("Created_By_ID == @" + count);
            }

            return prediction.ToString();
        }

        private object[] CreatePredictionParam(int iD, string searchKeys, string name, string userID)
        {
            int size = 0;

            if (!string.IsNullOrEmpty(searchKeys))
            {
                size++;
                if (searchKeys.Split(' ').Length > 1)
                    size += searchKeys.Split(' ').Length;
            }

            object[] param = new object[size + 4];
            int count = 0;

            if (!string.IsNullOrEmpty(searchKeys))
            {
                param[count] = searchKeys; //str;
                count++;

                string[] keys = searchKeys.Split(' ');
                if (keys.Length > 1)
                {
                    foreach (string key in keys)
                    {
                        param[count] = key; //str;
                        count++;
                    }
                }
            }

            if (iD != 0)
            {
                param[count] = iD;
                count++;
            }

            if (!string.IsNullOrEmpty(name))
            {
                param[count] = name;
                count++;
            }

            if (!string.IsNullOrEmpty(userID))
            {
                param[count] = userID;
                count++;
            }

            return param;
        }

        public EventHeader GetEventHeader(int eventId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.AsNoTracking().FirstOrDefault(c => c.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    return new EventHeader(header);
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
                        new Tuple<string, object>(nameof(eventId), eventId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.GetEventHeader", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// tworzy nowy event
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public int AddNewEvent(int userId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var maxEventId = context.MS_Event_Header.AsNoTracking().Max(c => c.Event_ID);
                    var nextEventId = maxEventId + 1;
                    MS_Event_Header header = new MS_Event_Header();
                    header.Init();
                    header.Event_ID = nextEventId;
                    header.Created_By_ID = userId;
                    header.Created_Date = DateTime.Now;

                    context.MS_Event_Header.Add(header);
                    context.SaveChanges();

                    AddNewEventLine(header.Event_ID, Convert.ToInt32(header.Created_By_ID));

                    scope.Complete();
                    return nextEventId;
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
                        new Tuple<string, object>(nameof(userId), userId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.AddNewEvent", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia tworzenia nowego eventu", exc);
                }
                #endregion
            }
        }

        public List<EventComments> GetCommentsList(int eventId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (eventId <= 0)
                        throw new ValidationException("Brak numeru eventu dla którego mają zostać pobrane komentarze.");

                    var comments = context.MS_Event_Comments.AsNoTracking().Where(c => c.Event_Id == eventId).OrderByDescending(c => c.Date).ToList();

                    var commentsList = comments.Select(r => new EventComments(r)).ToList();
                    scope.Complete();
                    return commentsList;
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
                        new Tuple<string, object>(nameof(eventId), eventId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.GetCommentsList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania listy komentarzy.", exc);
                }
                #endregion
            }
        }

        public void AddNewComment(int eventId, string comment, int userId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    #region walidacja

                    if (string.IsNullOrEmpty(comment))
                        throw new ValidationException("Brak podanej zawartości komentarza");

                    if (eventId <= 0)
                        throw new ValidationException("Brak numeru eventu dla którego mają zostać pobrane komentarze.");

                    var eventHeader = context.MS_Event_Header.AsNoTracking().FirstOrDefault(c => c.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o numerze {eventId}");

                    #endregion

                    var maxCommmentId = context.MS_Event_Comments.AsNoTracking().Max(c => c.Comment_Id);
                    var nextCommentId = maxCommmentId + 1;

                    MS_Event_Comments eventComments = new MS_Event_Comments();
                    eventComments.Comment_Id = nextCommentId;
                    eventComments.Comment = comment;
                    eventComments.User_Id = userId;
                    eventComments.Event_Id = eventHeader.Event_ID;
                    eventComments.Date = DateTime.Now;

                    context.MS_Event_Comments.Add(eventComments);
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(comment), comment),
                        new Tuple<string, object>(nameof(userId), userId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.AddNewComment", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania listy komentarzy.", exc);
                }
                #endregion
            }
        }

        public List<EventLine> GetEventsLineList(int startRowIndex, int maximumRows, string sortExpression, int eventId, string searchKeys, int paymentStatus)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    IQueryable<MS_Event_Line> result = context.MS_Event_Line.AsNoTracking();

                    if (string.IsNullOrEmpty(searchKeys) && paymentStatus == -1)
                    {
                        result = result.Where(c => c.Event_ID == eventId).OrderBy(c => c.User_Type).ThenBy(c => c.Join_Date);
                    }
                    else
                    {
                        string prediction = CreatePredictionLine(eventId, searchKeys, paymentStatus);
                        object[] predictionParams = CreatePredictionLineParam(eventId, searchKeys, paymentStatus);

                        result = result.Where(prediction, predictionParams).OrderBy(c => c.User_Type).ThenBy(c => c.Join_Date);
                    }

                    //sortowanie
                    if (!string.IsNullOrEmpty(sortExpression))
                    {
                        bool isDescending = sortExpression.EndsWith(" DESC", StringComparison.OrdinalIgnoreCase);
                        string sortBy = sortExpression.Split(' ')[0];

                        switch (sortBy)
                        {
                            case "User_Name":
                                result = isDescending ? result.OrderByDescending(r => r.User_Name) : result.OrderBy(r => r.User_Name);
                                break;
                            case "User_Surname":
                                result = isDescending ? result.OrderByDescending(r => r.User_Surname) : result.OrderBy(r => r.User_Surname);
                                break;
                            case "User_Type":
                                result = isDescending ? result.OrderByDescending(r => r.User_Type) : result.OrderBy(r => r.User_Type);
                                break;
                            case "Payment_Status":
                                result = isDescending ? result.OrderByDescending(r => r.Payment_Status) : result.OrderBy(r => r.Payment_Status);
                                break;
                            case "Join_Date":
                                result = isDescending ? result.OrderByDescending(r => r.Join_Date) : result.OrderBy(r => r.Join_Date);
                                break;
                        }
                    }

                    var finalResult = result.ToList().Select(l => new EventLine(l)).ToList();
                    scope.Complete();
                    return finalResult;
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
                        new Tuple<string, object>(nameof(startRowIndex), startRowIndex),
                        new Tuple<string, object>(nameof(maximumRows), maximumRows),
                        new Tuple<string, object>(nameof(sortExpression), sortExpression),
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(searchKeys), searchKeys),
                        new Tuple<string, object>(nameof(paymentStatus), paymentStatus)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.GetEventsLineList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania listy uczestinków eventu", exc);
                }
                #endregion
            }
        }

        public int CountEnvetLineList(int eventId, string searchKeys, int paymentStatus)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    int result = 0;

                    if (string.IsNullOrEmpty(searchKeys) && paymentStatus == -1)
                    {
                        result = context.MS_Event_Line.AsNoTracking().Where(c => c.Event_ID == eventId).Count();
                    }
                    else
                    {
                        string prediction = CreatePredictionLine(eventId, searchKeys, paymentStatus);
                        object[] predictionParams = CreatePredictionLineParam(eventId, searchKeys, paymentStatus);

                        result = context.MS_Event_Line.AsNoTracking().Where(prediction, predictionParams).Count();
                    }

                    scope.Complete();
                    return result;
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(searchKeys), searchKeys),
                        new Tuple<string, object>(nameof(paymentStatus), paymentStatus)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.CountEnvetLineList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia zliczania listy uczestinków eventu", exc);
                }
                #endregion
            }
        }

        private string CreatePredictionLine(int eventId, string searchKeys, int paymentStatus)
        {
            List<string> conditions = new List<string>();

            if (eventId > 0)
            {
                conditions.Add("Event_ID=" + eventId);
            }

            int count = 0;

            if (!string.IsNullOrEmpty(searchKeys))
            {
                string searchCondition = "(User_Name.Contains(@" + count.ToString() + ") OR User_Surname.Contains(@" + count.ToString() + "))";
                conditions.Add(searchCondition);
                count++;

                string[] keys = searchKeys.Split(' ');

                if (keys.Length > 1)
                {
                    List<string> keyConditions = new List<string>();

                    foreach (string key in keys)
                    {
                        keyConditions.Add("(User_Name.Contains(@" + count.ToString() + ") OR User_Surname.Contains(@" + count.ToString() + "))");
                        count++;
                    }

                    // Dodajemy OR warunki dla kluczy jako zagnieżdżone wyrażenie
                    conditions.Add("(" + string.Join(" AND ", keyConditions) + ")");
                }
            }

            if (paymentStatus > -1)
            {
                conditions.Add("Payment_Status.Length > 0");
            }

            // Łączymy wszystkie warunki za pomocą AND
            return string.Join(" AND ", conditions);
        }

        private object[] CreatePredictionLineParam(int eventId, string searchKeys, int paymentStatus)
        {
            int size = 0;

            if (!string.IsNullOrEmpty(searchKeys))
            {
                size++;
                if (searchKeys.Split(' ').Length > 1)
                    size += searchKeys.Split(' ').Length;
            }

            object[] param = new object[size + 4];
            int count = 0;

            if (!string.IsNullOrEmpty(searchKeys))
            {
                param[count] = searchKeys; //str;
                count++;

                string[] keys = searchKeys.Split(' ');
                if (keys.Length > 1)
                {
                    foreach (string key in keys)
                    {
                        param[count] = key; //str;
                        count++;
                    }
                }
            }

            return param;
        }

        #region update header

        /// <summary>
        /// updatuje nazwe eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="name"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateEventName(int eventId, string name)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Name = name;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(name), name)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateEventName", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji nazwy eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// updatuje date eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="date"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateEventDate(int eventId, DateTime date)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Event_Date = date;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(date), date)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateEventDate", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji daty eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// updatuje miasto eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="city"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateEventCity(int eventId, string city)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.City = city;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(city), city)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateEventCity", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji miasta eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// updatuje kod pocztowy miejsca eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="postCode"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateEventPostCode(int eventId, decimal postCode)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Post_Code = postCode;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(postCode), postCode)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateEventPostCode", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji kodu pocztowego eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// updatuje dokładne miejsce eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="location"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateEventLocation(int eventId, string location)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Location = location;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(location), location)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateEventLocation", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji dokładnego miejsca eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// updatuje opis eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="description"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateEventDesc(int eventId, string description)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Description = description;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(description), description)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateEventDesc", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji opisu eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// updatuje opis eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="description"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateEventType(int eventId, EventType type)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Type = (int)type;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(type), type)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateEventType", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji opisu eventu", exc);
                }
                #endregion
            }
        }

        #endregion

        /// <summary>
        /// dodawanie nowej lini na eventcie
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="userId"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void AddNewEventLine(int eventId, int userId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.AsNoTracking().FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    var userDetails = context.MS_Users.AsNoTracking().FirstOrDefault(s => s.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o podanyn ID{userId}");

                    int maxLineNo = context.MS_Event_Line.AsNoTracking().Max(s => s.Line_No_);

                    int nextLineNo = maxLineNo + 1;

                    MS_Event_Line line = new MS_Event_Line();
                    line.Init();
                    line.Event_ID = header.Event_ID;
                    line.Line_No_ = nextLineNo;
                    line.Type = header.Type;
                    line.User_ID = userDetails.User_ID;
                    if (userDetails.User_ID == header.Created_By_ID)
                        line.User_Type = (int)EventUserType.Organizer;
                    else
                        line.User_Type = (int)EventUserType.Participant;
                    line.User_Name = userDetails.Name;
                    line.User_Surname = userDetails.Surname;
                    line.Join_Date = DateTime.Now;

                    context.MS_Event_Line.Add(line);
                    context.SaveChanges();

                    if (userDetails.User_ID != header.Created_By_ID)
                    {
                        var userSettings = context.MS_User_Settings.AsNoTracking().FirstOrDefault(c => c.User_ID == header.Created_By_ID);

                        if (userSettings.EmailNotifications)
                        {
                            var organizer = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == header.Created_By_ID);

                            string message = $"Właśnie do twojego wydarzenia '{header.Name}' dołączył nowy uczestnik o nazwie {userDetails.Login}. Twoje wydarzenie rozrasta się!";

                            List<string> adressess = new List<string>
                            {
                                organizer.Email
                            };
                            Tools.SendMail(adressess, "Nowy uczestnik wydarzenia!", message, EmailSender.Powiadomienia);
                        }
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(userId), userId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.AddNewEventLine", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia zliczania listy uczestinków eventu", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// pomocnicza metoda sprawdza czy user dołączył do eventu
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public bool CheckUserJoinEvent(int eventId, int userId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var eventHeader = context.MS_Event_Header.AsNoTracking().FirstOrDefault(c => c.Event_ID == eventId);

                    var eventLine = context.MS_Event_Line.AsNoTracking().FirstOrDefault(c => c.Event_ID == eventHeader.Event_ID && c.User_ID == userId);

                    if (eventLine != null)
                        return true;
                    else
                        return false;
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(userId), userId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.CheckUserJoinEvent", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia sprawdzania czy użytkownik dołączył do eventu", exc);
                }
                #endregion
            }
        }

        public void DeleteEventLine(int eventId, int userId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var line = context.MS_Event_Line.FirstOrDefault(c => c.Event_ID == eventId && c.User_ID == userId) ?? throw new ValidationException("Nie znaleziono danego użytkownika w tym wydarzeniu.");

                    context.MS_Event_Line.Remove(line);
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(userId), userId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.DeleteEventLine", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia usuwania uczestnictwa z wydarzenia", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda sprawdza czy w podanym terminie eventu do którego chce dołączyć użytkownik nie ma innych eventów ||
        /// true - nie ma konfliktu ||
        /// false - jest konflikt
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="eventId"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public bool CheckEventDateConflict(int userID, int eventId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var currentEvent = context.MS_Event_Header.AsNoTracking().FirstOrDefault(c => c.Event_ID == eventId);
                    var calendar = GetUserEventsCalendar(userID);

                    if (calendar.Any(c => c.EventDate == currentEvent.Event_Date))
                        return false;
                    else
                        return true;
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
                        new Tuple<string, object>(nameof(userID), userID),
                        new Tuple<string, object>(nameof(eventId), eventId)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.CheckEventDateConflict", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia sprawdzania czy konfliktów dat", exc);
                }
                #endregion
            }
        }


        #region update payments

        public void UpdateHasPayment(int eventId, bool hasPayment)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Has_Payment = hasPayment;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(hasPayment), hasPayment)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdateHasPayment", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji wymagań płatności eventu", exc);
                }
                #endregion
            }
        }

        public void UpdatePaymentAmount(int eventId, decimal amount)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Payment_Amount = amount;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(amount), amount)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdatePaymentAmount", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji wymagań płatności eventu", exc);
                }
                #endregion
            }
        }

        public void UpdatePaymentTerm(int eventId, DateTime paymentTerm)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var header = context.MS_Event_Header.FirstOrDefault(s => s.Event_ID == eventId) ?? throw new ValidationException($"Nie znaleziono eventu o ID {eventId}");

                    header.Payment_Term = paymentTerm;
                    context.SaveChanges();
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
                        new Tuple<string, object>(nameof(eventId), eventId),
                        new Tuple<string, object>(nameof(paymentTerm), paymentTerm)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.UpdatePaymentTerm", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji wymagań płatności eventu", exc);
                }
                #endregion
            }
        }

        #endregion

        #region strona główna 
        public static List<EventHeader> GetPopularEvents()
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var result = context.MS_Event_Header.AsNoTracking()
                        .Select(e => new
                        {
                            Event = e,
                            ParticipantsCount = context.MS_Event_Line.Count(l => l.Event_ID == e.Event_ID)
                        })
                        .OrderByDescending(e => e.ParticipantsCount).Take(5).ToList();

                    return result.ToList().Select(e => new EventHeader(e.Event, e.ParticipantsCount)).ToList();
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    throw new ValidationException(ex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>();
                    ExceptionHandler.LogException("Controllers.EventService.GetPopularEvents", paramList, exc);
                    throw new Exception("Błąd podczas pobierania popularnych wydarzeń", exc);
                }
                #endregion
            }
        }

        public static List<EventHeader> GetLatestEvents()
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    // Pobranie najnowszych wydarzeń na podstawie daty utworzenia
                    var result = context.MS_Event_Header.AsNoTracking()
                       .OrderByDescending(e => e.Created_Date)
                   .Take(5).ToList();

                    return result.Select(e => new EventHeader(e)).ToList();
                }
                #region wyjątki
                catch (ValidationException ex)
                {
                    throw new ValidationException(ex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>();
                    ExceptionHandler.LogException("Controllers.EventService.GetLatestEvents", paramList, exc);
                    throw new Exception("Błąd podczas pobierania najnowszych wydarzeń", exc);
                }
                #endregion
            }
        }

        public static List<EventHeader> GetRecommendedEvents(int userId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    // Pobranie kategorii wydarzeń, w których użytkownik brał udział
                    var userCategories = context.MS_Event_Line
                        .Where(ue => ue.User_ID == userId)
                        .Select(ue => ue.Type)
                        .Distinct();

                    // Pobranie wydarzeń na podstawie zainteresowań użytkownika
                    var result = context.MS_Event_Header.AsNoTracking()
                        .Where(e => userCategories.Contains(e.Type))
                        .OrderByDescending(e => e.Created_Date)
                    .Take(5).ToList();

                    return result.Select(e => new EventHeader(e)).ToList();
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
                    ExceptionHandler.LogException("Controllers.EventService.GetRecommendedEvents", paramList, exc);
                    throw new Exception("Błąd podczas pobierania rekomendowanych wydarzeń", exc);
                }
                #endregion
            }
        }
        #endregion


        /// <summary>
        /// zwraca listę eventów uzytkownika do kalendarza
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public List<EventHeaderGroup> GetUserEventsCalendar(int userID)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var eventList = (from h in context.MS_Event_Header.AsNoTracking()
                                     join l in context.MS_Event_Line.AsNoTracking().Where(c => c.User_ID == userID)
                                     on h.Event_ID equals l.Event_ID
                                     select new { h.Event_ID, h.Name, h.Event_Date })
                                     .ToList(); // Pobierz wszystkie dane do pamięci

                    // Teraz, kiedy dane są w pamięci, możesz używać metod, takich jak Date
                    var groupedEvents = eventList.GroupBy(e => e.Event_Date.Date)
                                                 .OrderBy(g => g.Key)
                                                 .Select(g => new EventHeaderGroup
                                                 {
                                                     EventDate = g.Key,
                                                     Events = g.Select(e => new EventHeader(e.Event_ID, e.Name, e.Event_Date)).ToList()
                                                 })
                                                 .ToList();

                    scope.Complete();
                    return groupedEvents;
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
                        new Tuple<string, object>(nameof(userID), userID)
                    };
                    ExceptionHandler.LogException("Controllers.EventService.GetUserEventsCalendar", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania kalendarza eventów użytkownika", exc);
                }
                #endregion
            }
        }
    }
}