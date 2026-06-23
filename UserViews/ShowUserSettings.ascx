<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowUserSettings.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowUserSettings" %>

<style>
    .settings-container {
        display: flex;
        justify-content: center;
        align-items: center;
    }

    .settings-panel {
        background-color: #ffffff;
        padding: 40px;
        box-shadow: 0 4px 15px rgba(0, 0, 0, 0.3);
        border-radius: 15px;
        width: 500px;
    }

    .settings-table {
        width: 100%;
        border-collapse: separate;
        border-spacing: 0 15px;
    }

    .settings-table td {
        padding: 10px;
        vertical-align: middle;
    }

    .settings-header {
        font-size: x-large;
        font-weight: bold;
        color: #333333;
        text-align: center;
        margin-bottom: 30px;
    }

    .settings-option {
        display: flex;
        align-items: center;
        gap: 20px;
    }

    .toggle-switch {
        position: relative;
        display: inline-block;
        width: 60px;
        height: 34px;
    }

    .toggle-switch input {
        opacity: 0;
        width: 0;
        height: 0;
    }

    .slider {
        position: absolute;
        cursor: pointer;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        background-color: #ccc;
        transition: .4s;
        border-radius: 34px;
    }

    .slider:before {
        position: absolute;
        content: "";
        height: 26px;
        width: 26px;
        left: 4px;
        bottom: 4px;
        background-color: white;
        transition: .4s;
        border-radius: 50%;
    }

    input:checked + .slider {
        background-color: #2196F3;
    }

    input:checked + .slider:before {
        transform: translateX(26px);
    }
</style>

<asp:UpdatePanel ID="MainUpdatePanel" runat="server" RenderMode="Inline">
    <ContentTemplate>        

        <!-- Przyciemnione tło -->
        <asp:Panel ID="OverlayPanel" runat="server" CssClass="overlay-background" Visible="false"></asp:Panel>

        <!-- Wrapper dla panelu błędu -->
    <asp:Panel ID="ErrorPanelWrapper" runat="server" CssClass="error-panel-wrapper" Visible="false">
        <div class="error-panel">
            <asp:Image ID="ImgError" runat="server" ImageUrl="~/Images/errorIcon.png" CssClass="error-icon" />
            <h2>Błąd!</h2>
            <div class="error-message">
                <asp:Literal ID="ErrorTxt" runat="server" Text="Nieprawidłowa nazwa użytkownika lub hasło."></asp:Literal>
            </div>
            <asp:Button ID="CloseErrorBtn" runat="server" OnClick="CloseErrorBtn_Click" Text="Zamknij" CausesValidation="false" CssClass="btn-close-error" />
        </div>
    </asp:Panel>

    <!-- panel do konfliktu Events Date -->
    <asp:Panel ID="MsgEmailPnl" runat="server" CssClass="error-panel-wrapper" Width="900px" Visible="false">
        <div class="error-panel">
            <ul class="notPointList">
                <li>
                    <asp:Image ID="InfoImg" runat="server" ImageUrl="~/Images/information-icon.png" Width="50px" CssClass="error-icon" />
                    <asp:Label ID="MsgEmailLbl" runat="server" Text="" Font-Bold="true" />
                </li>
                <li style="text-align: center;">
                    <asp:Button ID="MsgConfirmBtn" runat="server" OnClick="MsgConfirmBtn_Click" Width="250px" Text="Przejdź do edycji" CausesValidation="false" CssClass="btn-join-event" />
                    <asp:Button ID="MsgCancelBtn" runat="server" OnClick="MsgCancelBtn_Click" Width="250px" Text="Zamknij" CausesValidation="false" CssClass="btn-join-event" Style="background-color: red;" />
                </li>
            </ul>
        </div>
    </asp:Panel>

        <div class="settings-container">
            <asp:Panel ID="SettingsPanel" runat="server" CssClass="settings-panel">
                <asp:Label ID="SettingsHeader" runat="server" Text="Ustawienia" CssClass="settings-header" />
                
                <table class="settings-table">
                    <tr>
                        <td>
                            <asp:Label ID="EmailNotificationsLabel" runat="server" Text="Wysyłanie maili:" Font-Bold="True" ForeColor="#333333" />
                        </td>
                        <td>
                            <label class="toggle-switch">
                                <asp:CheckBox ID="EmailNotificationsToggle" runat="server" AutoPostBack="true" OnCheckedChanged="EmailNotificationsToggle_CheckedChanged" />
                                <span class="slider"></span>
                            </label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="EventWarningsLabel" runat="server" Text="Ostrzeżenia o nachodzących na siebie eventach:" Font-Bold="True" ForeColor="#333333" />
                        </td>
                        <td>
                            <label class="toggle-switch">
                                <asp:CheckBox ID="EventWarningsToggle" runat="server" AutoPostBack="true" OnCheckedChanged="EventWarningsToggle_CheckedChanged" />
                                <span class="slider"></span>
                            </label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>