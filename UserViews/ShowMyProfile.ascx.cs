using MeetStudents3._0.Controllers;
using System;
using System.ComponentModel.DataAnnotations;

namespace MeetStudents3._0.UserViews
{
    public partial class ShowMyProfile : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "Mój profil";
            if (!IsPostBack)
            {
                if (Session["LogInUser"] != null)
                {
                    var username = Session["LogInUser"].ToString();
                    LoginHidden.Value = username;
                    UserIDHidden.Value = Session["UserID"].ToString();
                    WelcomeLbl.Text = $"Witaj {username}!";
                }
                else
                    Response.Redirect("~/Default.aspx");

                if (Request.Params["ChangeEmail"] != null)
                {
                    EditDataPanel.Visible = true;
                }

                LoadCalendar();
            }
        }

        private void GetUserInfo()
        {
            try
            {
                var userServices = new UserServices();
                var users = userServices.GetUserInfo(Convert.ToInt32(UserIDHidden.Value), LoginHidden.Value);

                if (users != null)
                {
                    NameTxt.Text = users.Name;
                    SurnameTxt.Text = users.Surname;
                    CityTxt.Text = users.City;
                    PostCodeTxt.Text = users.Post_Code.ToString("00-000");
                    UniversityTxt.Text = users.University;
                    UniversityCityTxt.Text = users.University_CIty;
                    UniversityPostCodeTxt.Text = users.University_Post_Code.ToString("00-000");
                    HobbyTxt.Text = users.Hobby;
                    PhoneTxt.Text = users.Phone.ToString("000-000-000");
                    EmailTxt.Text = users.Email;
                }
            }
            catch (ValidationException ex)
            {
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
        }

        protected void CloseErrorBtn_Click(object sender, EventArgs e)
        {
            ErrorPanelWrapper.Visible = false;
            if (IsActivateEdiHidden.Value == "true")
            {
                EditDataPanel.Visible = true;
                GetUserInfo();
                IsActivateEdiHidden.Value = "false";
            }
            else
                OverlayPanel.Visible = false;
        }

        protected void ViewCreatedEventsBtn_Click(object sender, EventArgs e)
        {
            // Przejdź do strony z listą utworzonych wydarzeń
            Response.Redirect($"~/Views/EventsList.aspx?CreatedBy={LoginHidden.Value}");
        }

        protected void ViewParticipatingEventsBtn_Click(object sender, EventArgs e)
        {
            // Przejdź do strony z wydarzeniami, w których użytkownik uczestniczy
            Response.Redirect("~/Views/ParticipatingEvents.aspx");
        }

        protected void EditUserDataBtn_Click(object sender, EventArgs e)
        {
            // OverlayPanel.Visible = true;
            EditDataPanel.Visible = true;
            GetUserInfo();
        }

        public void LoadCalendar()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"]); // Załóżmy, że UserID jest przechowywane w sesji

                var services = new EventServices();

                var userEvents = services.GetUserEventsCalendar(userId);

                CalendarRepeater.DataSource = userEvents;
                CalendarRepeater.DataBind();
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void ViewScheduleBtn_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["UserID"]); // Załóżmy, że UserID jest przechowywane w sesji

            var services = new EventServices();

            var userEvents = services.GetUserEventsCalendar(userId);

            CalendarRepeater.DataSource = userEvents;
            CalendarRepeater.DataBind();

            // Wyświetlenie panelu kalendarza
            CalendarPanel.Visible = true;
        }

        protected void NameTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateName(Convert.ToInt32(UserIDHidden.Value), NameTxt.Text);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void SurnameTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateSurname(Convert.ToInt32(UserIDHidden.Value), SurnameTxt.Text);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void CityTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateCity(Convert.ToInt32(UserIDHidden.Value), CityTxt.Text);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void PostCodeTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdatePostCode(Convert.ToInt32(UserIDHidden.Value), Convert.ToDecimal(PostCodeTxt.Text));
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void UniversityTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateUniversity(Convert.ToInt32(UserIDHidden.Value), UniversityTxt.Text);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void UniversityCityTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateUniversityCity(Convert.ToInt32(UserIDHidden.Value), UniversityCityTxt.Text);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void UniversityPostCodeTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateUniversityPostCode(Convert.ToInt32(UserIDHidden.Value), Convert.ToDecimal(UniversityPostCodeTxt.Text));
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void HobbyTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateHobby(Convert.ToInt32(UserIDHidden.Value), HobbyTxt.Text);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void PhoneTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdatePhone(Convert.ToInt32(UserIDHidden.Value), Convert.ToDecimal(PhoneTxt.Text));
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void EmailTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateEmail(Convert.ToInt32(UserIDHidden.Value), EmailTxt.Text);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd walidacji: " + ex.Message;
                CloseErrorBtn.Visible = true;
            }
            catch (Exception exc)
            {
                EditDataPanel.Visible = false;
                IsActivateEdiHidden.Value = "true";
                ErrorPanelWrapper.Visible = true;
                ErrorTxt.Text = "Błąd: " + exc.Message;
                CloseErrorBtn.Visible = true;
            }
            #endregion
        }

        protected void ClosePanelButton_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            EditDataPanel.Visible = false;
        }

        protected void CloseCalendarPnlBtn_Click(object sender, EventArgs e)
        {
            CalendarPanel.Visible = false;
        }
    }
}