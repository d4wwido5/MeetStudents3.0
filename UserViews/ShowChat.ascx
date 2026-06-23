<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowChat.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowChat" %>
<style>
    /* Kontener ogólny dla całego układu czatu */
.chat-container {
    display: flex;
    flex-direction: column;
    height: 80vh;
    background-color: #f9f9f9;
}

/* Pasek rozwijany u góry */
.chat-search-container {
    padding: 10px;
    background: #f9f9f9;
    border-bottom: 1px solid #ddd;
}

.search-header {
    display: flex;
    align-items: center;
    cursor: pointer;
}

.search-header:hover {
    background: #e6e6e6;
}

.search-header-text {
    margin-left: 10px;
    font-weight: bold;
    font-size: 16px;
}

.search-content {
    overflow: hidden;
    max-height: 0;
    opacity: 0;
    transition: max-height 0.3s ease-out, opacity 0.3s ease-out;
}

.search-content:not(.hidden) {
    max-height: 500px;
    opacity: 1;
    transition: max-height 0.3s ease-in, opacity 0.3s ease-in;
}

.search-input-container {
    display: flex;
    gap: 10px;
    padding: 10px 0;
}

.search-input {
    flex: 1;
    padding: 8px;
    border: 1px solid #ccc;
    border-radius: 5px;
}

.search-btn {
    padding: 8px 16px;
    background-color: #007bff;
    color: white;
    border: none;
    border-radius: 5px;
    cursor: pointer;
}

.search-btn:hover {
    background-color: #0056b3;
}

/* Układ listy czatów i okna dialogowego */
.chat-layout {
    display: flex;
    flex: 1; /* Wypełnia pozostałą przestrzeń poniżej paska wyszukiwania */
    overflow: hidden;
}

/* Lista czatów */
.chat-list {
    flex: 0 0 30%; /* Lista czatów zajmuje 30% szerokości */
    max-width: 300px;
    border-right: 1px solid #ddd;
    overflow-y: auto;
    background-color: #fff;
}

/* Styl dla elementów na liście czatów */
.chat-list-item {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 10px;
    border-bottom: 1px solid #ddd;
    position: relative;
}

.chat-list-item:hover {
    background-color: #f5f5f5;
    cursor: pointer;
}

.chat-list-item.active-chat {
    background-color: #007bff;
    color: #fff;
    border-left: 4px solid #0056b3;
}

/* Przycisk do otwierania menu */
.menu-btn {
    background: none;
    border: none;
    cursor: pointer;
    font-size: 16px;
}

/* Styl dla rozwijanego menu */
.chat-menu {
    position: absolute;
    right: 10px;
    top: 50%;
    transform: translateY(-50%);
    background-color: white;
    border: 1px solid #ddd;
    border-radius: 5px;
    box-shadow: 0px 4px 6px rgba(0, 0, 0, 0.1);
    z-index: 10;
    display: none;
}

.chat-menu ul {
    list-style: none;
    margin: 0;
    padding: 0;
}

.chat-menu ul li {
    padding: 10px 20px;
    cursor: pointer;
    transition: background-color 0.3s ease;
}

.chat-menu ul li:hover {
    background-color: #f5f5f5;
}

/* Klasa ukrywająca menu */
.chat-menu.hidden {
    display: none;
}

/* Okno dialogowe */
.chat-window {
    flex: 1; /* Okno dialogowe zajmuje resztę miejsca */
    display: flex;
    flex-direction: column;
    background: #ffffff;
}

/* Wiadomości */
.messages {
    flex: 1; /* Wypełnia przestrzeń pionową */
    overflow-y: auto;
    padding: 15px;
    background: #f2f2f2;
}

.message {
    margin: 10px 0;
    padding: 10px;
    border-radius: 8px;
    background: #fff;
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

/* Pole do wysyłania wiadomości */
.input-container {
    display: flex;
    padding: 10px;
    border-top: 1px solid #ddd;
    background: white;
}

.message-input {
    flex: 1;
    padding: 10px;
    border: 1px solid #ddd;
    border-radius: 5px;
    margin-right: 10px;
}

.send-btn {
    padding: 10px 20px;
    background-color: #28a745;
    color: white;
    border: none;
    border-radius: 5px;
    cursor: pointer;
    transition: background-color 0.3s ease;
}

.send-btn:hover {
    background-color: #218838;
}

.delete-btn {
    background-color: #dc3545;
    color: white;
    border: none;
    margin-left:10px;
    border-radius: 5px;
    padding: 5px 10px;
    cursor: pointer;
    font-size: 16px;
    transition: background-color 0.3s ease;
}

.delete-btn:hover {
    background-color: #c82333;
}

/* Podświetlenie nieodczytanych czatów */
.unread-chat {
    background-color: #ffe5e5;
    font-weight: bold;
    border-left: 4px solid #ff6666;
}

.unread-chat:hover {
    background-color: #ffcccc;
}

.start-chat-btn {
    margin-left: 10px;
    padding: 5px 10px;
    background-color: #28a745;
    color: #fff;
    border: none;
    border-radius: 3px;
    cursor: pointer;
    transition: background-color 0.3s ease;
}
.start-chat-btn:hover {
    background-color: #218838;
}
</style>
<script src="/signalr/hubs"></script>
<script type="text/javascript">

    function selectUser(userID, event) {
       
        // Ustaw wybrany UserID do ukrytego pola
        document.getElementById('<%= SelectedUserIDHidden.ClientID %>').value = userID;
        localStorage.clear();
        // Zapisz wybranego użytkownika w localStorage
        localStorage.setItem('selectedChatUserId', userID);

        // Znajdź wszystkie elementy czatu i usuń aktywne klasy
        const chatItems = document.querySelectorAll('.chat-list-item');
        chatItems.forEach(item => item.classList.remove('active-chat'));

        // Dodaj klasę aktywnej rozmowy do wybranego elementu
        const selectedItem = document.querySelector(`[data-userid='${userID}']`);
        if (selectedItem) {
            selectedItem.classList.add('active-chat');
            selectedItem.classList.remove('unread-chat');
        } else {
            console.error(`Nie znaleziono elementu z data-userid: ${userID}`);
        }

        $.ajax({
            type: 'POST',
            url: '<%= ResolveUrl("~/ShowChat.aspx/MarkMessagesAsRead") %>',
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            data: JSON.stringify({
                receiverId: parseInt('<%= Session["UserID"] %>'), // Aktualny użytkownik
            senderId: userID // Nadawca wiadomości
        }),
            success: function (response) {
                console.log('Wiadomości oznaczone jako odczytane.');
            },
            error: function (xhr, status, error) {
                console.error('Błąd podczas oznaczania wiadomości jako odczytane:', error);
            }
        });

        // Opcjonalnie zapisz wybrany czat w localStorage
        localStorage.setItem('selectedChatUserId', userID);
        // Wywołaj LoadMessages
        __doPostBack('<%= ChatListRepeater.UniqueID %>', userID);
    }

    document.addEventListener('DOMContentLoaded', () => {
        const selectedUserId = localStorage.getItem('selectedChatUserId');
        if (selectedUserId) {
            const selectedItem = document.querySelector(`[data-userid="${selectedUserId}"]`);
            if (selectedItem) {
                selectedItem.classList.add('active-chat');
            }
        }
    });

    function markMessagesAsReadInUI() {
        const unreadMessages = document.querySelectorAll('.message.unread');
        unreadMessages.forEach(msg => {
            msg.classList.remove('unread');
            msg.classList.add('read');
        });
    }

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        // Pobierz zapisanego użytkownika z localStorage
        const selectedChatUserId = localStorage.getItem('selectedChatUserId');

        if (selectedChatUserId) {
            // Przywróć zaznaczenie aktywnego czatu
            highlightUser(selectedChatUserId);
        }
        scrollToBottom();
    });

    function clearAllChatSelections() {
        // Znajdź wszystkie elementy czatów i usuń klasę 'active-chat'
        const chatItems = document.querySelectorAll('.chat-list-item');
        chatItems.forEach(item => {
            item.classList.remove('active-chat');
        });
    }
    
    function highlightUser(userID) {
        // Usuń zaznaczenie z wszystkich elementów czatu
        const chatItems = document.querySelectorAll('.chat-list-item');
        chatItems.forEach(item => item.classList.remove('active-chat'));

        // Dodaj klasę aktywnej rozmowy do wybranego elementu
        const selectedItem = document.querySelector(`[data-userid='${userID}']`);
        if (selectedItem) {
            selectedItem.classList.add('active-chat');
        }
    }

    document.querySelectorAll('.select-user-button').forEach(button => {
        button.addEventListener('click', function () {
            const userID = this.getAttribute('data-userid');
            localStorage.setItem('selectedUserID', userID);
            highlightUser(userID);
        });
    });

    function scrollToBottom() {
        var messagesContainer = document.getElementById("messagesContainer");
        messagesContainer.scrollTop = messagesContainer.scrollHeight;
    }

    // Wywołanie przewijania po załadowaniu strony
    window.onload = function () {
        scrollToBottom();
    };

    function toggleSearchResults(event) {
        event.stopPropagation(); // Zatrzymanie propagacji zdarzenia
        const btn = document.getElementById('toggleBtn');
        const content = document.getElementById('searchSectionContent');

        if (content.classList.contains('hidden')) {
            content.classList.remove('hidden');
            btn.textContent = '🔼'; // Zmieniamy ikonę na "zamknij"
        } else {
            content.classList.add('hidden');
            btn.textContent = '🔽'; // Zmieniamy ikonę na "otwórz"
        }
    }

    function toggleSearchSection() {
        console.log("Kliknięto nagłówek sekcji wyszukiwania");
        // Dodatkowa logika, jeśli nagłówek ma swoje zachowanie
    }

    // Funkcja otwierająca/zamykająca menu
    //function toggleChatMenu(userId) {
    //    const menu = document.getElementById(`chatMenu_${userId}`);

    //    if (!menu) {
    //        console.error(`Nie znaleziono menu dla userId: ${userId}`);
    //        return;
    //    }

    //    // Ukryj wszystkie inne menu
    //    document.querySelectorAll('.chat-menu').forEach(m => {
    //        if (m !== menu) {
    //            m.classList.add('hidden');
    //        }
    //    });

    //    // Przełącz widoczność menu
    //    menu.classList.toggle('hidden');
    //}

    // Funkcja pokazująca szczegóły czatu (przykładowa)
    function viewChatDetails(userId) {
        console.log(`Wyświetlono szczegóły czatu dla userId ${userId}`);
    }

    // Ukryj wszystkie menu, gdy użytkownik kliknie poza nimi
    //document.addEventListener('click', function (event) {
    //    const isMenu = event.target.closest('.chat-menu');
    //    const isMenuButton = event.target.closest('.menu-btn');

    //    if (!isMenu && !isMenuButton) {
    //        document.querySelectorAll('.chat-menu').forEach(menu => {
    //            menu.classList.add('hidden');
    //        });
    //    }
    //});

    // Ukryj menu, gdy użytkownik kliknie poza nim
    document.addEventListener('click', function (event) {
        const isMenu = event.target.closest('.chat-menu');
        const isMenuButton = event.target.closest('.menu-btn');

        if (!isMenu && !isMenuButton) {
            document.querySelectorAll('.chat-menu').forEach(menu => {
                menu.classList.add('hidden');
            });
        }
    });

</script>
<asp:UpdatePanel ID="MainUpdatePanel" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="chat-container">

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

            <asp:Panel ID="MsgPanel" runat="server" CssClass="error-panel-wrapper" Visible="false">
                <div class="error-panel">
                    <ul class="notPointList">
                        <li>
                            <asp:Label ID="MsgLbl" runat="server" Text="" Font-Bold="true" />
                        </li>
                        <li>
                            <asp:Button ID="MsgConfirmBtn" runat="server" OnClick="MsgConfirmBtn_Click" Text="Tak" CausesValidation="false" CssClass="btn-close-error" />
                            <asp:Button ID="MsgCancelBtn" runat="server" OnClick="MsgCancelBtn_Click" Text="Nie" CausesValidation="false" CssClass="btn-close-error" />
                        </li>
                    </ul>
                </div>
            </asp:Panel>

            <!-- Pasek rozwijany z wyszukiwaniem -->
    <div class="chat-search-container">
        <div class="search-header">
            <asp:Button ID="ToggleBtn" runat="server" Text="🔽" Style="background:none; border:none; display: flex; align-items: center; padding:0; cursor:pointer; font-size:16px; margin-top: 1rem;" Width="50px" OnClick="ToggleBtn_Click" />
            <span class="search-header-text">Wyszukaj użytkownika</span>
        </div>
        <div id="searchSectionContent" runat="server" class="search-content hidden">
            <div class="search-input-container">
                <asp:TextBox ID="SearchUserTextBox" runat="server" placeholder="Szukaj użytkownika..." CssClass="search-input" />
                <asp:Button ID="SearchUserButton" runat="server" Width="100px" Text="Szukaj" CssClass="search-btn" OnClick="SearchUserButton_Click" />
            </div>
            <div id="searchResultsContainer" class="search-results">
                <asp:Repeater ID="SearchResultsRepeater" runat="server" OnItemCommand="SearchResultsRepeater_ItemCommand">
                    <ItemTemplate>
                        <div class="chat-list-item"  data-userid='<%# Eval("User_ID") %>'>
                            <%# Eval("Login") %>
                            <asp:Button ID="StartChatButton" runat="server" Text="Rozpocznij czat" CommandName="StartChat" CommandArgument='<%# Eval("User_ID") %>' CssClass="start-chat-btn" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>

            <!-- Układ listy czatów i okna dialogowego -->
            <div class="chat-layout">
                <!-- Lista czatów -->
                <div class="chat-list">
                    <asp:Repeater ID="ChatListRepeater" runat="server" OnItemCommand="ChatListRepeater_ItemCommand">
                        <ItemTemplate>
                            <div class="chat-list-item <%# Eval("HasUnreadMessages") != null && (bool)Eval("HasUnreadMessages") ? "unread-chat" : "" %>"
                                data-userid='<%# Eval("UserID") %>'
                                onclick="selectUser('<%# Eval("UserID") %>', event)">
                                <span class="chat-item-text">
                                    <%# Eval("Login") %>: <%# Eval("LastMessageText") %>
                                </span>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

        <!-- Okno dialogowe -->
        <div class="chat-window">
                    <div id="messagesContainer" class="messages">
                        <asp:Literal ID="MessagesContainerLiteral" runat="server"></asp:Literal>
                    </div>
                    <div class="input-container">
                        <asp:TextBox ID="MessageTextBox" runat="server" placeholder="Napisz wiadomość..." CssClass="message-input" />
                        <asp:Button ID="SendMessageButton" runat="server" Width="200px" Text="Wyślij" CssClass="send-btn" OnClick="SendMessageButton_Click" />
                        <asp:Button ID="ChatMenuBtn" runat="server" CssClass="delete-btn" Width="50px" Text="🗑️" ToolTip="Usuń wiadomości" OnClick="ChatMenuBtn_Click" />
                    </div>
        </div>
    </div>
</div>

        <!-- Ukryte pole dla wybranego użytkownika -->
        <asp:HiddenField ID="SelectedUserIDHidden" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="SelectedCommandHidden" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="ChatIdDeleteHidden" runat="server" ClientIDMode="Static" />
    </ContentTemplate>
</asp:UpdatePanel>
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="MainUpdatePanel">
    <ProgressTemplate>
            <div class="proggressBar"></div>
    </ProgressTemplate>
</asp:UpdateProgress>
