using MeetStudents3._0.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;

namespace MeetStudents3._0.Controllers.CONTRACTS
{
    [DataContract]
    public class EventHeader
    {
        #region public fields

        [DataMember]
        public int Event_ID
        {
            get; private set;
        }

        [DataMember]
        public EventType Type
        {
            get; private set;
        }

        [DataMember]
        public string Name
        {
            get; private set;
        }

        [DataMember]
        public string Description
        {
            get; private set;
        }

        [DataMember]
        public System.DateTime Event_Date { get; private set; }

        [DataMember]
        public string City
        {
            get; private set;
        }

        [DataMember]
        public decimal Post_Code
        {
            get; private set;
        }

        [DataMember]
        public string Location
        {
            get; private set;
        }

        [DataMember]
        public string Payment_ID
        {
            get; private set;
        }

        [DataMember]
        public decimal Payment_Amount
        {
            get; private set;
        }

        [DataMember]
        public System.DateTime Payment_Term { get; private set; }

        [DataMember]
        public bool Has_Payment
        {
            get; private set;
        }

        [DataMember]
        public int Created_By_ID
        {
            get; private set;
        }

        [DataMember]
        public System.DateTime Created_Date { get; private set; }

        [DataMember]
        public string Type_Desc
        {
            get; private set;
        }

        [DataMember]
        public int ParticipantsCount { get; private set; }

        #endregion

        #region constructors

        public EventHeader()
        { }

        public EventHeader(MS_Event_Header header)
        {
            if (header != null)
            {
                Event_ID = header.Event_ID;
                Type = (EventType)header.Type;
                Name = header.Name;
                Description = header.Description;
                Event_Date = header.Event_Date;
                City = header.City;
                Post_Code = header.Post_Code;
                Location = header.Location;
                Payment_Amount = header.Payment_Amount;
                Payment_Term = header.Payment_Term;
                Has_Payment = header.Has_Payment;
                Created_By_ID = header.Created_By_ID;
                Created_Date = header.Created_Date;

                switch (Type)
                {
                    case EventType.Meeting:
                        Type_Desc = "Spotkanie";
                        break;
                    case EventType.Trip:
                        Type_Desc = "Wycieczka";
                        break;
                    case EventType.Party:
                        Type_Desc = "Impreza";
                        break;
                    default:
                        Type_Desc = "TBA";
                        break;
                }
            }
        }

        public EventHeader(MS_Event_Header header, int participantsCount)
        {
            if (header != null)
            {
                Event_ID = header.Event_ID;
                Type = (EventType)header.Type;
                Name = header.Name;
                Description = header.Description;
                Event_Date = header.Event_Date;
                City = header.City;
                Post_Code = header.Post_Code;
                Location = header.Location;
                Payment_Amount = header.Payment_Amount;
                Payment_Term = header.Payment_Term;
                Has_Payment = header.Has_Payment;
                Created_By_ID = header.Created_By_ID;
                Created_Date = header.Created_Date;
                ParticipantsCount = participantsCount;

                switch (Type)
                {
                    case EventType.Meeting:
                        Type_Desc = "Spotkanie";
                        break;
                    case EventType.Trip:
                        Type_Desc = "Wycieczka";
                        break;
                    case EventType.Party:
                        Type_Desc = "Impreza";
                        break;
                    default:
                        Type_Desc = "TBA";
                        break;
                }
            }
        }

        public EventHeader(int eventId, string name, DateTime eventDate)
        {
            Event_ID = eventId;
            Name = name;
            Event_Date = eventDate;
        }

        #endregion
    }

    [DataContract]
    public class EventHeaderGroup
    {
        public DateTime EventDate { get; set; }
        public List<EventHeader> Events { get; set; }
    }

    [DataContract]
    public class EventLine
    {
        #region public fields

        [DataMember]
        public int Event_ID { get; private set; }
        [DataMember]
        public EventType Type { get; private set; }
        [DataMember]
        public int Line_No_ { get; private set; }
        [DataMember]
        public int User_ID { get; private set; }
        [DataMember]
        public string User_Name { get; private set; }
        [DataMember]
        public string User_Surname { get; private set; }
        [DataMember]
        public string Payment_No_ { get; private set; }
        [DataMember]
        public PaymentStatus Payment_Status { get; private set; }
        [DataMember]
        public string Payment_ID { get; private set; }
        [DataMember]
        public EventUserType User_Type { get; private set; }
        [DataMember]
        public DateTime Join_Date { get; private set; }

        #endregion

        #region constructors
        public EventLine()
        { }

        public EventLine(MS_Event_Line line)
        {
            if (line != null)
            {
                Event_ID = line.Event_ID;
                Type = (EventType)line.Type;
                Line_No_ = line.Line_No_;
                User_ID = line.User_ID;
                User_Name = line.User_Name;
                User_Surname = line.User_Surname;
                Payment_No_ = line.Payment_No_;
                Payment_Status = (PaymentStatus)line.Payment_Status;
                Payment_ID = line.Payment_ID;
                User_Type = (EventUserType)line.User_Type;
                Join_Date = line.Join_Date;
            }
        }

        #endregion
    }

    [DataContract]
    public class EventComments
    {
        #region public fields

        [DataMember]
        public int Comment_Id { get; private set; }
        [DataMember]
        public int Event_Id { get; private set; }
        [DataMember]
        public string Comment { get; private set; }
        [DataMember]
        public int User_Id { get; private set; }
        [DataMember]
        public System.DateTime Date { get; private set; }
        [DataMember]
        public string Username { get; private set; }

        #endregion

        #region constructors

        public EventComments() { }

        public EventComments(MS_Event_Comments comments)
        {
            if (comments != null)
            {
                Comment_Id = comments.Comment_Id;
                Event_Id = comments.Event_Id;
                Comment = comments.Comment;
                User_Id = comments.User_Id;
                Date = comments.Date;

                using (var context = new MeetsDBEntities())
                {
                    try
                    {
                        var user = context.MS_Users_Details.AsNoTracking().FirstOrDefault(c => c.User_ID == User_Id) ?? throw new ValidationException($"Nie znaleziono użytkonika o identyfikatorze {User_Id}");
                        Username = user.Login;
                    }
                    #region wyjątki
                    catch (ValidationException ex)
                    {
                        throw new ValidationException(ex.Message);
                    }
                    catch (Exception exc)
                    {
                        List<Tuple<string, object>> paramList = new List<Tuple<string, object>>();
                        throw new Exception("Błąd podczas wykonywania polecenia pobierania listy komentarzy.", exc);
                    }
                    #endregion
                }
            }
        }

        #endregion
    }

    [DataContract]
    public enum EventType
    {
        /// <summary>
        /// Spotkanie
        /// </summary>
        [EnumMember]
        Meeting,
        /// <summary>
        /// Wycieczka
        /// </summary>
        [EnumMember]
        Trip,
        /// <summary>
        /// Impreza
        /// </summary>
        [EnumMember]
        Party
    }

    [DataContract]
    public enum EventUserType
    {
        /// <summary>
        /// Organizator
        /// </summary>
        [EnumMember]
        Organizer,
        /// <summary>
        /// Współorganizator
        /// </summary>
        [EnumMember]
        CoOrganizer,
        /// <summary>
        /// Uczestnik
        /// </summary>
        [EnumMember]
        Participant,
    }

    [DataContract]
    public enum PaymentStatus
    {
        /// <summary>
        /// Oczekująca
        /// </summary>
        [EnumMember]
        Pending,
        /// <summary>
        /// W trakcie
        /// </summary>
        [EnumMember]
        InProgress,
        /// <summary>
        /// Zwrócona
        /// </summary>
        [EnumMember]
        Refunded,
        /// <summary>
        /// Nieudana
        /// </summary>
        [EnumMember]
        Failed,
        /// <summary>
        /// Anulowana
        /// </summary>
        [EnumMember]
        Cancelled,
        /// <summary>
        /// Wykonana
        /// </summary>
        [EnumMember]
        Completed,
    }
}