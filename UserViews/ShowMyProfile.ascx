<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowMyProfile.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowMyProfile" %>

<style>
 .tiless-container {
            display: grid;
            grid-template-columns: repeat(2, minmax(250px, 1fr));
            gap: 20px;
            justify-content: center;
            align-content: center;
            justify-items: center;
            align-items: center;
            margin-top: 20px;
        }

        .tiless {
            background-color: rgba(0, 0, 0, 0.7);
            color: #ffffff;
            border: 4px solid black;
            border-radius: 8px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            padding: 20px;
            text-align: center;
            width: 250px;
            transition: transform 0.3s;
            position: relative;
            overflow: hidden;
        }

        .tiless:hover {
            transform: scale(1.05);
        }

        .event-tile-background {
            background-image: url('/Images/A_friendly_and_colorful_illustration_representing_.png');
            background-size: cover;
            background-position: center;
            color: white;
        }

        .user-data-bckground {
            background-image: url('/Images/user_data_bckground.png');
            background-size: cover;
            background-position: center;
            color: white;
        }

        .calendar-user-bckground {
            background-image: url('/Images/calendar-user-bckground.png');
            background-size: cover;
            background-position: center;
            color: white;
        }

        .participant-event-bckground {
            background-image: url('/Images/participant-event-bckground.png');
            background-size: cover;
            background-position: center;
            color: white;
        }

        .tiless h3 {
            background-color: rgba(0, 0, 0, 0.6);
            padding: 10px;
            border-radius: 5px;
            position: relative;
            z-index: 1;
            color: #ffffff;
            font-weight: bold;
        }

        .btn-tile {
            background-color: #32a852;
            color: #ffffff;
            border: none;
            padding: 10px 20px;
            font-size: 16px;
            cursor: pointer;
            border-radius: 5px;
            position: relative;
            z-index: 1;
            transition: background-color 0.3s;
        }

        .btn-tile:hover {
            background-color: #28a745;
        }

       .calendar-panel {
    background-color: rgba(255, 255, 255, 0.95);
    padding: 20px;
    box-shadow: 0 4px 15px rgba(0, 0, 0, 0.3);
    border-radius: 15px;
    border: 3px solid black;
    margin-top: 40px; /* Przesunięcie w dół */
    margin-left: 20px; /* Lekkie przesunięcie w prawo, aby był bardziej po prawej */
    max-width: 500px; /* Ustalona maksymalna szerokość kalendarza */
    align-self: flex-start; /* Zapewnia wyrównanie z początkiem kolumny */
    overflow-y:auto;
    max-height:700px;
}

        .calendar-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            border-bottom: 2px solid #32a852;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }

        .close-button {
            background: none;
            border: none;
            font-size: 24px;
            cursor: pointer;
            color: #32a852;
        }

        .calendar-content {
            max-height: calc(80vh - 120px);
            overflow-y: auto;
        }

        .calendar-day {
            margin-bottom: 20px;
            border: 1px solid #32a852;
            border-radius: 10px;
            padding: 10px;
            background-color: #e6f4ea;
        }

        .calendar-day h4 {
            background-color: #32a852;
            color: white;
            padding: 10px;
            border-radius: 5px;
            margin-bottom: 10px;
        }

        .calendar-event {
            padding: 8px;
            background-color: #f7f7f7;
            border-radius: 5px;
            margin-bottom: 5px;
            transition: background-color 0.3s;
        }

            .calendar-event:hover {
                background-color: #e2e2e2;
            }

    .event-link {
        text-decoration: none;
        color: #000;
        font-weight: bold;
    }

        .event-link:hover {
            color: #ffc107;
        }

    .document_left_tiles {
        margin-top: 100px;
        display: flex;
        flex-direction: column;
        gap: 70px;
        align-items: center; /* Wyśrodkowanie kafelków w poziomie */
        justify-content: center; /* Wyśrodkowanie kafelków w pionie */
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

        <!-- Panel edycji -->
        <asp:Panel ID="EditDataPanel" runat="server" ClientIDMode="Static" CssClass="edit-data-panel" Visible="false">
            <div class="calendar-header">
                <h3>Edytuj swoje dane</h3>
                <asp:LinkButton ID="ClosePanelButton" runat="server" OnClick="ClosePanelButton_Click" CssClass="close-button" >&times;</asp:LinkButton>
            </div>
            <div class="document_left_box">
                <ul class="notPointList">
                    <li>
                        <asp:Label ID="NameLbl" runat="server" Width="200px" Text="Imię:" AssociatedControlID="NameTxt"></asp:Label>
                        <asp:TextBox ID="NameTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="NameTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="SurnameLbl" runat="server" Width="200px" Text="Nazwisko:" AssociatedControlID="SurnameTxt"></asp:Label>
                        <asp:TextBox ID="SurnameTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="SurnameTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="CityLbl" runat="server" Width="200px" Text="Miasto:" AssociatedControlID="CityTxt"></asp:Label>
                        <asp:TextBox ID="CityTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="CityTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="PostCodeLbl" runat="server" Width="200px" Text="Kod pocztowy:" AssociatedControlID="PostCodeTxt"></asp:Label>
                        <asp:TextBox ID="PostCodeTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="PostCodeTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="UniversityLbl" runat="server" Width="200px" Text="Uczelnia:" AssociatedControlID="UniversityTxt"></asp:Label>
                        <asp:TextBox ID="UniversityTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="UniversityTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="UniversityCityLbl" runat="server" Width="200px" Text="Miasto uczelni:" AssociatedControlID="UniversityCityTxt"></asp:Label>
                        <asp:TextBox ID="UniversityCityTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="UniversityCityTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="UniversityPostCodeLbl" runat="server" Width="200px" Text="Kod pocztowy uczelni:" AssociatedControlID="UniversityPostCodeTxt"></asp:Label>
                        <asp:TextBox ID="UniversityPostCodeTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="UniversityPostCodeTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="HobbyLbl" runat="server" Width="200px" Text="Hobby:" AssociatedControlID="HobbyTxt"></asp:Label>
                        <asp:TextBox ID="HobbyTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="HobbyTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="PhoneLbl" runat="server" Width="200px" Text="Telefon:" AssociatedControlID="PhoneTxt"></asp:Label>
                        <asp:TextBox ID="PhoneTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="PhoneTxt_TextChanged"></asp:TextBox>
                    </li>
                    <li>
                        <asp:Label ID="EmailLbl" runat="server" Width="200px" Text="Email:" AssociatedControlID="EmailTxt"></asp:Label>
                        <asp:TextBox ID="EmailTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="EmailTxt_TextChanged"></asp:TextBox>
                    </li>
                </ul>
            </div>
            <div class="document_right_box">
                <ul style="padding: 20px 0 0 0;">
                    <li>
                        <p>W celu aktualizacji danych wpisz wartość do właściwego pola, po wpisaniu nowej wartości dane automatycznie się zaaktualizują.</p>
                    </li>
                </ul>
            </div>
        </asp:Panel>

        <!-- Panel Kalendarza -->
      

         <!-- Etykieta powitalna -->
        <div>
        <h2 style="text-align:center;" ><asp:Label ID="WelcomeLbl" runat="server" Text="Witaj, Użytkowniku!" Font-Bold="true"></asp:Label></h2>
            </div>
        <!-- Kontener użytkownika -->
        <div class="user-panel-container">
            <div class="document_left_tiles">
                <!-- Kafelek 1: Utworzone wydarzenia -->
                <asp:Panel ID="CreatedEventsPanel" runat="server" CssClass="tiless event-tile-background">
                    <h3>Twoje Wydarzenia</h3>
                    <asp:Button ID="ViewCreatedEventsBtn" runat="server" Text="Zobacz" OnClick="ViewCreatedEventsBtn_Click" CssClass="btn-tile" />
                </asp:Panel>

                <!-- Kafelek 2: Edycja danych użytkownika -->
                <asp:Panel ID="EditUserDataPanel" runat="server" CssClass="tiless user-data-bckground">
                    <h3>Dane</h3>
                    <asp:Button ID="EditUserDataBtn" runat="server" Text="Edytuj" OnClick="EditUserDataBtn_Click" CssClass="btn-tile" />
                </asp:Panel>
            </div>
            <!-- Panel kalendarza -->
            <asp:Panel ID="CalendarPanel" runat="server" CssClass="calendar-panel" Visible="true">
                <div class="calendar-header">
                    <h3>Twój Kalendarz Wydarzeń</h3>
                </div>
                <asp:Repeater ID="CalendarRepeater" runat="server">
                    <ItemTemplate>
                        <div class="calendar-day">
                            <h4><%# Eval("EventDate", "{0:yyyy-MM-dd (dddd)}") %></h4>
                            <asp:Repeater ID="EventsRepeater" runat="server" DataSource='<%# Eval("Events") %>'>
                                <ItemTemplate>
                                    <div class="calendar-event">
                                        <p>
                                            <a href='EventsCard.aspx?eventID=<%# Eval("Event_ID") %>' class="event-link"><%# Eval("Name") %></a>
                                        </p>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="UserIDHidden" runat="server" />
        <asp:HiddenField ID="LoginHidden" runat="server" />
        <asp:HiddenField ID="IsActivateEdiHidden" runat="server" />
    </ContentTemplate>
</asp:UpdatePanel>
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="MainUpdatePanel">
    <ProgressTemplate>
            <div class="proggressBar"></div>
    </ProgressTemplate>
</asp:UpdateProgress>