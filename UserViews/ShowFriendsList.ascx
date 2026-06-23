<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowFriendsList.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowFriendsList" %>

<style>

/* Standardowe elementy menu */
.custom-menu {
    display: flex;
    justify-content: center;
    background-color: #333;
    padding: 10px;
    margin-bottom: 15px;
    border-radius: 5px;
}

.menu-item {
    text-decoration: none;
    color: white;
    background-color: #444;
    padding: 10px 20px;
    margin: 0 10px;
    border-radius: 5px;
    transition: background-color 0.3s ease;
    border: none;
    cursor: pointer;
}

.menu-item:hover {
    background-color: #28db51;
}

.menu-item.active {
    background-color: #28db51;
    font-weight: bold;
    color: white;
}

/* Kontener wyszukiwania */
.search-bar {
    display: flex;
    gap: 10px;
    margin-bottom: 20px;
}

.search-input {
    flex-grow: 1;
    padding: 10px;
    border: 1px solid #ccc;
    border-radius: 5px;
}

.search-btn {
    background-color: #007bff;
    color: white;
    border: none;
    width:160px;
    border-radius: 5px;
    padding: 10px 20px;
    cursor: pointer;
    transition: background-color 0.3s ease;
}

.search-btn:hover {
    background-color: #0056b3;
}

/* Lista użytkowników/znajomych */
.users-list, .friends-list {
    display: flex;
    flex-wrap: wrap;
    gap: 15px;
    justify-content: center;
}

.user-item, .friend-item {
    background-color: #ffffff;
    border: 2px solid #28a745; /* Zielona ramka */
    border-radius: 8px;
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1); /* Subtelny cień */
    padding: 10px; /* Zmniejszony padding */
    flex: 1 1 calc(33.33% - 30px);
    max-width: 300px; /* Maksymalna szerokość kafelka */
    margin-bottom: 10px;
    display: flex;
    flex-direction: column;
    justify-content: space-between; /* Rozsuwanie elementów w pionie */
    height: auto; /* Automatyczna wysokość */
    width: 80%; /* Dostosowanie szerokości */
    margin-left: auto;
    margin-right: auto;
}

.user-item h3 {
    color: #28a745;
    font-size: 25px; /* Mniejsza czcionka */
    font-weight: bold;
    margin-bottom: 10px;
}

.user-item p {
    font-size: 14px;
    color: #333;
}

.user-item .button-container {
    display: flex;
    gap: 10px;
}

.add-friend-btn,
.send-message-btn {
    background-color: #28a745; /* Zielony */
    color: white;
    border: none;
    border-radius: 5px;
    padding: 8px 12px; /* Mniejszy padding */
    cursor: pointer;
    transition: background-color 0.3s ease;
    font-size: 14px;
}

.remove-friend-btn {
    background-color: #f62929;
    color: white;
    border: none;
    border-radius: 5px;
    padding: 8px 12px; /* Mniejszy padding */
    cursor: pointer;
    transition: background-color 0.3s ease;
    font-size: 14px;
}

.info-friend-btn {
    background-color: #007bff;
    color: white;
    border: none;
    border-radius: 5px;
    padding: 8px 12px; /* Mniejszy padding */
    cursor: pointer;
    transition: background-color 0.3s ease;
    font-size: 14px;
}

.info-friend-btn:hover{
    background-color:#0056b3;
}

.add-friend-btn:hover,
.send-message-btn:hover {
    background-color: #346838; /* Ciemniejszy niebieski */
}

.remove-friend-btn:hover {
    background-color: #7e0202;
}

.friend-btn {
    background-color: #6c757d; /* Szary kolor */
    color: white;
    border: none;
    border-radius: 5px;
    padding: 5px 10px;
    cursor: not-allowed; /* Wskaźnik myszki wskazuje, że przycisk jest nieaktywny */
}

.friend-btn:hover{
    background-color: red;
    color:white;
}

.usersLabelDesc {
    width:170px;
}

.button-container {
    display: flex;
    margin-top: auto; /* Przesunięcie przycisków na dół */
    justify-content: flex-start; /* Wyrównanie do lewej */
    gap: 10px; /* Odstęp między przyciskami */
}



/******************************************/
/**************** GRIDVIEW ****************/
/******************************************/

/* Styl nagłówka GridView */
.gridview-header {
    background-color: #3c8dbc;
    color: white;
    text-align: center;
    font-weight: bold;
    padding: 10px;
    border: 1px solid #d9d9d9;
}
/* Styl nagłówków sortowalnych */
.gridview-header a {
    color: white; /* Kolor tekstu */
    text-decoration: none; /* Usuń podkreślenie */
}

.gridview-header a:hover {
    text-decoration: underline; /* Podkreślenie przy najechaniu */
    color: #FFD700; /* Zmiana koloru na złoty (lub dowolny inny) */
}
/* Styl wierszy GridView */
.gridview-row {
    background-color: #f9f9f9;
    border-bottom: 1px solid #d9d9d9;
    text-align: center;
}

.gridview-row:hover {
    background-color: #eef2f7; /* Efekt podświetlenia wiersza */
}

/* Styl pustego widoku */
.gridview-empty {
    font-size: 16px;
    color: #666666;
    padding: 20px;
}

/* Styl przycisków */
.btnAccept, .btnReject {
    border: none;
    padding: 5px 10px;
    font-size: 14px;
    border-radius: 5px;
    cursor: pointer;
    margin: 5px;
}

.btnAccept {
    background-color: #28a745;
    color: white;
}

.btnAccept:hover {
    background-color: #218838;
}

.btnReject {
    background-color: #dc3545;
    color: white;
}

.btnReject:hover {
    background-color: #c82333;
}


    .modal-content {
        background-color: #fefefe; /* Kolor tła modala */
        margin: 10% auto; /* Odstęp od góry ekranu */
        padding: 20px; /* Padding wewnętrzny */
        border: 1px solid #888; /* Obramowanie */
        width: 50%; /* Szerokość okna modalnego */
        box-shadow: 0 4px 8px 0 rgba(0, 0, 0, 0.2); /* Cień dla lepszego efektu */
        border-radius: 8px; /* Zaokrąglone rogi */
    }

</style>

<script>
    function switchView(viewIndex) {
        // Aktualizacja widoku MultiView poprzez wywołanie postbacku
        __doPostBack('<%= FriendsMV.UniqueID %>', viewIndex);

        // Aktualizacja aktywnego linku menu
        var menuItems = document.querySelectorAll('.menu-item');
        menuItems.forEach(item => item.classList.remove('active'));
        menuItems[viewIndex].classList.add('active');
    }
</script>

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

        <!-- panel z informacjami o użytkowniku -->
        <asp:Panel ID="FriendInfoPnl" runat="server" CssClass="newRowPanel" Visible="false">
            <div>
                <asp:LinkButton ID="CloseFriendInfoBtn" runat="server" CssClass="close-pnl-button" OnClick="CloseFriendInfoBtn_Click">&times;</asp:LinkButton>
                <ul class="notPointList">
                    <li>
                        <asp:Label ID="FriendLoginLbl" runat="server" Font-Bold="true" Text="Login:" AssociatedControlID="FrLoginLbl" />
                        <asp:Label ID="FrLoginLbl" runat="server" Text="" />
                    </li>
                    <li>
                        <asp:Label ID="FriendNameLbl" runat="server" Font-Bold="true" Text="Imię i nazwisko:" AssociatedControlID="FrNameLbl" />
                        <asp:Label ID="FrNameLbl" runat="server" Text="" />
                    </li>
                    <li>
                        <asp:Label ID="FriendCityLbl" runat="server" Font-Bold="true" Text="Miasto:" AssociatedControlID="FrCityLbl" />
                        <asp:Label ID="FrCityLbl" runat="server" Text="" />
                    </li>
                    <li>
                        <asp:Label ID="FriendUniversityLbl" runat="server" Font-Bold="true" Text="Uniwersytet:" AssociatedControlID="FrUniversityLbl" />
                        <asp:Label ID="FrUniversityLbl" runat="server" Text="" />
                    </li>
                    <li>
                        <asp:Label ID="FriendHobbyLbl" runat="server" Font-Bold="true" Text="Hobby:" AssociatedControlID="FrHobbyLbl" />
                        <asp:Label ID="FrHobbyLbl" runat="server" Text="" />
                    </li>
                </ul>
            </div>
        </asp:Panel>

        <!-- Menu nawigacyjne -->
        <%--<asp:Menu ID="FriendsMenu" runat="server" Orientation="Horizontal" CssClass="menu-item" OnMenuItemClick="FriendsMenu_MenuItemClick">
            <Items>
                <asp:MenuItem Text="Użytkownicy" Value="0" Selected="true"></asp:MenuItem>
                <asp:MenuItem Text="Znajomi" Value="1"></asp:MenuItem>
                <asp:MenuItem Text="Zaproszenia" Value="2"></asp:MenuItem>
            </Items>
            <StaticSelectedStyle BackColor="#28db51" />
        </asp:Menu>--%>
        <div class="custom-menu">
    <asp:Button ID="UsersButton" runat="server" Width="150px" Text="Użytkownicy" CssClass="menu-item" OnClick="SwitchToUsersView" />
    <asp:Button ID="FriendsButton" runat="server" Width="150px" Text="Znajomi" CssClass="menu-item" OnClick="SwitchToFriendsView" />
    <asp:Button ID="RequestsButton" runat="server" Width="150px" Text="Zaproszenia" CssClass="menu-item" OnClick="SwitchToRequestsView" />
</div>
        <!-- Główna zawartość -->
        <asp:MultiView ID="FriendsMV" runat="server" ActiveViewIndex="0" OnActiveViewChanged="FriendsMV_ActiveViewChanged">

            <!-- Widok użytkowników -->
            <asp:View ID="UsersView" runat="server">
                <div class="users-view-container">                    
                    <h4>Przeglądaj użytkowników</h4>
                    <div class="search-bar">
                        <ul class="notPointList">
                            <li>
                                <asp:TextBox ID="SearchUsersTextBox" runat="server" CssClass="search-input" Placeholder="Wyszukaj użytkownika..." />
                            </li>
                            <li>

                                <asp:Button ID="SearchUsersButton" runat="server" Text="Szukaj" CssClass="search-btn" OnClick="SearchUsersButton_Click" />
                                <asp:Button ID="DisplayAllUsersBtn" runat="server" Text="Pokaż wszystkich" CssClass="search-btn" OnClick="DisplayAllUsersBtn_Click" />
                            </li>
                        </ul>
                    </div>
                    <hr />
                    <div style="text-align: center;">
                        <asp:DropDownList ID="SortUserDdl" runat="server" Width="200px" OnSelectedIndexChanged="SortUserDdl_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="Default" Text="-- sortuj --" />
                            <asp:ListItem Value="NameUp" Text="A-Z" />
                            <asp:ListItem Value="NameDown" Text="Z-A" />
                            <asp:ListItem Value="UniversityUp" Text="Uniwersytet (rosnąco)" />
                            <asp:ListItem Value="UniversityDown" Text="Uniwersytet (malejąco)" />
                            <asp:ListItem Value="CityUp" Text="Miasto (rosnąco)" />
                            <asp:ListItem Value="CityDown" Text="Miasto (malejąco)" />
                        </asp:DropDownList>
                    </div>
                    <div class="users-list">
                        <asp:Repeater ID="UsersRepeater" runat="server" OnItemDataBound="UsersRepeater_ItemDataBound">
                            <ItemTemplate>
                                <div class="user-item">
                                    <h3><%# Eval("Login") %></h3>
                                    <hr />
                                    <p>
                                        <strong>Imię i nazwisko:</strong> <%# Eval("Name") %> <%# Eval("Surname") %>
                                    </p>
                                    <p>
                                        <strong>Uczelnia:</strong> <%# Eval("University") %>
                                    </p>
                                    <p>
                                        <strong>Miejsce zamieszkania:</strong> <%# Eval("City") %>
                                    </p>
                                    <p>
                                        <strong>Hobby:</strong> <%# Eval("Hobby") %>
                                    </p>
                                    <div class="button-container">
                                        <asp:Button ID="AddFriendBtn" runat="server" CssClass="add-friend-btn" Text="Dodaj" CommandArgument='<%# Eval("User_ID") %>' OnClick="AddFriendBtn_Click" />
                                        <asp:Button ID="FriendBtn" runat="server" CssClass="friend-btn" CommandArgument='<%# Eval("User_ID") %>' Text="Znajomy" ToolTip="Cofnij zaproszenie" OnClick="FriendBtn_Click" />
                                        <asp:Button ID="SendMessageBtn" runat="server" CssClass="send-message-btn" Text="Wyślij wiadomość" CommandArgument='<%# Eval("User_ID") %>' OnClick="SendMessageBtn_Click" />
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </asp:View>

            <!-- Widok znajomych -->
            <asp:View ID="FriendsView" runat="server">
                <div class="friends-view-container">
                    <h4>Przeglądaj znajomych</h4>
                    <div style="text-align:center;">
                                <asp:DropDownList ID="SortFriendDdl" runat="server" Width="200px" OnSelectedIndexChanged="SortFriendDdl_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Value="Default" Text="-- sortuj --" />
                                    <asp:ListItem Value="NameUp" Text="A-Z" />
                                    <asp:ListItem Value="NameDown" Text="Z-A" />
                                    <asp:ListItem Value="DateUp" Text="Data akceptacji (rosnąco)" />
                                    <asp:ListItem Value="DateDown" Text="Data akceptacji (malejąco)" />
                                </asp:DropDownList>
                    </div>
                    <hr />
                    <div class="friends-list">
                        <asp:Repeater ID="FriendsRepeater" runat="server">
                            <ItemTemplate>
                                <div class="user-item">
                                    <h3><%# Eval("FriendLogin") %></h3>
                                    <hr />
                                    <p>
                                        <strong>Znajomi od:</strong> <%# ((DateTime)Eval("AcceptedDate")).ToString("yyyy-MM-dd HH:mm") %>
                                    </p>
                                    <div class="button-container">
                                        <asp:Button ID="RemoveFriendButton" runat="server" Text="Usuń" CssClass="remove-friend-btn" ToolTip="Usuń znajomego" Width="100px" CommandArgument='<%# Eval("OtherUserId") %>' OnClick="RemoveFriendButton_Click" />
                                        <asp:Button ID="SendFriendMessageBtn" runat="server" CssClass="send-message-btn" Text="Wyślij wiadomość" CommandArgument='<%# Eval("OtherUserId") %>' OnClick="SendMessageBtn_Click" />
                                    </div>
                                    <asp:Button ID="ShowFriendInfoBtn" runat="server" Width="100%" Text="Informacje" CssClass="info-friend-btn" ToolTip="Pokaż informacje o znajomym" CommandArgument='<%# Eval("OtherUserId") %>' CommandName='<%# Eval("FriendLogin") %>' OnClick="ShowFriendInfoBtn_Click" />
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </asp:View>

            <!-- Widok zaproszeń -->
            <asp:View ID="RequestView" runat="server">
                <div class="users-view-container">
                    <h4>Przeglądaj zaproszenia</h4>
                    <ul class="notPointList">
                        <li>
                            <asp:TextBox ID="SearchFriendsRequestTxt" runat="server" CssClass="search-input" Placeholder="Wyszukaj zaproszenie..." />
                        </li>
                        <li>
                            <asp:Button ID="SearchRequestBtn" runat="server" Text="Pokaż wszystkich" CssClass="search-btn" OnClick="SearchRequestBtn_Click" />
                        </li>
                    </ul>


                    <asp:GridView ID="RequestGV" runat="server" Width="100%" AllowSorting="true"
                        OnRowDataBound="RequestGV_RowDataBound" AllowPaging="false" DataSourceID="RequestDS" AutoGenerateColumns="false"
                        CssClass="gridview">
                        <HeaderStyle CssClass="gridview-header" />
                        <RowStyle CssClass="gridview-row" />
                        <EmptyDataRowStyle CssClass="gridview-empty" />

                        <Columns>
                            <asp:BoundField DataField="FriendLogin" HeaderText="Nazwa" SortExpression="FriendLogin" ReadOnly="true">
                                <ItemStyle Width="100px" HorizontalAlign="Center" />
                            </asp:BoundField>

                            <asp:BoundField DataField="RequestDate" HeaderText="Data zaproszenia" SortExpression="RequestDate" ReadOnly="true">
                                <ItemStyle Width="200px" HorizontalAlign="Center" />
                            </asp:BoundField>

                            <asp:TemplateField HeaderText="Akcje">
                                <ItemTemplate>
                                    <asp:Button ID="AcceptRequestBtn" runat="server" Text="✔" ToolTip="Akceptuj" CssClass="btnAccept"
                                        OnClick="AcceptRequestBtn_Click" CommandArgument='<%# Eval("UserID") %>' />
                                    <asp:Button ID="RejectRequestBtn" runat="server" Text="🗑" ToolTip="Usuń" CssClass="btnReject"
                                        OnClick="RejectRequestBtn_Click" CommandArgument='<%# Eval("UserID") %>' />
                                </ItemTemplate>
                                <ItemStyle Width="150px" HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>

                        <EmptyDataTemplate>
                            <div class="gridview-empty">Brak zaproszeń</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                    <asp:ObjectDataSource ID="RequestDS" runat="server" SelectMethod="GetFriendsRequestList" EnablePaging="false" SortParameterName="sortExpression" OnSelecting="RequestDS_Selecting" TypeName="MeetStudents3._0.Controllers.UserServices">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="SearchFriendsRequestTxt" Name="searchKeys" PropertyName="Text" Type="String" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </div>
            </asp:View>

        </asp:MultiView>

    </ContentTemplate>
</asp:UpdatePanel>
<%--<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="MainUpdatePanel">
    <ProgressTemplate>
            <div class="proggressBar"></div>
    </ProgressTemplate>
</asp:UpdateProgress>--%>