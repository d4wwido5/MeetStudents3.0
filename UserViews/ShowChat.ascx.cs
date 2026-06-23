using MeetStudents3._0.Hubs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MeetStudents3._0.UserViews
{
    public partial class ShowChat : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                SelectedUserIDHidden.Value = "";
                Session["SelectedUserID"] = null;
                ClearChatSelections();

                LoadChatList();

                int senderId = 0;
                int receiverId = 0;

                if (Request.Params["SenderId"] != null)
                {
                    senderId = Convert.ToInt32(Request.Params["SenderId"]);
                }

                if (Request.Params["ReceiverId"] != null)
                {
                    receiverId = Convert.ToInt32(Request.Params["ReceiverId"]);
                }

                if (receiverId != 0)
                {
                    SelectedUserIDHidden.Value = receiverId.ToString();
                    Session["SelectedUserID"] = receiverId;
                    var isExist = CheckIfChatExist(receiverId);
                    if (isExist)
                    {
                        // Załaduj wiadomości tylko dla wybranego użytkownika
                        LoadMessages(receiverId);
                        HighlightSelectedUser(receiverId);
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(SelectedUserIDHidden.Value))
                {
                    int selectedUserID = Convert.ToInt32(SelectedUserIDHidden.Value);
                    LoadMessages(selectedUserID);
                    HighlightSelectedUser(selectedUserID);
                }
            }
        }

        private bool CheckIfChatExist(int receiverId)
        {
            var result = false;
            try
            {
                int userId = Convert.ToInt32(Session["UserID"].ToString());
                var hub = new MessageHub();
                var isExist = hub.CheckIfChatExist(receiverId, userId);

                if (!isExist)
                {
                    hub.AddNewChat(userId, receiverId);

                    // Otwórz czat po jego utworzeniu
                    LoadChat(receiverId);
                    HighlightSelectedUser(receiverId);

                }
                else
                    result = true;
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

            return result;
        }

        private void ClearChatSelections()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "clearChatSelections", "clearAllChatSelections();", true);
        }

        private void HighlightSelectedUser(int userID)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "clearChatSelections", "clearAllChatSelections();", true);
            ScriptManager.RegisterStartupScript(this, GetType(), "highlightUser", $"highlightUser('{userID}');", true);
        }

        private void LoadChatList()
        {
            try
            {
                var userId = Convert.ToInt32(Session["UserID"]);

                var chatList = MessageHub.GetChatList(userId);
                ChatListRepeater.DataSource = chatList;
                ChatListRepeater.DataBind();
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

        protected void ChatListRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int selectedUserID = Convert.ToInt32(e.CommandArgument);
                Session["SelectedUserID"] = selectedUserID;
                SelectedUserIDHidden.Value = selectedUserID.ToString();

                LoadMessages(selectedUserID);
                HighlightSelectedUser(selectedUserID);
            }
            catch (Exception exc)
            {
                ErrorTxt.Text = exc.Message;
                OverlayPanel.Visible = true;
                ErrorPanelWrapper.Visible = true;
            }
        }

        private void LoadMessages(int otherUserID)
        {
            try
            {
                var userId = Convert.ToInt32(Session["UserID"]);
                MessageHub hub = new MessageHub();

                hub.MarkMessagesAsRead(userId, otherUserID);

                var messages = hub.GetMessageHistory(userId, otherUserID);

                string messagesHtml = "";
                foreach (var message in messages)
                {
                    messagesHtml += $"<div class=\"message\">" +
                                    $"<span class=\"sender\">{message.SenderName}:</span> " +
                                    $"<span>{message.MessageText}</span> " +
                                    $"<span class=\"datetime\" style=\"float: right\">{message.SentDateTime:yyyy-MM-dd HH:mm}</span>" +
                                    $"</div>";
                }

                // Ustawienie zawartości kontenera wiadomości przez wstrzyknięcie kodu HTML
                MessagesContainerLiteral.Text = messagesHtml;

                LoadChatList();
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

        protected void SendMessageButton_Click(object sender, EventArgs e)
        {
            try
            {
                //if (Session["SelectedUserID"] == null)
                //{
                //    throw new InvalidOperationException("No user selected to send a message.");
                //}

                var id = SelectedUserIDHidden.Value.Split(',');
                var selectedID = id.LastOrDefault();
                int senderId = Convert.ToInt32(Session["UserID"]);
                int selectedUserID = Convert.ToInt32(selectedID);
                string messageText = MessageTextBox.Text;

                MessageHub hub = new MessageHub();
                hub.SendMessageToUser(senderId, selectedUserID, messageText);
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
            finally
            {
                MessageTextBox.Text = string.Empty;

                var id = SelectedUserIDHidden.Value.Split(',');
                var selectedID = id.LastOrDefault();
                int selectedUserID = Convert.ToInt32(selectedID);
                LoadMessages(selectedUserID);
                HighlightSelectedUser(selectedUserID);
            }
        }

        /// <summary>
        /// Metoda do porównania list rozmów - aby sprawdzić, czy są nowe wiadomości
        /// </summary>
        /// <param name="oldChatList"></param>
        /// <param name="newChatList"></param>
        /// <returns></returns>
        private bool IsChatListSame(List<object> oldChatList, List<object> newChatList)
        {
            if (oldChatList == null || newChatList == null)
            {
                return false;
            }

            if (oldChatList.Count != newChatList.Count)
            {
                return false;
            }

            for (int i = 0; i < oldChatList.Count; i++)
            {
                var oldChat = oldChatList[i] as dynamic;
                var newChat = newChatList[i] as dynamic;

                if (oldChat.UserID != newChat.UserID || oldChat.LastMessageText != newChat.LastMessageText)
                {
                    return false;
                }
            }

            return true;
        }

        protected void CloseErrorBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            ErrorPanelWrapper.Visible = false;
        }

        protected void SearchUserButton_Click(object sender, EventArgs e)
        {
            string searchQuery = SearchUserTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                try
                {
                    MessageHub hub = new MessageHub();
                    var result = hub.GetSearchedUsersList(searchQuery);

                    SearchResultsRepeater.DataSource = result;
                    SearchResultsRepeater.DataBind();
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
            else
            {
                // Wyczyść wyniki, jeśli pole jest puste
                SearchResultsRepeater.DataSource = null;
                SearchResultsRepeater.DataBind();
                searchSectionContent.Attributes["class"] = "search-content";
            }
        }

        protected void SearchResultsRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "StartChat")
            {
                try
                {
                    int selectedUserID = Convert.ToInt32(e.CommandArgument);
                    int senderId = Convert.ToInt32(Session["UserID"]);

                    MessageHub hub = new MessageHub();
                    hub.AddNewChat(senderId, selectedUserID);

                    // Otwórz czat po jego utworzeniu
                    LoadChat(selectedUserID);
                    HighlightSelectedUser(selectedUserID);
                    searchSectionContent.Attributes["class"] = "search-content hidden";
                    ToggleBtn.Text = "🔽";
                    SearchUserTextBox.Text = "";
                    SearchResultsRepeater.DataSource = null;
                    SearchResultsRepeater.DataBind();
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
        }

        private void LoadChat(int userID)
        {
            // Logika ładowania czatu (np. ustawienie widoczności lub przeładowanie listy czatów)
            SelectedUserIDHidden.Value = userID.ToString();
            LoadChatList();
            HighlightSelectedUser(userID);
            LoadMessages(userID);
        }

        protected void ToggleBtn_Click(object sender, EventArgs e)
        {
            if (searchSectionContent.Attributes["class"].Contains("hidden"))
            {
                searchSectionContent.Attributes["class"] = "search-content";
                ToggleBtn.Text = "🔼";
            }
            else
            {
                searchSectionContent.Attributes["class"] = "search-content hidden";
                ToggleBtn.Text = "🔽";
            }
        }

        protected void ChatMenuBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = true;
            MsgPanel.Visible = true;
            MsgLbl.Text = "Czy na pewno chcesz usunąć czat z tym użytkownikiem?";
            SelectedCommandHidden.Value = "Usuń";
            string selectedUserID = SelectedUserIDHidden.Value.ToString();
            ChatIdDeleteHidden.Value = selectedUserID;
        }

        protected void MsgConfirmBtn_Click(object sender, EventArgs e)
        {
            if (SelectedCommandHidden.Value == "Usuń")
            {
                try
                {
                    int selectedUserID = Convert.ToInt32(ChatIdDeleteHidden.Value);
                    int userId = Convert.ToInt32(Session["UserID"]);

                    MessageHub hub = new MessageHub();
                    hub.DeleteChat(userId, selectedUserID);

                    LoadChatList();
                    LoadMessages(selectedUserID);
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
                finally
                {
                    OverlayPanel.Visible = false;
                    MsgPanel.Visible = false;
                    SelectedCommandHidden.Value = "";
                    ChatIdDeleteHidden.Value = "";
                }
            }
        }

        protected void MsgCancelBtn_Click(object sender, EventArgs e)
        {
            OverlayPanel.Visible = false;
            MsgPanel.Visible = false;
            SelectedCommandHidden.Value = "";
            ChatIdDeleteHidden.Value = "";
        }
    }
}
