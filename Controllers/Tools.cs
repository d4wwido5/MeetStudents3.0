using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace MeetStudents3._0.Controllers
{
    public static class Tools
    {
        /// <summary>
        /// Zerowa data w systemie
        /// </summary>
        public static DateTime ZeroDate = new DateTime(1753, 1, 1);

        /// <summary>
        /// Extension inicjujące właściwości obiektu domyślnymi wartościami dla encji sql
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        public static void Init<T>(this T obj)
        {
            foreach (var prop in obj.GetType().GetProperties())
            {
                var propertyType = prop.PropertyType;
                var isNullable = prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>);
                if (isNullable)
                {
                    propertyType = prop.PropertyType.GetGenericArguments()[0];
                }

                if (propertyType == typeof(string))
                {
                    prop.SetValue(obj, string.Empty);
                }
                else if (propertyType == typeof(DateTime))
                {
                    prop.SetValue(obj, ZeroDate);
                }
                else if (propertyType == typeof(Guid))
                {
                    prop.SetValue(obj, Guid.Empty);
                }
                else if (propertyType == typeof(byte[]))
                {
                    prop.SetValue(obj, new byte[0]);
                }
                else if (isNullable)
                {
                    if (propertyType.IsValueType)
                        prop.SetValue(obj, Activator.CreateInstance(propertyType));
                }
                else
                    prop.SetValue(obj, null);
            }
        }

        /// <summary>
        /// Extension, czy wartość obiektu zawiera się z zbiorze wartości
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static bool In<T>(this T obj, params T[] args)
        {
            return args.Contains(obj);
        }

        public static bool SendMail(List<string> addresses, string subject, string content, EmailSender emailSender)
        {
            MailMessage message = new MailMessage();
            switch (emailSender)
            {
                case EmailSender.Raport: message.From = new MailAddress("..."); break;
                case EmailSender.Powiadomienia: message.From = new MailAddress("..."); break;
                default: message.From = new MailAddress("..."); break;
            }

            foreach (string address in addresses)
            {
                if (string.IsNullOrEmpty(address))
                    continue;
                message.To.Add(address);
            }

            message.Body = !string.IsNullOrEmpty(content) ? content : "";
            message.IsBodyHtml = true;
            message.Subject = subject;

            if (emailSender == EmailSender.Raport)
            {
                try
                {
                    SmtpClient _client = new SmtpClient("smtp.gmail.com", 587);
                    System.Net.NetworkCredential _login = new System.Net.NetworkCredential("...", "...");
                    _client.EnableSsl = true; // TLS
                    _client.UseDefaultCredentials = false;
                    _client.Credentials = _login;
                    _client.Send(message);
                }
                catch (Exception)
                {
                    return false;
                }
            }
            else if (emailSender == EmailSender.Powiadomienia)
            {
                try
                {
                    SmtpClient _client = new SmtpClient("smtp.gmail.com", 587);
                    System.Net.NetworkCredential _login = new System.Net.NetworkCredential("...", "...");
                    _client.EnableSsl = true; // TLS
                    _client.UseDefaultCredentials = false;
                    _client.Credentials = _login;
                    _client.Send(message);
                }
                catch (Exception)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public enum EmailSender
    {
        /// <summary>
        /// Raportowania
        /// </summary>
        Raport,
        /// <summary>
        /// Powiadomienia
        /// </summary>
        Powiadomienia,
    }
}