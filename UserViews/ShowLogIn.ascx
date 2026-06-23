<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowLogIn.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowLogIn" %>

<script type="text/javascript">
    function showRegistration() {
        document.getElementById("login-panel").style.display = "none";
        document.getElementById("registration-panel").style.display = "block";
    }

    function showLogin() {
        document.getElementById("login-panel").style.display = "block";
        document.getElementById("registration-panel").style.display = "none";
    }
</script>
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="MainUpdatePanel">
    <ProgressTemplate>
            <div class="proggressBar"></div>
    </ProgressTemplate>
</asp:UpdateProgress>
<asp:UpdatePanel ID="MainUpdatePanel" runat="server" UpdateMode="Conditional">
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

        <!-- Panel logowania -->
        <asp:Panel ID="LoginPanel" runat="server" CssClass="login-panel">
            <h3>Zaloguj się</h3>
            <ul>
                <li>
                    <asp:Label ID="UsernameLbl" runat="server" Text="Nazwa użytkownika:" AssociatedControlID="UsernameTxt"></asp:Label>
                    <asp:TextBox ID="UsernameTxt" runat="server" CssClass="form-control" Width="100%"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="UsernameRequired" runat="server" ControlToValidate="UsernameTxt" ErrorMessage="Nazwa użytkownika jest wymagana" CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
                </li>
                <li>
                    <asp:Label ID="PasswordLbl" runat="server" Text="Hasło:" AssociatedControlID="PasswordTxt"></asp:Label>
                    <asp:TextBox ID="PasswordTxt" runat="server" CssClass="form-control" TextMode="Password" Width="100%"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="PasswordTxt" ErrorMessage="Hasło jest wymagane" CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
                </li>
                <li>
                    <asp:Button ID="LoginButton" runat="server" Text="Zaloguj" CssClass="btn btn-primary" OnClick="LoginButton_Click" />
                </li>
                <li>
                    <p>
                        Nie masz konta?
                        <asp:LinkButton ID="ShowRegistrationLink" runat="server" CssClass="link" OnClick="ShowRegistrationLink_Click" CausesValidation="false">Zarejestruj się</asp:LinkButton>
                    </p>
                </li>
            </ul>
        </asp:Panel>

        <!-- Panel rejestracji -->
        <asp:Panel ID="RegistrationPanel" runat="server" CssClass="login-panel" Visible="false">
            <h3>Zarejestruj się</h3>
            <asp:Label ID="RegUsernameLbl" runat="server" Text="Nazwa użytkownika:" AssociatedControlID="RegUsernameTxt"></asp:Label>
            <asp:TextBox ID="RegUsernameTxt" runat="server" CssClass="form-control" Width="100%"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RegUsernameRequired" runat="server" ControlToValidate="RegUsernameTxt" ErrorMessage="Nazwa użytkownika jest wymagana" CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>

            <asp:Label ID="EmailLbl" runat="server" Text="Email:" AssociatedControlID="EmailTxt"></asp:Label>
            <asp:TextBox ID="EmailTxt" runat="server" CssClass="form-control" Width="100%"></asp:TextBox>
            <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="EmailTxt" ErrorMessage="Email jest wymagany" CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>

            <asp:Label ID="RegPasswordLbl" runat="server" Text="Hasło:" AssociatedControlID="RegPasswordTxt"></asp:Label>
            <asp:TextBox ID="RegPasswordTxt" runat="server" CssClass="form-control" TextMode="Password" Width="100%"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RegPasswordRequired" runat="server" ControlToValidate="RegPasswordTxt" ErrorMessage="Hasło jest wymagane" CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>

            <asp:Button ID="RegisterButton" runat="server" Text="Zarejestruj się" CssClass="btn btn-primary" OnClick="RegisterButton_Click" />
            <asp:Button ID="BackToLoginButton" runat="server" Text="Powrót do logowania" CssClass="btn btn-secondary" OnClick="BackToLoginButton_Click" CausesValidation="false" />
        </asp:Panel>

    </ContentTemplate>
</asp:UpdatePanel>
