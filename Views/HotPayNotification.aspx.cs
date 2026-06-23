using System;
using System.IO;

namespace MeetStudents3._0.Views
{
    public partial class HotPayNotification : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Ustawienie odpowiedzi na tekstową
                Response.Clear();
                Response.ContentType = "text/plain";

                // 2️⃣ Pobranie danych z requesta HotPay
                string requestBody;
                using (StreamReader reader = new StreamReader(Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                // 3️⃣ Logowanie zapytania do pliku (opcjonalne)
                File.AppendAllText(Server.MapPath("~/hotpay_log.txt"), DateTime.Now + " - Otrzymano dane: " + requestBody + Environment.NewLine);

                // 4️⃣ Odpowiedź dla HotPay – TYLKO "OK"
                Response.StatusCode = 200;
                Response.Write("OK");
                Response.End();
            }
            catch (Exception ex)
            {
                // Logowanie błędu
                File.AppendAllText(Server.MapPath("~/hotpay_error_log.txt"), DateTime.Now + " - Błąd: " + ex.ToString() + Environment.NewLine);

                // Zwrócenie kodu błędu
                Response.StatusCode = 500;
                Response.Write("ERROR");
                Response.End();
            }
        }
    }
}