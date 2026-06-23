<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowEventsList.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowEventsList" %>


 <script type="text/javascript">

    function toggleFilterPanel() {
        var filterPanel = document.getElementById('<%= FilterPanel.ClientID %>');
        if (filterPanel.style.display === "none" || filterPanel.style.display === "") {
            filterPanel.style.display = "block";
        } else {
            filterPanel.style.display = "none";
        }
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

        <!-- Przyciemnione tło -->
        <asp:Panel ID="OverlayBackground" runat="server" CssClass="overlay-back" Visible="false"></asp:Panel>
        
        <!-- Panel z filtrami -->
        <asp:Panel ID="FilterPanel" runat="server" CssClass="filter-container" Visible="false" DefaultButton="SearchBtn">
            <ul>
                <li>
                    <asp:Label ID="SearchKeysLbl" runat="server" Text="Słowa kluczowe:"
                        AssociatedControlID="SearchKeysTxt" Width="150px"></asp:Label>
                    <asp:TextBox ID="SearchKeysTxt" runat="server" Width="200px"></asp:TextBox>
                </li>
                <li>
                    <asp:Label ID="EventIdLbl" runat="server" Text="Nr eventu:"
                        AssociatedControlID="EventIdTxt" Width="150px"></asp:Label>
                    <asp:TextBox ID="EventIdTxt" runat="server" Width="200px"></asp:TextBox>
                </li>
                <li>
                    <asp:Label ID="NameLbl" runat="server" Text="Nazwa eventu:"
                        AssociatedControlID="NameTxt" Width="150px"></asp:Label>
                    <asp:TextBox ID="NameTxt" runat="server" Width="200px"></asp:TextBox>
                </li>
                <li>
                    <asp:Label ID="UserIdLbl" runat="server" Text="Użytkownik:"
                        AssociatedControlID="UserIdTxt" Width="150px"></asp:Label>
                    <asp:TextBox ID="UserIdTxt" runat="server" Width="200px"></asp:TextBox>
                </li>
                <li>
                    <asp:Button ID="SearchBtn" runat="server" CssClass="btn-search" Text="Szukaj"
                        OnClick="SearchBtn_Click" />
                    <asp:Button ID="DisplayAllBtn" runat="server" CssClass="btn-search" Text="Pokaż wszystko"
                        OnClick="DisplayAllBtn_Click" />
                    <asp:Button ID="CloseBtn" runat="server" CssClass="btn-search" Text="Zamknij" OnClick="CloseBtn_Click" />
                </li>
            </ul>
        </asp:Panel>
        <div>
            <h3>Eventy</h3>
            <div style="justify-content:center; text-align:center;">
                <asp:DropDownList ID="SortExpressionDdl" runat="server" Width="200px" OnSelectedIndexChanged="SortExpressionDdl_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Value="" Text="-- Sortuj --" />
                    <asp:ListItem Value="Name" Text="Nazwa" />
                    <asp:ListItem Value="Type" Text="Typ" />
                    <asp:ListItem Value="Description" Text="Opis" />
                    <asp:ListItem Value="Created_By_ID" Text="Utworzone przez" />
                    <asp:ListItem Value="Event_Date" Text="Data" />
                </asp:DropDownList>
                <asp:Button ID="ShowFilterBtn" runat="server" CssClass="btn-search" Width="100px" Text="Filtry" OnClick="ShowFilterBtn_Click" />
                <asp:Button ID="AddNewEventBtn" runat="server" CssClass="btn-search" Width="160px" Visible="false" Text="Utwórz event" OnClick="AddNewEventBtn_Click" />
            </div>
            <div class="tile-container">
                <asp:Repeater ID="EventRepeater" runat="server" EnableViewState="false" DataSourceID="EventsListDS">
                    <ItemTemplate>
                        <% if (Session["LogInUser"] != null)
                            { %>
                        <!-- Wyświetla klikalny kafelek dla zalogowanych użytkowników -->
                            <asp:HyperLink
                                ID="EventLink"
                                runat="server"
                                CssClass="tile-link" Style="text-decoration: none;"
                                NavigateUrl='<%# Eval("Event_ID", $"~/Views/EventsCard.aspx?EventID=" + Eval("Event_ID")) %>'>
                                    <div class="tile">
                                        <h4><%# Eval("Name") %></h4>
                                        <div class="event-type"><%# Eval("Type_Desc") %></div>
                                <hr />
                                        <p><strong>Opis:</strong> <%# Eval("Description") %></p>
                                        <p><strong>Data:</strong> <%# Eval("Event_Date", "{0:yyyy-MM-dd}") %></p>
                                        <p class="event-footer">Dołącz do tego wydarzenia i zostań częścią społeczności!</p>
                                    </div>
                                </asp:HyperLink>
                             <% }
                            else
                            { %>
                            <!-- Wyświetla kafelek bez linku dla niezalogowanych użytkowników -->

                            <div class="tile">
                                <h4><%# Eval("Name") %></h4>
                                <div class="event-type"><%# Eval("Type_Desc") %></div>
                                <hr />
                                <p><strong>Opis:</strong> <%# Eval("Description") %></p>
                                <p><strong>Data:</strong> <%# Eval("Event_Date", "{0:yyyy-MM-dd}") %></p>
                                <div class="login-warning">
                                    <p class="login-warning">Zaloguj się, aby zobaczyć szczegóły wydarzenia.</p>
                                </div>
                            </div>
                        <% } %>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:ObjectDataSource ID="EventsListDS" runat="server"
                    SelectMethod="GetEventsList"
                    SelectCountMethod="CountEventsList"
                    TypeName="MeetStudents3._0.Controllers.EventServices"
                    OnSelecting="EventsListDS_Selecting">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="SearchKeysTxt" Name="searchKeys" PropertyName="Text" Type="String" />
                        <asp:ControlParameter ControlID="EventIdTxt" Name="iD" PropertyName="Text" Type="Int32" />
                        <asp:ControlParameter ControlID="NameTxt" Name="name" PropertyName="Text" Type="String" />
                        <asp:ControlParameter ControlID="UserIdTxt" Name="userID" PropertyName="Text" Type="String" />
                        <asp:ControlParameter ControlID="SortExpressionDdl" Name="sortExpression" PropertyName="SelectedValue" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="MainUpdatePanel">
    <ProgressTemplate>
            <div class="proggressBar"></div>
    </ProgressTemplate>
</asp:UpdateProgress>
