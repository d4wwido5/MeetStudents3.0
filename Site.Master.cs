using System;
using System.Web.UI;

namespace MeetStudents3._0
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Sprawdzenie, czy użytkownik jest zalogowany
                if (Session["LogInUser"] != null)
                {
                    string userName = Session["LogInUser"].ToString();
                    UserNameLbl.Text = userName;

                    // Ustawienie widoczności elementów
                    LoginLink.Visible = false;
                    UserMenu.Visible = true;
                }
                else
                {
                    LoginLink.Visible = true;
                    UserMenu.Visible = false;
                }
            }
        }

        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            // Usunięcie sesji
            if (Session["LogInUser"] != null)
                Session["LogInUser"] = null;

            if (Session["UserID"] != null)
                Session["UserID"] = null;

            // Opcjonalnie: Przekierowanie do strony głównej lub strony logowania
            Response.Redirect("~/Default.aspx");
        }
    }
}