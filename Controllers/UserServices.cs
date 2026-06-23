using MeetStudents3._0.Controllers.CONTRACTS;
using MeetStudents3._0.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Transactions;

namespace MeetStudents3._0.Controllers
{
    public class UserServices : IUserServices
    {
        /// <summary>
        /// metoda sprawdza login i hasło użytkownika do logowania
        /// </summary>
        /// <param name="login"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int CheckUserPassword(string login, string password)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var user = context.MS_Users_Details.AsNoTracking().FirstOrDefault(c => c.Login == login);

                    if (user == null)
                        throw new ValidationException("Nie znaleziono użytkownika, błędny login lub hasło");

                    bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);

                    if (!isPasswordValid)
                        throw new ValidationException("Nie znaleziono użytkownika, błędny login lub hasło");

                    return user.User_ID;
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(login), login),
                        new Tuple<string, object>(nameof(password), password)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.CheckUserPassword", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia sprawdzania hasła użytkownika - CheckUserPassword", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// dodaje nowego użytkownika
        /// </summary>
        /// <param name="login"></param>
        /// <param name="password"></param>
        /// <exception cref="Exception"></exception>
        public void AddNewUserAccount(string login, string password, string email)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    #region walidacja

                    if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                        throw new ValidationException("Brak wymaganych parametrów do rejestracji (login/hasło)");

                    var userLogin = context.MS_Users_Details.AsNoTracking().FirstOrDefault(c => c.Login == login);
                    if (userLogin != null)
                        throw new ValidationException("Użytkownik o podanym loginie istnieje.");

                    #endregion

                    // obliczanie kolejnego UserId
                    var userMaxId = context.MS_Users_Details.AsNoTracking().Max(c => c.User_ID);
                    var userId = userMaxId + 1;


                    MS_Users_Details userDetails = new MS_Users_Details();
                    userDetails.User_ID = userId;
                    userDetails.Login = login;
                    userDetails.Password = BCrypt.Net.BCrypt.HashPassword(password);
                    context.MS_Users_Details.Add(userDetails);

                    MS_Users users = new MS_Users();
                    users.Init();
                    users.User_ID = userId;
                    users.Login = login;
                    users.Email = email;
                    context.MS_Users.Add(users);

                    MS_User_Settings userSettings = new MS_User_Settings();
                    userSettings.Init();
                    userSettings.User_ID = userId;
                    userSettings.CreatedDate = DateTime.Now;
                    context.MS_User_Settings.Add(userSettings);

                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(login), login),
                        new Tuple<string, object>(nameof(password), password)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.AddNewUserAccount", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia dodawania nowego użytkownika - AddNewUserAccount", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// pobiera dane o użytkowniku
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="login"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Users GetUserInfo(int userId, string login)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0 || string.IsNullOrEmpty(login))
                        throw new ValidationException("Brak wymaganych parametrów do pobrania informacji z konta użytkownika (login/User ID)");

                    var user = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userId && c.Login == login) ?? throw new ValidationException($"Nie znaleziono użytkownika o loginie {login}");

                    return new Users(user, 0);
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(login), login)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.GetUserInfo", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia dodawania nowego użytkownika - AddNewUserAccount", exc);
                }
                #endregion
            }
        }

        #region update danych użytkownika

        /// <summary>
        /// metoda update'uje imie użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateName(int userId, string name)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji imienia użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.Name = name;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(name), name)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateName", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia dodawania nowego użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje nazwisko użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateSurname(int userId, string surname)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji nazwuska użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.Surname = surname;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(surname), surname)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateSurname", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje miasto użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateCity(int userId, string city)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji miasta użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.City = city;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(city), city)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateCity", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje kod pocztowy użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdatePostCode(int userId, decimal postCode)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji kodu pocztowego użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.Post_Code = Convert.ToDecimal(postCode);
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(postCode), postCode)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdatePostCode", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje nazwe uniwerku użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateUniversity(int userId, string university)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji imienia użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.University = university;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(university), university)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateUniversity", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje miasto uniwerku użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateUniversityCity(int userId, string universityCity)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji miasta uniwersytetu użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.University_CIty = universityCity;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(universityCity), universityCity)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateUniversityCity", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje kod pocztowy uniwerku użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateUniversityPostCode(int userId, decimal universityPostCode)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji kodu pocztowego uniwersytetu użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.University_Post_Code = universityPostCode;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(universityPostCode), universityPostCode)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateUniversityPostCode", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje hobby użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateHobby(int userId, string hobby)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji hobby użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.Hobby = hobby;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(hobby), hobby)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateHobby", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje nr telefonu użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdatePhone(int userId, decimal phone)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji telefonu użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.Phone = phone;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(phone), phone)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdatePhone", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda update'uje email użytkownika
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        public void UpdateEmail(int userId, string email)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (userId == 0)
                        throw new ValidationException("Brak wymaganych parametrów do aktualizacji email'u użytkownika.");

                    var user = context.MS_Users.FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o id: {userId}");

                    user.Email = email;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException fex)
                {
                    throw new ValidationException(fex.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(email), email)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateEmail", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji danych użytkownika.", exc);
                }
                #endregion
            }
        }

        #endregion

        public List<Users> GetUsersList(string sortExpression, string searchKeys, int userId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    IQueryable<MS_Users> result = context.MS_Users.AsNoTracking();

                    if (string.IsNullOrEmpty(searchKeys))
                    {
                        result = result.Where(c => c.User_ID != userId).OrderBy(c => c.User_ID);
                    }
                    else
                    {
                        result = result.Where(c => c.Login.Contains(searchKeys) || c.Name.Contains(searchKeys) || (c.Surname.Contains(searchKeys) && c.User_ID != userId)).OrderBy(c => c.User_ID);
                    }

                    //sortowanie
                    if (sortExpression != "Default")
                    {

                        switch (sortExpression)
                        {
                            case "NameUp":
                                result = result.OrderBy(r => r.Login);
                                break;
                            case "NameDown":
                                result = result.OrderByDescending(r => r.Login);
                                break;
                            case "UniversityUp":
                                result = result.OrderBy(r => r.University);
                                break;
                            case "UniversityDown":
                                result = result.OrderByDescending(r => r.University);
                                break;
                            case "CityUp":
                                result = result.OrderBy(r => r.City);
                                break;
                            case "CityDown":
                                result = result.OrderByDescending(r => r.City);
                                break;
                        }
                    }

                    return result.ToList().Select(c => new Users(c, userId)).ToList();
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
                        new Tuple<string, object>(nameof(searchKeys), searchKeys)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.GetUsersList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania listy użytkowników");
                }
                #endregion
            }
        }

        public void SendFriendRequest(int senderId, int receiverId)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }))
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var sender = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == senderId) ?? throw new ValidationException($"Nie znaleziono użytkownika wysyłającego zaproszenie o ID {senderId}");

                    var receiver = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == receiverId) ?? throw new ValidationException($"Nie znaleziono użytkownika do zaproszenie o ID {receiverId}");

                    var receiverSettings = context.MS_User_Settings.AsNoTracking().FirstOrDefault(c => c.User_ID == receiver.User_ID);

                    var friendsList = context.MS_Friends.AsNoTracking().Where(c => (c.UserID == sender.User_ID && c.FriendUserID == receiver.User_ID) || (c.UserID == receiver.User_ID && c.FriendUserID == sender.User_ID)).ToList();

                    if (!friendsList.Any())
                    {
                        var maxFriendsId = context.MS_Friends.AsNoTracking().Max(c => c.FriendID);
                        int nextFriendsId = maxFriendsId + 1;

                        MS_Friends friends = new MS_Friends();
                        friends.Init();
                        friends.FriendID = nextFriendsId;
                        friends.UserID = sender.User_ID;
                        friends.FriendUserID = receiver.User_ID;
                        friends.Status = (byte)FriendsRequestStatus.Pending;
                        friends.RequestDate = DateTime.Now;

                        context.MS_Friends.Add(friends);
                        context.SaveChanges();
                    }
                    else
                        throw new ValidationException("Razem z tym użytkownikiem posiadacie status znajomego");

                    if (receiverSettings.EmailNotifications)
                    {
                        string message = $"Właśnie otrzymałeś nowe zaproszenie od użytkownika {sender.Login}";

                        List<string> adressess = new List<string>
                    {
                        receiver.Email
                    };
                        Tools.SendMail(adressess, "Nowe zaproszenie do znajomych!", message, EmailSender.Powiadomienia);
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
                    ExceptionHandler.LogException("Controllers.UserServices.SendFriendRequest", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia wysyłania zaproszenia do znajomych.");
                }
                #endregion
            }
        }

        public List<Friends> GetFriendsList(int userId, string sortParameter)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    IQueryable<MS_Friends> result = context.MS_Friends.AsNoTracking();

                    var user = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException($"Nie znaleziono użytkownika o ID {userId}");

                    result = result.Where(c => c.Status == (byte)FriendsRequestStatus.Accepted && (c.UserID == user.User_ID || c.FriendUserID == user.User_ID));

                    //sortowanie
                    if (sortParameter != "Default")
                    {
                        switch (sortParameter)
                        {
                            case "DateUp":
                                result = result.OrderBy(r => r.AcceptedDate);
                                break;
                            case "DateDown":
                                result = result.OrderByDescending(r => r.AcceptedDate);
                                break;
                        }

                        if (sortParameter.In("NameUp", "NameDown"))
                        {
                            IEnumerable<Friends> friendsToSort = result.ToList().Select(r => new Friends(r, userId));

                            switch (sortParameter)
                            {
                                case "NameUp":
                                    friendsToSort = friendsToSort.OrderBy(r => r.FriendLogin);
                                    break;
                                case "NameDown":
                                    friendsToSort = friendsToSort.OrderByDescending(r => r.FriendLogin);
                                    break;
                            }

                            return friendsToSort.ToList();
                        }
                    }

                    return result.ToList().Select(r => new Friends(r, user.User_ID)).ToList();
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
                    ExceptionHandler.LogException("Controllers.UserServices.GetFriendsList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania listy znajomych.");
                }
                #endregion
            }
        }

        public List<Friends> GetFriendsRequestList(string sortExpression, int userId, string searchKeys)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    IQueryable<MS_Friends> result = context.MS_Friends.AsNoTracking();

                    if (!string.IsNullOrEmpty(searchKeys))
                    {
                        result = (from msf in result.Where(c => c.FriendUserID == userId && c.Status == (byte)FriendsRequestStatus.Pending)
                                  join msu in context.MS_Users.Where(c => c.Login.Contains(searchKeys) || c.Name.Contains(searchKeys) || c.Surname.Contains(searchKeys))
                                  on new { UserID = msf.UserID, FriendUserID = msf.FriendUserID }
                                  equals new { UserID = msu.User_ID, FriendUserID = msu.User_ID }
                                  select msf).OrderByDescending(c => c.RequestDate);
                    }
                    else
                    {
                        result = result.Where(c => c.FriendUserID == userId && c.Status == (byte)FriendsRequestStatus.Pending).OrderByDescending(c => c.RequestDate);
                    }

                    //sortowanie
                    if (!string.IsNullOrEmpty(sortExpression))
                    {
                        bool isDescending = sortExpression.EndsWith(" DESC", StringComparison.OrdinalIgnoreCase);
                        string sortBy = sortExpression.Split(' ')[0];

                        switch (sortBy)
                        {
                            case "ID":
                                result = isDescending ? result.OrderByDescending(r => r.FriendID) : result.OrderBy(r => r.FriendID);
                                break;
                            case "UserID":
                                result = isDescending ? result.OrderByDescending(r => r.UserID) : result.OrderBy(r => r.UserID);
                                break;
                            case "FriendUserID":
                                result = isDescending ? result.OrderByDescending(r => r.FriendUserID) : result.OrderBy(r => r.FriendUserID);
                                break;
                            case "RequestDate":
                                result = isDescending ? result.OrderByDescending(r => r.RequestDate) : result.OrderBy(r => r.RequestDate);
                                break;
                        }

                        if (sortBy.In("FriendLogin"))
                        {
                            IEnumerable<Friends> friendsToSort = result.ToList().Select(r => new Friends(r, userId));

                            switch (sortBy)
                            {
                                case "FriendLogin":
                                    friendsToSort = isDescending ? friendsToSort.OrderByDescending(r => r.FriendLogin) : friendsToSort.OrderBy(r => r.FriendLogin);
                                    break;
                            }

                            return friendsToSort.ToList();
                        }
                    }

                    return result.ToList().Select(r => new Friends(r, userId)).ToList();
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
                        new Tuple<string, object>(nameof(sortExpression), sortExpression),
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(searchKeys), searchKeys)

                    };
                    ExceptionHandler.LogException("Controllers.UserServices.GetFriendsRequestList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywnania polecenia pobierania listy zaproszeń.");
                }
                #endregion
            }
        }

        public int CountFriendsRequest(int userId, string searchKeys)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    if (!string.IsNullOrEmpty(searchKeys))
                    {
                        return (from msf in context.MS_Friends.AsNoTracking()
                                join msu in context.MS_Users.Where(c => c.Login.Contains(searchKeys) || c.Name.Contains(searchKeys) || c.Surname.Contains(searchKeys))
                                on new
                                {
                                    UserID = msf.UserID,
                                    FriendUserID = msf.FriendUserID
                                }
                                equals new
                                {
                                    UserID = msu.User_ID,
                                    FriendUserID = msu.User_ID
                                }
                                select msf).Count();
                    }
                    else
                    {
                        return context.MS_Friends.AsNoTracking().Count();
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
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(searchKeys), searchKeys)

                    };
                    ExceptionHandler.LogException("Controllers.UserServices.CountFriendsRequest", paramList, exc);
                    throw new Exception("Błąd podczas wykonywnania polecenia zliczania ilości zaproszeń.");
                }
                #endregion
            }
        }

        public void AcceptFriendRequest(int userId, int friendUserId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var receiver = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException("Nie znaleziono użytkownika który otrzymał zaproszenie.");

                    var sender = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == friendUserId) ?? throw new ValidationException("Nie znaleziono użytkownika, który wysłał zaproszenie.");

                    var request = context.MS_Friends.FirstOrDefault(c => c.UserID == sender.User_ID && c.FriendUserID == receiver.User_ID && c.FriendID > 0 && c.Status == (byte)FriendsRequestStatus.Pending);

                    request.Status = (byte)FriendsRequestStatus.Accepted;
                    request.AcceptedDate = DateTime.Now;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException exc)
                {
                    throw new ValidationException(exc.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(friendUserId), friendUserId)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.AcceptFriendRequest", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia akceptowania zaproszenia");
                }
                #endregion
            }
        }

        public void DeleteFriendRequest(int userId, int friendUserId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var receiver = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException("Nie znaleziono użytkownika który otrzymał zaproszenie.");

                    var sender = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == friendUserId) ?? throw new ValidationException("Nie znaleziono użytkownika, który wysłał zaproszenie.");

                    var request = context.MS_Friends.FirstOrDefault(c => c.FriendID > 0 && ((c.UserID == sender.User_ID && c.FriendUserID == receiver.User_ID) || (c.UserID == receiver.User_ID && c.FriendUserID == sender.User_ID)) && c.Status == (byte)FriendsRequestStatus.Pending);

                    context.MS_Friends.Remove(request);
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException exc)
                {
                    throw new ValidationException(exc.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(friendUserId), friendUserId)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.DeleteFriendRequest", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia usuwania zaproszenia");
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda usuwa znajomego z listy znajomych
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="friendUserId"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void DeleteUserFromFriendsList(int userId, int friendUserId)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var user = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userId) ?? throw new ValidationException("Nie znaleziono użytkownika usuwającego znajomego.");

                    var friend = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == friendUserId) ?? throw new ValidationException("Nie znaleziono znajomego do usunięcia.");

                    var friendship = context.MS_Friends.FirstOrDefault(c => c.Status == (byte)FriendsRequestStatus.Accepted && c.FriendID > 0 && (c.UserID == user.User_ID || c.FriendUserID == user.User_ID) && (c.FriendUserID == friend.User_ID || c.UserID == friend.User_ID));

                    context.MS_Friends.Remove(friendship);
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException exc)
                {
                    throw new ValidationException(exc.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userId), userId),
                        new Tuple<string, object>(nameof(friendUserId), friendUserId)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.DeleteUserFromFriendsList", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia usuwania zaproszenia");
                }
                #endregion
            }
        }

        /// <summary>
        /// metoda zwraca ustawienia użytkownika
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public UserSettings GetUserSettings(int userID)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var user = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userID) ?? throw new ValidationException("Nie znaleziono użytkownika dla, którego mają zostać pobrane ustawienia.");

                    var result = context.MS_User_Settings.AsNoTracking().FirstOrDefault(c => c.User_ID == user.User_ID);

                    return new UserSettings(result);
                }
                #region wyjątki
                catch (ValidationException exc)
                {
                    throw new ValidationException(exc.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userID), userID)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.GetUserSettings", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia pobierania ustawień użytkownika.");
                }
                #endregion
            }
        }

        /// <summary>
        /// aktualizuje pozwolenie na wysyłanie emaili
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="emailNotification"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateUserEmailNotificationSetting(int userID, bool emailNotification)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var user = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userID) ?? throw new ValidationException("Nie znaleziono użytkownika dla, którego mają zostać pobrane ustawienia.");

                    var settings = context.MS_User_Settings.FirstOrDefault(c => c.User_ID == user.User_ID);

                    settings.EmailNotifications = emailNotification;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException exc)
                {
                    throw new ValidationException(exc.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userID), userID)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateUserEmailNotificationSetting", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji ustawienia powiadomień email.");
                }
                #endregion
            }
        }

        /// <summary>
        /// aktualizuje pozwolenie na ostrzeżenia o nachodzących terminach eventów
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="emailWarning"></param>
        /// <exception cref="ValidationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateUserEmailWarningSetting(int userID, bool emailWarning)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var user = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userID) ?? throw new ValidationException("Nie znaleziono użytkownika dla, którego mają zostać pobrane ustawienia.");

                    var settings = context.MS_User_Settings.FirstOrDefault(c => c.User_ID == user.User_ID);

                    settings.EventWarnings = emailWarning;
                    context.SaveChanges();
                }
                #region wyjątki
                catch (ValidationException exc)
                {
                    throw new ValidationException(exc.Message);
                }
                catch (Exception exc)
                {
                    List<Tuple<string, object>> paramList = new List<Tuple<string, object>>
                    {
                        new Tuple<string, object>(nameof(userID), userID)
                    };
                    ExceptionHandler.LogException("Controllers.UserServices.UpdateUserEmailWarningSetting", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia aktualizacji ustawienia ostrzeżeń.");
                }
                #endregion
            }
        }
    }
}