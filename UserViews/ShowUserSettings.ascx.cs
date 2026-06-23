using MeetStudents3._0.Controllers;
using System;
using System.ComponentModel.DataAnnotations;

namespace MeetStudents3._0.UserViews
{
    public partial class ShowUserSettings : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
                Response.Redirect("Default.aspx");

            if (!IsPostBack)
            {
                LoadUserSettings();
            }
        }

        private void LoadUserSettings()
        {
            try
            {
                var userServices = new UserServices();
                var settings = userServices.GetUserSettings(Convert.ToInt32(Session["UserID"]));
                if (settings != null)
                {
                    EmailNotificationsToggle.Checked = settings.EmailNotifications;
                    EventWarningsToggle.Checked = settings.EventWarnings;
                }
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

        protected void CloseErrorBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            ErrorPanelWrapper.Visible = false;
        }

        protected void EmailNotificationsToggle_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();

                var userInfo = userServices.GetUserInfo(Convert.ToInt32(Session["UserID"]), Session["LogInUser"].ToString());

                if (!string.IsNullOrEmpty(userInfo.Email))
                {
                    userServices.UpdateUserEmailNotificationSetting(Convert.ToInt32(Session["UserID"]), EmailNotificationsToggle.Checked);
                }
                else
                {
                    OverlayPanel.Visible = true;
                    MsgEmailPnl.Visible = true;
                    MsgEmailLbl.Text = "Aby aktywować powiadomienia email, musisz pierw dodać adres w panelu edycji danych.";
                }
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
            finally
            {
                LoadUserSettings();
            }
        }

        protected void EventWarningsToggle_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                userServices.UpdateUserEmailWarningSetting(Convert.ToInt32(Session["UserID"]), EventWarningsToggle.Checked);
                LoadUserSettings();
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

        protected void MsgConfirmBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("MyProfile.aspx?ChangeEmail=true");
        }

        protected void MsgCancelBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            MsgEmailPnl.Visible = false;
        }
    }
}