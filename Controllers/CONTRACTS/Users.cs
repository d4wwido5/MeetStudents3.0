using MeetStudents3._0.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Runtime.Serialization;

namespace MeetStudents3._0.Controllers.CONTRACTS
{
    [DataContract]
    public class Users
    {
        #region public fields

        [DataMember]
        public int User_ID { get; private set; }
        [DataMember]
        public string Login { get; private set; }
        [DataMember]
        public string Name { get; private set; }
        [DataMember]
        public string Surname { get; private set; }
        [DataMember]
        public string City { get; private set; }
        [DataMember]
        public decimal Post_Code { get; private set; }
        [DataMember]
        public string University { get; private set; }
        [DataMember]
        public string University_CIty { get; private set; }
        [DataMember]
        public decimal University_Post_Code { get; private set; }
        [DataMember]
        public string Hobby { get; private set; }
        [DataMember]
        public decimal Phone { get; private set; }
        [DataMember]
        public string Email { get; private set; }
        [DataMember]
        public byte FriendStatus { get; private set; }

        #endregion

        #region constructor

        public Users() { }

        public Users(MS_Users users, int userId)
        {
            User_ID = users.User_ID;
            Login = users.Login;
            Name = users.Name;
            Surname = users.Surname;
            City = users.City;
            Post_Code = users.Post_Code;
            University = users.University;
            University_CIty = users.University_CIty;
            University_Post_Code = users.University_Post_Code;
            Hobby = users.Hobby;
            Phone = users.Phone;
            Email = users.Email;

            if (userId > 0)
            {
                using (var context = new MeetsDBEntities())
                {
                    try
                    {
                        var friendship = context.MS_Friends.AsNoTracking().FirstOrDefault(x => (x.UserID == userId && x.FriendUserID == User_ID) || (x.UserID == User_ID && x.FriendUserID == userId));

                        if (friendship != null)
                            FriendStatus = friendship.Status;
                        else
                            FriendStatus = 20;

                    }
                    #region wyjątki
                    catch (ValidationException ex)
                    {
                        throw new ValidationException(ex.Message);
                    }
                    catch (Exception)
                    {
                        List<Tuple<string, object>> paramList = new List<Tuple<string, object>>();
                        throw new Exception("Błąd podczas dodawania flagi znajomego.");
                    }
                    #endregion
                }
            }
        }

        #endregion
    }

    [DataContract]
    public class Friends
    {
        #region public fields

        [DataMember]
        public int FriendID { get; private set; }
        [DataMember]
        public int UserID { get; private set; }
        [DataMember]
        public int FriendUserID { get; private set; }
        [DataMember]
        public string FriendLogin { get; private set; }
        [DataMember]
        public int OtherUserId { get; private set; }
        [DataMember]
        public FriendsRequestStatus Status { get; private set; }
        [DataMember]
        public System.DateTime RequestDate { get; private set; }
        [DataMember]
        public System.DateTime AcceptedDate { get; private set; }

        #endregion

        #region constructors

        public Friends() { }

        public Friends(MS_Friends friends, int userId)
        {
            if (friends != null)
            {
                FriendID = friends.FriendID;
                UserID = friends.UserID;
                FriendUserID = friends.FriendUserID;
                Status = (FriendsRequestStatus)friends.Status;
                RequestDate = friends.RequestDate;
                AcceptedDate = friends.AcceptedDate;

                using (var context = new MeetsDBEntities())
                {
                    try
                    {
                        MS_Users userInfo = new MS_Users();

                        if (UserID == userId)
                        {
                            userInfo = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == FriendUserID);
                            OtherUserId = FriendUserID;
                        }
                        else if (FriendUserID == userId)
                        {
                            userInfo = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == UserID);
                            OtherUserId = UserID;
                        }

                        FriendLogin = userInfo.Login;
                    }
                    #region wyjątki
                    catch (ValidationException ex)
                    {
                        throw new ValidationException(ex.Message);
                    }
                    catch (Exception)
                    {
                        throw new Exception("Błąd podczas przypisywania loginu użytkowników do znajomości");
                    }
                    #endregion
                }
            }
        }

        #endregion
    }

    [DataContract]
    public class UserSettings
    {
        #region public fields

        [DataMember]
        public int User_ID { get; private set; }

        [DataMember]
        public bool EmailNotifications { get; private set; }

        [DataMember]
        public bool EventWarnings { get; private set; }

        [DataMember]
        public System.DateTime CreatedDate { get; private set; }

        [DataMember]
        public System.DateTime ModifiedDate { get; private set; }

        #endregion

        #region constructor

        public UserSettings() { }

        public UserSettings(MS_User_Settings settings)
        {
            if (settings != null)
            {
                User_ID = settings.User_ID;
                EmailNotifications = settings.EmailNotifications;
                EventWarnings = settings.EventWarnings;
                CreatedDate = settings.CreatedDate;
                ModifiedDate = settings.ModifiedDate;
            }
        }

        #endregion
    }


    public enum FriendsRequestStatus
    {
        [EnumMember]
        Pending,
        [EnumMember]
        Accepted,
        [EnumMember]
        Rejected
    }
}