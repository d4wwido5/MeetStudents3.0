using MeetStudents3._0.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Linq;

namespace MeetStudents3._0.Controllers
{
    public class PaymentServices
    {
        public string GeneratePaymentLink(int eventID, int userID)
        {
            using (var context = new MeetsDBEntities())
            {
                try
                {
                    var eventHeader = context.MS_Event_Header.AsNoTracking().FirstOrDefault(c => c.Event_ID == eventID);

                    var user = context.MS_Users.AsNoTracking().FirstOrDefault(c => c.User_ID == userID);

                    string paymentDesc = $"Składka za wydarzenie {eventHeader.Name} od {user.Login}";

                    string hotPaySecret = ConfigurationManager.AppSettings["HotPaySecret"];

                    string paymentLink =
                        $"https://platnosc.hotpay.pl/?SEKRET={hotPaySecret}" +
                        $"&KWOTA={eventHeader.Payment_Amount}" +
                        $"&NAZWA_USLUGI={paymentDesc}" +
                        $"&ADRES_WWW=https%3A%2F%2Fmeetsstudents.azurewebsites.net%2FViews%2FEventsCard?eventID={eventHeader.Event_ID}" +
                        $"&payment=success" +
                        $"&EMAIL={user.Email}";

                    return paymentLink;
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
                        new Tuple<string, object>(nameof(eventID), eventID),
                        new Tuple<string, object>(nameof(userID), userID)
                    };
                    ExceptionHandler.LogException("Controllers.PaymentServices.GeneratePaymentLink", paramList, exc);
                    throw new Exception("Błąd podczas wykonywania polecenia tworzenia linku do płatności.", exc);
                }
                #endregion
            }
        }
    }
}