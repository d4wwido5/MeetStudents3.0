using MeetStudents3._0.Controllers;
using MeetStudents3._0.Controllers.CONTRACTS;
using System;
using System.ComponentModel.DataAnnotations;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MeetStudents3._0.UserViews
{
    public partial class ShowFriendsList : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    LoadUsersList();
                }
            }
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
        }

        protected void FriendsMenu_MenuItemClick(object sender, MenuEventArgs e)
        {
            FriendsMV.ActiveViewIndex = int.Parse(e.Item.Value);
        }

        protected void FriendsMV_ActiveViewChanged(object sender, EventArgs e)
        {
            string eventTarget = Request.Params.Get("__EVENTTARGET");
            string eventArgument = Request.Params.Get("__EVENTARGUMENT");

            if (eventTarget == FriendsMV.UniqueID && int.TryParse(eventArgument, out int viewIndex))
            {
                FriendsMV.ActiveViewIndex = viewIndex;
            }
        }

        #region Users

        private void LoadUsersList()
        {
            try
            {
                string sortExpression = SortUserDdl.SelectedValue;
                string searchKeys = SearchUsersTextBox.Text;
                int userId = Convert.ToInt32(Session["UserID"].ToString());
                var services = new UserServices();
                var result = services.GetUsersList(sortExpression, searchKeys, userId);

                UsersRepeater.DataSource = result;
                UsersRepeater.DataBind();

                UpdateActiveMenu("UsersButton");
            }
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
        }

        protected void SearchUsersButton_Click(object sender, EventArgs e)
        {
            try
            {
                LoadUsersList();
            }
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
        }

        protected void DisplayAllUsersBtn_Click(object sender, EventArgs e)
        {
            try
            {
                SearchUsersTextBox.Text = "";
                LoadUsersList();
            }
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
        }

        protected void UsersRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var isFriend = (byte)DataBinder.Eval(e.Item.DataItem, "FriendStatus");
                var addFriendBtn = (Button)e.Item.FindControl("AddFriendBtn");
                var friendBtn = (Button)e.Item.FindControl("FriendBtn");

                if (isFriend != 20)
                {
                    addFriendBtn.Visible = false;
                    friendBtn.Visible = true;
                    if (isFriend == (byte)FriendsRequestStatus.Pending)
                        friendBtn.Text = "Wysłane";
                    else if (isFriend == (byte)FriendsRequestStatus.Accepted)
                    {
                        friendBtn.ToolTip = "Jesteście znajomymi z tym użytkownikiem";
                        friendBtn.Text = "Znajomi";
                        friendBtn.Enabled = false;
                    }
                }
                else
                {
                    addFriendBtn.Visible = true;
                    friendBtn.Visible = false;
                }
            }
        }

        #endregion

        protected void AddFriendBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                int friendsUserId = int.Parse(button.CommandArgument);
                int userId = Convert.ToInt32(Session["UserID"].ToString());

                var userServices = new UserServices();
                userServices.SendFriendRequest(userId, friendsUserId);

                LoadUsersList();
            }
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
        }

        protected void RemoveFriendButton_Click(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                var button = (Button)sender;

                int friendUserID = Convert.ToInt32(button.CommandArgument);
                int userId = Convert.ToInt32(Session["UserID"].ToString());

                userServices.DeleteUserFromFriendsList(userId, friendUserID);

                FriendsRepeater.DataBind();
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            #endregion
        }

        protected void SendMessageBtn_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            int receiverId = int.Parse(button.CommandArgument);
            int senderId = Convert.ToInt32(Session["UserID"].ToString());

            Response.Redirect($"Chat.aspx?SenderId={senderId}&ReceiverId={receiverId}");
        }

        private void LoadFriends()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"].ToString());

                var userService = new UserServices();
                var result = userService.GetFriendsList(userId, SortFriendDdl.SelectedValue);

                if (result != null)
                {
                    FriendsRepeater.DataSource = result;
                    FriendsRepeater.DataBind();
                }
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            #endregion
        }

        protected void DisplayAllFriendsBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"].ToString());

                var userService = new UserServices();
                var result = userService.GetFriendsList(userId, SortFriendDdl.SelectedValue);

                if (result != null)
                {
                    FriendsRepeater.DataSource = result;
                    FriendsRepeater.DataBind();
                }
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            #endregion
        }

        protected void CloseErrorBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            ErrorPanelWrapper.Visible = false;
        }

        protected void RequestGV_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void RequestDS_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            int userId = Convert.ToInt32(Session["UserID"].ToString());

            if (e.InputParameters["userId"] == null)
                e.InputParameters.Add("userId", userId);
            else
                e.InputParameters["userId"] = userId;
        }

        protected void SearchRequestBtn_Click(object sender, EventArgs e)
        {
            RequestGV.DataBind();
        }

        protected void RejectRequestBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                var button = (Button)sender;

                int friendUserID = Convert.ToInt32(button.CommandArgument);
                int userId = Convert.ToInt32(Session["UserID"].ToString());

                userServices.DeleteFriendRequest(userId, friendUserID);

                RequestGV.DataBind();
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            #endregion
        }

        protected void AcceptRequestBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                var button = (Button)sender;

                int friendUserID = Convert.ToInt32(button.CommandArgument);
                int userId = Convert.ToInt32(Session["UserID"].ToString());

                userServices.AcceptFriendRequest(userId, friendUserID);

                RequestGV.DataBind();
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            #endregion
        }

        protected void FriendBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var userServices = new UserServices();
                var button = (Button)sender;

                int friendUserID = Convert.ToInt32(button.CommandArgument);
                int userId = Convert.ToInt32(Session["UserID"].ToString());

                userServices.DeleteFriendRequest(userId, friendUserID);

                UsersRepeater.DataBind();
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            #endregion
        }

        protected void SwitchToUsersView(object sender, EventArgs e)
        {
            // Ustawienie widoku na "Użytkownicy"
            FriendsMV.ActiveViewIndex = 0;
            LoadUsersList();
            UpdateActiveMenu("UsersButton");
        }

        protected void SwitchToFriendsView(object sender, EventArgs e)
        {
            // Ustawienie widoku na "Znajomi"
            FriendsMV.ActiveViewIndex = 1;
            LoadFriends();
            UpdateActiveMenu("FriendsButton");
        }

        protected void SwitchToRequestsView(object sender, EventArgs e)
        {
            // Ustawienie widoku na "Zaproszenia"
            FriendsMV.ActiveViewIndex = 2;
            RequestGV.DataBind();
            UpdateActiveMenu("RequestsButton");
        }

        // Metoda do aktualizacji aktywnego menu (dodanie klasy CSS do wybranego przycisku)
        private void UpdateActiveMenu(string activeButtonId)
        {
            UsersButton.CssClass = "menu-item";
            FriendsButton.CssClass = "menu-item";
            RequestsButton.CssClass = "menu-item";

            // Ustawienie aktywnej klasy dla przycisku
            switch (activeButtonId)
            {
                case "UsersButton":
                    UsersButton.CssClass = "menu-item active";
                    break;
                case "FriendsButton":
                    FriendsButton.CssClass = "menu-item active";
                    break;
                case "RequestsButton":
                    RequestsButton.CssClass = "menu-item active";
                    break;
            }
        }

        protected void ShowFriendInfoBtn_Click(object sender, EventArgs e)
        {
            FriendInfoPnl.Visible = true;
            var button = (Button)sender;
            var userId = Convert.ToInt32(button.CommandArgument);
            var login = button.CommandName;
            GetUsersDetails(userId, login);
        }

        private void GetUsersDetails(int userId, string login)
        {
            var result = new Users();
            try
            {
                var userServices = new UserServices();
                result = userServices.GetUserInfo(userId, login);
            }
            #region wyjątki
            catch (ValidationException ex)
            {
                ErrorTxt.Text = ex.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
            #endregion

            if (result != null)
            {
                FrLoginLbl.Text = result.Login;
                FrNameLbl.Text = result.Name + " " + result.Surname;
                FrCityLbl.Text = result.City;
                FrUniversityLbl.Text = result.University;
                FrHobbyLbl.Text = result.Hobby;

            }
        }

        protected void CloseFriendInfoBtn_Click(object sender, EventArgs e)
        {
            FriendInfoPnl.Visible = false;
        }

        protected void SortFriendDdl_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFriends();
        }

        protected void SortUserDdl_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsersList();
        }
    }
}