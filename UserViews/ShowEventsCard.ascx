<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowEventsCard.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowEventsCard" %>


<style>
    /* Styl dla sekcji wyszukiwania i przycisków */
    /* Styl dla linku */
    .link-button {
        font-size: 0.9em;
        color: #007bff;
        text-decoration: none;
        margin-left: 10px;
        cursor: pointer;
    }

        .link-button:hover {
            text-decoration: underline;
        }
    /* Styl dla GridView */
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

    .btn-exit-event {
        background-color: #ff0e0e; /* Zielony dla akcji */
        color: #ffffff;
        padding: 10px;
        border: none;
        border-radius: 5px; /* Zaokrąglone rogi */
        cursor: pointer;
        margin-top: 10px;
        transition: background-color 0.3s;
    }

        .btn-exit-event:hover {
            background-color: #871212;
        }

    .success-panel {
        border: 2px solid #0c0;
        padding: 20px;
        background-color: #cfc;
        margin-bottom: 10px;
        z-index:1001;
    position: fixed;
    }

    .close-button {
        margin-top: 10px;
    }
</style>
<script>
    $(document).ready(function() {
        $(".datepicker").datepicker({ dateFormat: 'yy-mm-dd' });
    });
</script>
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

          <!-- Panel SUKCESU -->
        <asp:Panel ID="PaymentSuccessPanel" runat="server" CssClass="success-panel" Visible="false">
            <h3>Płatność została pomyślnie zrealizowana</h3>
            <p>
                Dziękujemy za dokonanie płatności. Transakcja przebiegła bez problemów.
            </p>
            <asp:Button ID="CloseSuccessButton"
                        runat="server"
                        Text="Zamknij"
                        CssClass="close-button"
                        OnClick="CloseSuccessButton_Click" />
        </asp:Panel>

        <!-- Panel BŁĘDU -->
        <asp:Panel ID="PaymentErrorPanel" runat="server" CssClass="error-panel" Visible="False">
            <h3>Wystąpił problem z płatnością</h3>
            <p>
                Przepraszamy, ale wystąpił błąd podczas przetwarzania płatności.
                Spróbuj ponownie lub skontaktuj się z obsługą.
            </p>
            <asp:Button ID="CloseErrorButton"
                        runat="server"
                        Text="Zamknij"
                        CssClass="close-button"
                        OnClick="CloseErrorButton_Click" />
        </asp:Panel>

        <!-- panel do edycji płatności -->
        <asp:Panel ID="PaymentsInfoPnl" runat="server" CssClass="newRowPanel" Visible="false">
            <div>
                <asp:LinkButton ID="PaymentsInfoCloseBtn" runat="server" CssClass="close-pnl-button" OnClick="PaymentsInfoCloseBtn_Click">&times;</asp:LinkButton>
                <ul class="notPointList">
                    <li>
                        <asp:Label ID="HasPaymentLbl" runat="server" Font-Bold="true" Text="Wymagana płatność:" AssociatedControlID="HasPaymentChk" />
                        <asp:CheckBox ID="HasPaymentChk" runat="server" AutoPostBack="true" OnCheckedChanged="HasPaymentChk_CheckedChanged" />
                    </li>
                    <li>
                        <asp:Label ID="PaymentAmountLbl" runat="server" Font-Bold="true" Text="Kwota płatności:" AssociatedControlID="PaymentAmountTxt" />
                        <asp:TextBox ID="PaymentAmountTxt" runat="server" AutoPostBack="true" OnTextChanged="PaymentAmountTxt_TextChanged" />
                    </li>
                    <li>
                        <asp:Label ID="PaymentTermLbl" runat="server" Font-Bold="true" Text="Termin płatności:" AssociatedControlID="PaymentTermTxt" />
                        <asp:TextBox ID="PaymentTermTxt" runat="server" AutoPostBack="true" OnTextChanged="PaymentTermTxt_TextChanged" />
                    </li>
                </ul>
            </div>
        </asp:Panel>

        <!-- panel do konfliktu Events Date -->
        <asp:Panel ID="ConflictEventsPnl" runat="server" CssClass="error-panel-wrapper" Width="900px" Visible="false">
                <div class="error-panel">
                    <ul class="notPointList">
                        <li>
                            <asp:Image ID="InfoImg" runat="server" ImageUrl="~/Images/information-icon.png" Width="50px" CssClass="error-icon" />
                            <asp:Label ID="ConflictEventsLbl" runat="server" Text="" Font-Bold="true" />
                        </li>
                        <li style="text-align:center;">
                            <asp:Button ID="ConflictConfirmBtn" runat="server" OnClick="ConflictConfirmBtn_Click" Width="250px" Text="Tak" CausesValidation="false" CssClass="btn-join-event" />
                            <asp:Button ID="ConflictCancelBtn" runat="server" OnClick="ConflictCancelBtn_Click" Width="250px" Text="Nie" CausesValidation="false" CssClass="btn-join-event" style="background-color:red;" />
                        </li>
                    </ul>
                </div>
            </asp:Panel>


        <div class="event-details-panel">
            <div class="tab-navigation">
                <asp:LinkButton ID="GeneralTab" runat="server" Text="Ogólne" OnClick="ShowGeneralTab" CssClass="tab-button" />
                <asp:LinkButton ID="SignUpsTab" runat="server" Text="Zapisy" OnClick="ShowSignUpsTab" CssClass="tab-button" />
                <asp:LinkButton ID="ContributionTab" runat="server" Text="Składka" OnClick="ShowContributionTab" CssClass="tab-button" />
            </div>
            <asp:MultiView ID="EventMultiView" runat="server" ActiveViewIndex="0">

                <!-- Zakładka Ogólne -->
                <asp:View ID="GeneralView" runat="server">
                    <div class="event-details-section">
                        <h2>Szczegóły wydarzenia</h2>
                        <!-- Dane szczegółowe o wydarzeniu -->
                        <% if (IsOrganizerHidden.Value == "false")
                            { %>
                        <div class="document_left_box">
                            <ul class="notPointList">
                                <li>
                                    <asp:Label ID="EventIDLbl" runat="server" Text="Nr wydarzenia:" Width="150px" AssociatedControlID="EventIDInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventIDInfoLbl" runat="server" Width="200px" />
                                </li>
                                <li>
                                    <asp:Label ID="EventNameLbl" runat="server" Text="Nazwa:" Width="150px" AssociatedControlID="EventNameInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventNameInfoLbl" runat="server" Width="200px" />
                                </li>
                                <li>
                                    <asp:Label ID="EventTypeLbl" runat="server" Text="Rodzaj wydarzenia:" Width="150px" AssociatedControlID="EventTypeInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventTypeInfoLbl" runat="server" Width="200px" />
                                </li>
                                <li>
                                    <asp:Label ID="EventDescLbl" runat="server" Text="Opis:" Width="150px" style="vertical-align:top;" AssociatedControlID="EventDescInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventDescInfoLbl" runat="server" Width="200px" />
                                </li>
                            </ul>
                        </div>
                        <div class="document_right_box">
                            <ul class="notPointList">
                                <li>
                                    <asp:Label ID="EventDateLbl" runat="server" Text="Data wydarzenia:" Width="150px" AssociatedControlID="EventDateInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventDateInfoLbl" runat="server" Width="200px" />
                                </li>
                                <li>
                                    <asp:Label ID="EventCityLbl" runat="server" Text="Miasto:" Width="150px" AssociatedControlID="EventCityInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventCityInfoLbl" runat="server" Width="200px" />
                                </li>
                                <li>
                                    <asp:Label ID="EventPostCodeLbl" runat="server" Text="Kod pocztowy:" Width="150px" AssociatedControlID="EventPostCodeInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventPostCodeInfoLbl" runat="server" Width="200px" />
                                </li>
                                <li>
                                    <asp:Label ID="EventLocationLbl" runat="server" Text="Dokładne miejsce:" Width="150px" AssociatedControlID="EventLocationInfoLbl" Font-Bold="true" />
                                    <asp:Label ID="EventLocationInfoLbl" runat="server" Width="200px" />
                                </li>
                            </ul>
                        </div>
                        <% }
                            else
                            { %>
                        <div class="document_left_box">
                            <ul class="notPointList">
                                <li>
                                    <asp:Label ID="IdLbl" runat="server" Text="Nr wydarzenia:" Width="150px" AssociatedControlID="EventIDTxt" Font-Bold="true" />
                                    <asp:TextBox ID="EventIDTxt" runat="server" Width="200px" Enabled="false" />
                                </li>
                                <li>
                                    <asp:Label ID="NameLbl" runat="server" Text="Nazwa:" Width="150px" AssociatedControlID="EventNameTxt" Font-Bold="true" />
                                    <asp:TextBox ID="EventNameTxt" runat="server" Width="200px" AutoPostBack="true" TextMode="SingleLine" OnTextChanged="EventNameTxt_TextChanged" />
                                </li>
                                <li>
                                    <asp:Label ID="TypeLbl" runat="server" Text="Rodzaj wydarzenia:" Width="150px" AssociatedControlID="EventTypeDdl" Font-Bold="true" />
                                    <asp:DropDownList ID="EventTypeDdl" runat="server" Width="200px" AutoPostBack="true" OnSelectedIndexChanged="EventTypeDdl_SelectedIndexChanged">
                                        <asp:ListItem Text="Spotkanie" Value="Meeting"></asp:ListItem>
                                        <asp:ListItem Text="Wycieczka" Value="Trip"></asp:ListItem>
                                        <asp:ListItem Text="Impreza" Value="Party"></asp:ListItem>
                                    </asp:DropDownList>
                                </li>
                                <li>
                                    <asp:Label ID="DescLbl" runat="server" Text="Opis:" Width="150px" AssociatedControlID="EventDescTxt" Font-Bold="true" />
                                    <asp:TextBox ID="EventDescTxt" runat="server" Width="200px" AutoPostBack="true" TextMode="MultiLine" Rows="3" OnTextChanged="EventDescTxt_TextChanged" />
                                </li>
                            </ul>
                        </div>
                        <div class="document_right_box">
                            <ul class="notPointList">
                                <li>
                                    <asp:Label ID="DateLbl" runat="server" Text="Data wydarzenia:" AssociatedControlID="EventDateTxt" Width="150px" Font-Bold="true" />
                                    <asp:TextBox ID="EventDateTxt" runat="server" Width="200px" AutoPostBack="true" Placeholder ="yyyy-MM-dd HH:mm" CssClass="datepicker" OnTextChanged="EventDateTxt_TextChanged" />
                                </li>
                                <li>
                                    <asp:Label ID="CityLbl" runat="server" Text="Miasto:" Width="150px" AssociatedControlID="EventCityTxt" Font-Bold="true" />
                                    <asp:TextBox ID="EventCityTxt" runat="server" Width="200px" AutoPostBack="true" TextMode="SingleLine" OnTextChanged="EventCityTxt_TextChanged" />
                                </li>
                                <li>
                                    <asp:Label ID="PostCodeLbl" runat="server" Text="Kod pocztowy:" Width="150px" AssociatedControlID="EventPostCodeTxt" Font-Bold="true" />
                                    <asp:TextBox ID="EventPostCodeTxt" runat="server" Width="200px" AutoPostBack="true" MaxLength="6" TextMode="SingleLine" OnTextChanged="EventPostCodeTxt_TextChanged"/>
                                </li>
                                <li>
                                    <asp:Label ID="LocationLbl" runat="server" Text="Dokładne miejsce:" Width="150px" AssociatedControlID="EventLocationTxt" Font-Bold="true" />
                                    <asp:TextBox ID="EventLocationTxt" runat="server" Width="200px" AutoPostBack="true" TextMode="SingleLine" OnTextChanged="EventLocationTxt_TextChanged" />
                                </li>
                            </ul>
                        </div>
                        <% } %>
                    </div>
                </asp:View>

                <!-- Zakładka Zapisy -->                
                <asp:View ID="SignUpsView" runat="server">
                    <div class="event-signups-section">
                        <h2>Lista zapisanych uczestników</h2>

                        <ul class="notPointList">
                            <li>
                                <asp:Label ID="SearchKeysLbl" runat="server" Text="Wyszukaj uczestnika:" AssociatedControlID="SearchKeysTxt" Font-Bold="true" Width="180px" />
                                <asp:TextBox ID="SearchKeysTxt" runat="server" Width="200px" AutoPostBack="true" OnTextChanged="SearchKeysTxt_TextChanged" />
                            </li>
                            <li style="text-align:center;">
                                <asp:Button ID="DeleteSearchKeysBtn" runat="server" Width="200px" Text="Pokaż wszystkich" OnClick="DeleteSearchKeysBtn_Click" CssClass="btn-join-event" />
                                <asp:Button ID="JoinEventBtn" runat="server" Text="Dołącz do wydarzenia" Width="200px" OnClick="JoinEventBtn_Click" CssClass="btn-join-event" />
                                <asp:Button ID="ExitEventBtn" runat="server" Text="Opuść" ToolTip="Opuść uczestnictwo we wydarzeniu" Width="200px" OnClick="ExitEventBtn_Click" CssClass="btn-exit-event" Visible="false" />
                            </li>
                        </ul>
                        <asp:GridView ID="EventLineGV" runat="server" CssClass="gridview" Width="100%" AllowSorting="true" OnRowDataBound="EventLineGV_RowDataBound" AllowPaging="true" PageSize="15" DataSourceID="EventLineDS" AutoGenerateColumns="False">
                        <HeaderStyle CssClass="gridview-header" />
                        <RowStyle CssClass="gridview-row" />
                        <EmptyDataRowStyle CssClass="gridview-empty" />
                            <Columns>
                                <asp:BoundField DataField="User_Name" HeaderText="Imię" SortExpression="User_Name" />
                                <asp:BoundField DataField="User_Surname" HeaderText="Nazwisko" SortExpression="User_Surname" />
                                <asp:BoundField DataField="User_Type" HeaderText="Rola" SortExpression="User_Type" />
                                <asp:BoundField DataField="Join_Date" HeaderText="Data dołączenia" SortExpression="Join_Date" />
                            </Columns>
                            <EmptyDataTemplate>
                                <center>Brak wpisów</center>
                            </EmptyDataTemplate>
                        </asp:GridView>
                        <asp:ObjectDataSource ID="EventLineDS" runat="server"
                            SelectMethod="GetEventsLineList" SelectCountMethod="CountEnvetLineList" EnablePaging="true" SortParameterName="sortExpression"
                            TypeName="MeetStudents3._0.Controllers.EventServices" OnSelecting="EventLineDS_Selecting">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="EventIdHidden" Name="eventId" PropertyName="Value" Type="Int32" />
                                <asp:ControlParameter ControlID="SearchKeysTxt" Name="searchKeys" PropertyName="Text" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </div>
                </asp:View>

                <!-- Zakładka Składka -->
                <asp:View ID="ContributionView" runat="server">
                    <div class="event-contribution-section">
                        <h2>Składka na wydarzenie</h2>
                        <p><strong>Wymagana składka:</strong> <asp:TextBox ID="ContributionAmountTxt" runat="server" Enabled="false" /></p>
                        <p><strong>Data wpłaty:</strong> <asp:TextBox ID="ContributionDateTxt" runat="server" Enabled="false" /></p>
                        <asp:Button ID="ContributeBtn" runat="server" Text="Wpłać składkę" CssClass="btn-contribute" OnClick="ContributeBtn_Click"/>
                        <asp:Button ID="PaymentSettingsBtn" runat="server" Text="Ustawienia" ToolTip="Ustawienia płatności" OnClick="PaymentSettingsBtn_Click" CssClass="btn-contribute" Visible="false" />
                    </div>
                </asp:View>

            </asp:MultiView>


            <!-- Sekcja komentarzy -->
            <div class="comments-section">
                <h2>Komentarze</h2>
                <ul class="notPointList">
                    <li>
                        <asp:TextBox ID="CommentTxt" runat="server" CssClass="comment-input" TextMode="MultiLine" MaxLength="200" />
                    </li>
                    <li>
                        <asp:Button ID="AddCommentBtn" runat="server" Text="Dodaj komentarz" CssClass="btn-add-comment" OnClick="AddCommentBtn_Click" />
                    </li>
                </ul>
                <asp:Repeater ID="CommentsRepeater" runat="server" DataSourceID="CommentsDS">
                    <ItemTemplate>
                        <div class="comment-item">
                            <p><strong><%# Eval("Username") %>:</strong> <%# Eval("Comment") %></p>
                            <p class="comment-date"><%# Eval("Date", "{0:yyyy-MM-dd HH:mm}") %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:ObjectDataSource ID="CommentsDS" runat="server"
                    SelectMethod="GetCommentsList"
                    TypeName="MeetStudents3._0.Controllers.EventServices">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="EventIdHidden" Name="eventId" PropertyName="Value" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </div>
        </div>
        <asp:HiddenField ID="EventIdHidden" runat="server" />
        <asp:HiddenField ID="IsOrganizerHidden" runat="server" />
    </ContentTemplate>
</asp:UpdatePanel>
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="MainUpdatePanel">
    <ProgressTemplate>
            <div class="proggressBar"></div>
    </ProgressTemplate>
</asp:UpdateProgress>