using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Net.Mail;

namespace MeetStudents3._0.Controllers
{
    public static class ExceptionHandler
    {
        /// <summary>
        /// logowanie błedu
        /// </summary>
        /// <param name="functionName"></param>
        /// <param name="param"></param>
        /// <param name="exc"></param>
        /// <param name="applicationName"></param>
        /// <param name="paramList"></param>
        public static void LogException(string functionName, List<Tuple<string, object>> paramList, Exception exc)
        {
            try
            {
                if (string.IsNullOrEmpty(functionName))
                    functionName = "(brak nazwy funkcji - przekazano NULL)";

                string hostName = Dns.GetHostName();
                var host = Dns.GetHostEntry(hostName);
                var ip = host.AddressList.Where(c => c.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).FirstOrDefault();

                string errorTxt = "";                                          //tekst z błędem, który ląduje w logu 
                string htmlErrorTxt = $"<h3>{functionName}</h3><br>";   //test z błedem, który jest wysyłany mailem

                errorTxt += System.Environment.NewLine;
                errorTxt += "####### ERROR #######" + System.Environment.NewLine;
                errorTxt += $"CZAS: {DateTime.Now:G}" + System.Environment.NewLine;
                htmlErrorTxt += "DATA: <b>" + DateTime.Today.ToShortDateString() + "</b> CZAS: <b>" + DateTime.Now.ToShortTimeString() + "</b><br>";
                errorTxt += "FUNKCJA: " + functionName + System.Environment.NewLine;
                htmlErrorTxt += "FUNKCJA: <b>" + functionName + "</b><br>";
                errorTxt += "PARAMETRY: " + System.Environment.NewLine;
                htmlErrorTxt += "PARAMETRY: <br><ul>";

                //parametry, z którymi była wywołana funkcja WCF
                if (paramList != null)
                    foreach (Tuple<string, object> param in paramList)
                    {
                        //zabezpieczenie przed ewentualnymi wartościami NULL
                        if (param == null)
                            continue;

                        string paramName = "";
                        object paramValue;

                        if (string.IsNullOrEmpty(param.Item1))
                            paramName = "";
                        else
                            paramName = param.Item1;

                        if (param.Item2 == null)
                            paramValue = "";
                        else
                            paramValue = param.Item2;

                        errorTxt += "   " + paramName + ": " + paramValue.ToString() + System.Environment.NewLine;
                        htmlErrorTxt += $"<li><b>{paramName}</b>: <code>{paramValue}</code></li>";
                    }

                htmlErrorTxt += "</ul>";

                //rzucony wyjątek
                if (exc != null)
                {
                    htmlErrorTxt += "<p><code>";
                    if (exc.GetType() == typeof(ValidationException))
                    {
                        var validationtEx = (ValidationException)exc;
                        htmlErrorTxt += $"<b>EXCEPTION</b>: {validationtEx.Message}<br>";
                    }
                    else if (exc.GetType() == typeof(AggregateException))
                    {
                        var exc2 = (AggregateException)exc;
                        if (exc2.InnerExceptions != null)
                        {
                            foreach (var exception in exc2.InnerExceptions)
                            {
                                htmlErrorTxt += $"<b>Exception</b>: {exception.Message} ({exception.TargetSite})<br>";
                                if (exception.InnerException != null)
                                    htmlErrorTxt += $"<b>Inner Exception</b>: {exception.InnerException.Message} ({exception.InnerException.TargetSite})<br>";
                            }
                        }
                    }
                    else if (exc.GetType() == typeof(DbEntityValidationException))
                    {
                        var e = exc as DbEntityValidationException;
                        foreach (var eve in e.EntityValidationErrors)
                        {
                            errorTxt += $"Entity of type \"{eve.Entry.Entity.GetType().Name}\" in state \"{eve.Entry.State}\" has the following validation errors:" + System.Environment.NewLine;
                            htmlErrorTxt += $"<b>EXCEPTION</b>: Entity of type \"{eve.Entry.Entity.GetType().Name}\" in state \"{eve.Entry.State}\" has the following validation errors:<br>";
                            foreach (var ve in eve.ValidationErrors)
                            {
                                errorTxt += $"- Property: \"{ve.PropertyName}\", Error: \"{ve.ErrorMessage}\"" + System.Environment.NewLine;
                                htmlErrorTxt += $"- <b>Property</b>: \"{ve.PropertyName}\", <b>Error</b>: \"{ve.ErrorMessage}\"<br>";
                            }
                        }
                    }
                    else
                    {
                        errorTxt += "EXCEPTION: " + exc.Message + System.Environment.NewLine;
                        htmlErrorTxt += $"<b>EXCEPTION</b>: {exc.Message}<br>";
                        if (exc.InnerException != null)
                        {
                            errorTxt += "INNER EXCEPTION: " + exc.InnerException.Message + System.Environment.NewLine;
                            htmlErrorTxt += $"<b>INNER EXCEPTION</b>: {exc.InnerException.Message}<br>";

                            if (exc.InnerException.InnerException != null)
                            {
                                errorTxt += "INNER2 EXCEPTION: " + exc.InnerException.InnerException.Message + System.Environment.NewLine;
                                htmlErrorTxt += $"<b>INNER2 EXCEPTION</b>: {exc.InnerException.InnerException.Message}<br>";

                                if (exc.InnerException.InnerException.InnerException != null)
                                {
                                    errorTxt += "INNER3 EXCEPTION: " + exc.InnerException.InnerException.InnerException.Message + System.Environment.NewLine;
                                    htmlErrorTxt += $"<b>INNER3 EXCEPTION</b>:{exc.InnerException.InnerException.InnerException.Message}<br>";
                                }
                            }
                        }
                    }
                    htmlErrorTxt += "</p><p>";
                    errorTxt += "STACK TRACE: " + exc.StackTrace + Environment.NewLine;
                    htmlErrorTxt += $"<b>STACK TRACE</b>: {exc.StackTrace}<br>";
                    htmlErrorTxt += "</code></p>";
                }

                //1. wysłanie maila
                SendMail($"Błąd metody", htmlErrorTxt);
            }
            catch (Exception) { }
        }

        /// <summary>
        /// wysyła maile do osób podanych w UsersToNotify.xml
        /// </summary>
        /// <param name="body">treść wiadomości</param>
        /// <param name="mode">z której funkcjonalności wysyłany jest mail</param>
        /// <param name="subject">temat wiadomości</param>
        private static void SendMail(string subject, string body)
        {
            MailMessage _message = new System.Net.Mail.MailMessage();
            _message.Priority = MailPriority.High;
            _message.From = new MailAddress("...");

            _message.To.Add("...");
            _message.Subject = subject;
            _message.IsBodyHtml = true;

            //treść wiadomości
            _message.Body = body;

            try
            {
                SmtpClient _client = new SmtpClient("smtp.gmail.com", 587);
                System.Net.NetworkCredential _login = new System.Net.NetworkCredential("...", "...");
                _client.EnableSsl = true; // TLS
                _client.UseDefaultCredentials = false;
                _client.Credentials = _login;
                _client.Send(_message);
            }
            catch (Exception)
            {
            }
        }
    }
}