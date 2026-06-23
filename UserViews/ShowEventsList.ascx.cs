using MeetStudents3._0.Controllers;
using System;
using System.ComponentModel.DataAnnotations;
using System.Web.UI;

namespace MeetStudents3._0.UserViews
{
    public partial class ShowEventsList : System.Web.UI.UserControl
    {
        private int PageSize
        {
            get { return (int)(ViewState["PageSize"] ?? 10); }
            set { ViewState["PageSize"] = value; }
        }

        private int CurrentPage
        {
            get { return (int)(ViewState["CurrentPage"] ?? 0); }
            set { ViewState["CurrentPage"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "Eventy";
            if (!IsPostBack)
            {
                BindRepeater();
                if (Session["LogInUser"] != null)
                {
                    AddNewEventBtn.Visible = true;
                }

                if (Request.HttpMethod == "POST" && Request.Form["transaction_id"] != null)
                {
                    string transactionId = Request.Form["transaction_id"];
                    string status = Request.Form["status"];

                    // 🔹 Obsługa płatności (zapis do bazy danych)
                    //UpdatePaymentStatus(transactionId, status);

                    // 🔹 Zwracamy "OK" dla HotPay
                    Response.Clear();
                    Response.ContentType = "text/plain";
                    Response.StatusCode = 200;
                    Response.Write("OK");
                    Response.End();
                }
                if (Request.Params["CreatedBy"] != null)
                    UserIdTxt.Text = Request.Params["CreatedBy"].ToString();
            }
            if (Request.HttpMethod == "POST" && Request.Form["transaction_id"] != null)
            {
                string transactionId = Request.Form["transaction_id"];
                string status = Request.Form["status"];

                // 🔹 Obsługa płatności (zapis do bazy danych)
                //UpdatePaymentStatus(transactionId, status);

                // 🔹 Zwracamy "OK" dla HotPay
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.StatusCode = 200;
                Response.Write("OK");
                Response.End();
            }

        }

        protected void CloseErrorBtn_Click(object sender, EventArgs e)
        {
            ErrorPanelWrapper.Visible = false;
            OverlayPanel.Visible = false;
            MainUpdatePanel.Update();
        }

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            OverlayBackground.Visible = false;
            FilterPanel.Visible = false;
            EventRepeater.DataBind();
        }

        protected void DisplayAllBtn_Click(object sender, EventArgs e)
        {
            SearchKeysTxt.Text = "";
            EventIdTxt.Text = "";
            UserIdTxt.Text = "";
            NameTxt.Text = "";
            SortExpressionDdl.SelectedValue = "";
            EventRepeater.DataBind();
            OverlayBackground.Visible = false;
            FilterPanel.Visible = false;
        }

        private void BindRepeater()
        {
            var eventService = new EventServices();

            // Obliczanie liczby stron i ustawienie widoczności przycisków
            //int totalRecords = eventService.CountEventsList(Convert.ToInt32(EventIdTxt.Text), SearchKeysTxt.Text, NameTxt.Text, UserIdTxt.Text);
        }

        protected void EventsListDS_Selecting(object sender, System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs e)
        {
        }

        protected void ShowFilterBtn_Click(object sender, EventArgs e)
        {
            OverlayBackground.Visible = true;
            FilterPanel.Visible = true;
            FilterPanel.CssClass = FilterPanel.Visible ? "filter-container" : "filter-container hidden";
            OverlayBackground.CssClass = FilterPanel.Visible ? "overlay-background" : "overlay-background hidden";

            MainUpdatePanel.Update();
        }

        protected void CloseBtn_Click(object sender, EventArgs e)
        {
            OverlayBackground.Visible = false;
            FilterPanel.Visible = false;
        }

        protected void AddNewEventBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var userId = Convert.ToInt32(Session["UserID"].ToString());
                var eventServices = new EventServices();

                var eventId = eventServices.AddNewEvent(userId);
                Response.Redirect($"EventsCard.aspx?EventId={eventId}");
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

        protected void SortExpressionDdl_SelectedIndexChanged(object sender, EventArgs e)
        {
            EventRepeater.DataBind();
        }
    }
}