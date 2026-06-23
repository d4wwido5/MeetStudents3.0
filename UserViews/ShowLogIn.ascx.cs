using MeetStudents3._0.Controllers;
using System;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace MeetStudents3._0.UserViews
{
    public partial class ShowLogIn : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Sprawdzamy, czy użytkownik już jest zalogowany
                if (Session["LogInUser"] != null)
                {
                    ErrorTxt.Text = "Zalogowany.";
                    ErrorPanelWrapper.Visible = true;
                    OverlayPanel.Visible = true;
                }
            }
        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                var isAuthenticated = userServices.CheckUserPassword(UsernameTxt.Text, PasswordTxt.Text);

                if (isAuthenticated != 0)
                {
                    Session["LogInUser"] = UsernameTxt.Text;
                    Session["UserID"] = isAuthenticated;
                    Session.Timeout = 30;

                    HttpCookie userCookie = new HttpCookie("UserID", isAuthenticated.ToString())
                    {
                        HttpOnly = true,
                        Secure = true // Ustaw Secure na true, jeśli aplikacja używa HTTPS
                    };
                    Response.Cookies.Add(userCookie);

                    Response.Redirect("MyProfile.aspx");
                }
                else
                {
                    ErrorTxt.Text = "Nieprawidłowa nazwa użytkownika lub hasło.";
                    OverlayPanel.Visible = true;
                    ErrorPanelWrapper.Visible = true;
                }
            }
            catch (ValidationException ex)
            {
                ErrorTxt.Text = $"Błąd walidacji: {ex.Message}";
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorTxt.Text = $"Błąd: {ex.Message}";
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
        }

        protected void CloseErrorBtn_Click(object sender, EventArgs e)
        {
            ErrorPanelWrapper.Visible = false;
            OverlayPanel.Visible = false;
        }

        private void ShowError(string message)
        {
            ErrorTxt.Text = message;
            ErrorPanelWrapper.Visible = true;
            OverlayPanel.Visible = true;

            MainUpdatePanel.Update();
        }

        protected void CancelButton_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }

        protected void RegisterButton_Click(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();

                string email = EmailTxt.Text;

                if (!email.Contains("@"))
                    throw new ValidationException("Niepoprawny format email'u");

                userServices.AddNewUserAccount(RegUsernameTxt.Text, RegPasswordTxt.Text, email);
                ShowLoginPanel();
            }
            catch (ValidationException exc)
            {
                ErrorTxt.Text = $"Błąd walidacji: {exc.Message}";
                ErrorPanelWrapper.Visible = true;
                OverlayPanel.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorTxt.Text = $"Błąd: {ex.Message}";
                ErrorPanelWrapper.Visible = true;
                OverlayPanel.Visible = true;
            }
            // Logika rejestracji użytkownika - zapisz użytkownika do bazy danych
            // ScriptManager.RegisterStartupScript(this, GetType(), "RegisterSuccess", "alert('Rejestracja zakończona sukcesem. Możesz się teraz zalogować.');", true);
        }

        protected void BackToLoginButton_Click(object sender, EventArgs e)
        {
            ShowLoginPanel();
        }

        protected void ShowRegistrationLink_Click(object sender, EventArgs e)
        {
            ShowRegistrationPanel();
        }

        private void ShowLoginPanel()
        {
            LoginPanel.Visible = true;
            RegistrationPanel.Visible = false;
            MainUpdatePanel.Update();
        }

        private void ShowRegistrationPanel()
        {
            LoginPanel.Visible = false;
            RegistrationPanel.Visible = true;
            MainUpdatePanel.Update();
        }
    }
}