using MeetStudents3._0.Controllers;
using MeetStudents3._0.Controllers.CONTRACTS;
using System;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Web.UI;

namespace MeetStudents3._0.UserViews
{
    public partial class ShowEventsCard : System.Web.UI.UserControl
    {
        private static string GetUserType(string userType)
        {
            var desc = "";

            switch (userType)
            {
                case "Organizer":
                    desc = "Organizator";
                    break;
                case "CoOrganizer":
                    desc = "Współorganizator";
                    break;
                case "Participant":
                    desc = "Uczestnik";
                    break;
                default:
                    desc = "";
                    break;
            }

            return desc;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.Params["EventId"] != null)
                {
                    EventIdHidden.Value = Request.Params["EventId"].ToString();
                    //WelcomeLbl.Text = EventIdHidden.Value;
                }

                if (!string.IsNullOrEmpty(Request.QueryString["status"]))
                {
                    string status = Request.QueryString["status"];
                    if (status == "success")
                    {
                        PaymentSuccessPanel.Visible = true;
                    }
                    else if (status == "failed")
                    {
                        ErrorPanelWrapper.Visible = true;
                        ErrorTxt.Text = "Płatność nie powiodła się. Spróbuj ponownie.";
                        CloseErrorBtn.Visible = true;
                        //ErrorMessage.Text = "";
                    }
                }

                GetEvent(Convert.ToInt32(EventIdHidden.Value));
            }

        }

        private void GetEvent(int eventId)
        {
            try
            {
                var services = new EventServices();
                var header = services.GetEventHeader(eventId);

                if (Convert.ToInt32(Session["UserID"].ToString()) == header.Created_By_ID)
                {
                    IsOrganizerHidden.Value = "true";
                    EventIDTxt.Text = header.Event_ID.ToString();
                    EventNameTxt.Text = header.Name;
                    EventTypeDdl.SelectedValue = header.Type.ToString();
                    EventDescTxt.Text = header.Description;
                    EventDateTxt.Text = header.Event_Date.ToString("yyyy-MM-dd HH:mm");
                    EventCityTxt.Text = header.City;
                    EventPostCodeTxt.Text = header.Post_Code.ToString();
                    EventLocationTxt.Text = header.Location;

                    //Płatności
                    PaymentSettingsBtn.Visible = true;
                    HasPaymentChk.Checked = header.Has_Payment;
                    ContributionAmountTxt.Text = header.Payment_Amount.ToString();
                    PaymentTermTxt.Text = header.Payment_Term.ToString();
                    PaymentAmountTxt.Text = header.Payment_Amount.ToString();

                    ContributionAmountTxt.Text = header.Payment_Amount.ToString();
                    ContributionDateTxt.Text = header.Payment_Term.ToString("yyyy-MM-dd HH:mm");
                }
                else
                {
                    IsOrganizerHidden.Value = "false";
                    EventIDInfoLbl.Text = header.Event_ID.ToString();
                    EventNameInfoLbl.Text = header.Name;
                    EventTypeInfoLbl.Text = header.Type_Desc;
                    EventDescInfoLbl.Text = header.Description;
                    EventDateInfoLbl.Text = header.Event_Date.ToString("yyyy-MM-dd HH:mm");
                    EventCityInfoLbl.Text = header.City;
                    EventPostCodeInfoLbl.Text = header.Post_Code.ToString("00-000");
                    EventLocationInfoLbl.Text = header.Location;

                    if (header.Has_Payment)
                        ContributionTab.Visible = true;
                    else
                        ContributionTab.Visible = false;

                    ContributionAmountTxt.Text = header.Payment_Amount.ToString();
                    ContributionDateTxt.Text = header.Payment_Term.ToString("yyyy-MM-dd HH:mm");
                }

            }
            #region wyjątki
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
            #endregion
        }

        protected void ShowGeneralTab(object sender, EventArgs e)
        {
            EventMultiView.ActiveViewIndex = 0;
            GeneralTab.BackColor = ColorTranslator.FromHtml("#4CAF50");
            SignUpsTab.BackColor = ColorTranslator.FromHtml("#e0e0e0");
            ContributionTab.BackColor = ColorTranslator.FromHtml("#e0e0e0");
        }

        protected void ShowSignUpsTab(object sender, EventArgs e)
        {
            EventMultiView.ActiveViewIndex = 1;

            var service = new EventServices();
            var result = service.CheckUserJoinEvent(Convert.ToInt32(EventIdHidden.Value), Convert.ToInt32(Session["UserID"].ToString()));

            if (result)
            {
                JoinEventBtn.Visible = false;
                ExitEventBtn.Visible = true;
            }

            EventLineGV.DataBind();
            GeneralTab.BackColor = ColorTranslator.FromHtml("#e0e0e0");
            SignUpsTab.BackColor = ColorTranslator.FromHtml("#4CAF50");
            ContributionTab.BackColor = ColorTranslator.FromHtml("#e0e0e0");
        }

        protected void ShowContributionTab(object sender, EventArgs e)
        {
            EventMultiView.ActiveViewIndex = 2;
            GeneralTab.BackColor = ColorTranslator.FromHtml("#e0e0e0");
            SignUpsTab.BackColor = ColorTranslator.FromHtml("#e0e0e0");
            ContributionTab.BackColor = ColorTranslator.FromHtml("#4CAF50");
        }

        protected void AddCommentBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.AddNewComment(Convert.ToInt32(EventIdHidden.Value), CommentTxt.Text, Convert.ToInt32(Session["UserID"].ToString()));
                CommentTxt.Text = "";
                CommentsRepeater.DataBind();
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

        protected void EventLineDS_Selecting(object sender, System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs e)
        {
            if (e.InputParameters["paymentStatus"] == null)
                e.InputParameters.Add("paymentStatus", -1);
        }

        protected void EventLineGV_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.Cells.Count > 3)
            {
                var userType = e.Row.Cells[2].Text;
                if (!string.IsNullOrEmpty(userType))
                {
                    e.Row.Cells[2].Text = GetUserType(userType);
                }

                if (DateTime.TryParse(e.Row.Cells[3].Text, out DateTime dateValue))
                {
                    e.Row.Cells[3].Text = dateValue.ToString("yyyy-MM-dd HH:mm");
                }
            }
        }

        protected void DeleteSearchKeysBtn_Click(object sender, EventArgs e)
        {
            SearchKeysTxt.Text = "";
            EventLineGV.DataBind();
        }

        protected void SearchKeysTxt_TextChanged(object sender, EventArgs e)
        {
            EventLineGV.DataBind();
        }

        protected void EventNameTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdateEventName(Convert.ToInt32(EventIdHidden.Value), EventNameTxt.Text);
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
                GetEvent(Convert.ToInt32(EventIdHidden.Value));
            }
        }

        protected void EventDescTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdateEventDesc(Convert.ToInt32(EventIdHidden.Value), EventDescTxt.Text);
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

        protected void EventDateTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();

                DateTime eventDate;
                DateTime.TryParse(EventDateTxt.Text, out eventDate);

                services.UpdateEventDate(Convert.ToInt32(EventIdHidden.Value), eventDate);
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
                GetEvent(Convert.ToInt32(EventIdHidden.Value));
            }
        }

        protected void EventCityTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdateEventCity(Convert.ToInt32(EventIdHidden.Value), EventCityTxt.Text);
                CommentTxt.Text = "";
                CommentsRepeater.DataBind();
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
                GetEvent(Convert.ToInt32(EventIdHidden.Value));
            }
        }

        protected void EventPostCodeTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var postCode = "";

                if (EventPostCodeTxt.Text.Contains("-"))
                {
                    var code = EventPostCodeTxt.Text.Split('-');
                    postCode = code[0] + code[1];
                }
                else
                {
                    if (EventPostCodeTxt.Text.Length > 5)
                        throw new ValidationException("Zbyt długi kod poczty (dozwolona ilość znaków 5 bez myślnika).");

                    postCode = EventPostCodeTxt.Text;
                }

                var services = new EventServices();
                services.UpdateEventPostCode(Convert.ToInt32(EventIdHidden.Value), Convert.ToDecimal(postCode));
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
                GetEvent(Convert.ToInt32(EventIdHidden.Value));
            }
        }

        protected void EventLocationTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdateEventLocation(Convert.ToInt32(EventIdHidden.Value), EventLocationTxt.Text);
                CommentTxt.Text = "";
                CommentsRepeater.DataBind();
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
                GetEvent(Convert.ToInt32(EventIdHidden.Value));
            }
        }

        protected void CloseErrorBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            ErrorPanelWrapper.Visible = false;
        }

        protected void EventTypeDdl_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdateEventType(Convert.ToInt32(EventIdHidden.Value), (EventType)Enum.Parse(typeof(EventType), EventTypeDdl.SelectedValue));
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
                GetEvent(Convert.ToInt32(EventIdHidden.Value));
            }
        }

        protected void JoinEventBtn_Click(object sender, EventArgs e)
        {
            bool isConflict = true;
            try
            {
                var eventServices = new EventServices();
                var userServices = new UserServices();

                int userID = Convert.ToInt32(Session["UserID"].ToString());
                int eventID = Convert.ToInt32(EventIdHidden.Value);

                var settings = userServices.GetUserSettings(userID);

                if (settings.EventWarnings)
                {
                    isConflict = eventServices.CheckEventDateConflict(userID, eventID);
                }

                if (isConflict)
                {
                    eventServices.AddNewEventLine(eventID, userID);
                    JoinEventBtn.Visible = false;
                    ExitEventBtn.Visible = true;
                }
                else
                {
                    OverlayPanel.Visible = true;
                    ConflictEventsPnl.Visible = true;
                    ConflictEventsLbl.Text = "Uczestniczysz już w wydarzeniu, które odbywa się w tym terminie. Czy pomimo tego chcesz dołączyć?";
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
                if (isConflict)
                    EventLineGV.DataBind();
            }
        }

        protected void ExitEventBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.DeleteEventLine(Convert.ToInt32(EventIdHidden.Value), Convert.ToInt32(Session["UserID"].ToString()));

                JoinEventBtn.Visible = true;
                ExitEventBtn.Visible = false;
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
                EventLineGV.DataBind();
            }
        }

        protected void PaymentSettingsBtn_Click(object sender, EventArgs e)
        {
            PaymentsInfoPnl.Visible = true;
        }

        protected void HasPaymentChk_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdateHasPayment(Convert.ToInt32(EventIdHidden.Value), HasPaymentChk.Checked);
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

        protected void PaymentAmountTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdatePaymentAmount(Convert.ToInt32(EventIdHidden.Value), Convert.ToDecimal(PaymentAmountTxt.Text));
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

        protected void PaymentTermTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var services = new EventServices();
                services.UpdatePaymentTerm(Convert.ToInt32(EventIdHidden.Value), Convert.ToDateTime(PaymentTermTxt.Text));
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

        protected void PaymentsInfoCloseBtn_Click(object sender, EventArgs e)
        {
            PaymentsInfoPnl.Visible = false;
            GetEvent(Convert.ToInt32(EventIdHidden.Value));
        }

        protected void ConflictConfirmBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var eventServices = new EventServices();

                int userID = Convert.ToInt32(Session["UserID"].ToString());
                int eventID = Convert.ToInt32(EventIdHidden.Value);

                eventServices.AddNewEventLine(eventID, userID);
                JoinEventBtn.Visible = false;
                ExitEventBtn.Visible = true;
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
                OverlayPanel.Visible = false;
                ConflictEventsPnl.Visible = false;
                EventLineGV.DataBind();
            }
        }

        protected void ConflictCancelBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            ConflictEventsPnl.Visible = false;
        }

        protected void ContributeBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var service = new PaymentServices();

                var paymentLink = service.GeneratePaymentLink(Convert.ToInt32(EventIdHidden.Value), Convert.ToInt32(Session["UserID"]));

                Response.Redirect(paymentLink);
                PaymentSuccessPanel.Visible = true;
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

        // Zamykanie panelu SUKCESU
        protected void CloseSuccessButton_Click(object sender, EventArgs e)
        {
            PaymentSuccessPanel.Visible = false;
        }

        // Zamykanie panelu BŁĘDU
        protected void CloseErrorButton_Click(object sender, EventArgs e)
        {
            PaymentErrorPanel.Visible = false;
        }
    }
}