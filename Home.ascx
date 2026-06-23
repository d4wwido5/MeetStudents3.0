<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Home.ascx.cs" Inherits="MeetStudents3._0.Home" %>

<asp:UpdatePanel ID="MainUpdatePanel" runat="server">
    <ContentTemplate>
        <div class="welcome-section">
            <h3 class="welcome-title">Witaj w MeetsStudents!</h3>
            <p class="welcome-lead">Poznaj innych studentów, bierz udział w wydarzeniach, nawiąż nowe znajomości.</p>
        </div>
        <hr />

        <!-- Sekcja Popularnych Wydarzeń -->
        <div class="section-container">
            <div class="section-background">
                <h2 class="section-title">Popularne Wydarzenia</h2>
            </div>
        </div>
        <div class="scroll-container" id="popular-events">
            <asp:Repeater ID="PopularEventsRepeater" runat="server">
                <ItemTemplate>
                    <div class="event-tile middle-tile">
                        <% if (Session["UserID"] != null) { %>
                        <asp:HyperLink ID="EventLink" runat="server" CssClass="tile-link" NavigateUrl='<%# "~/Views/EventsCard.aspx?EventID=" + Eval("Event_ID") %>'>
                            <div>
                                <h3><%# Eval("Name") %></h3>
                                <p><strong>Uczestnicy:</strong> <%# Eval("ParticipantsCount") %></p>
                                <p><strong>Data:</strong> <%# Eval("Event_Date", "{0:yyyy-MM-dd}") %></p>
                            </div>
                        </asp:HyperLink>
                        <% } else { %>
                        <div>
                            <h3><%# Eval("Name") %></h3>
                            <p><strong>Uczestnicy:</strong> <%# Eval("ParticipantsCount") %></p>
                            <p><strong>Data:</strong> <%# Eval("Event_Date", "{0:yyyy-MM-dd}") %></p>
                        </div>
                        <% } %>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Sekcja Najnowszych Wydarzeń -->
        <div class="section-container">
            <div class="section-background">
                <h2 class="section-title">Najnowsze Wydarzenia</h2>
            </div>
        </div>
        <div class="scroll-container" id="latest-events">
            <asp:Repeater ID="LatestEventsRepeater" runat="server">
                <ItemTemplate>
                    <div class="event-tile middle-tile">
                        <% if (Session["UserID"] != null) { %>
                        <asp:HyperLink ID="EventLink" runat="server" CssClass="tile-link" NavigateUrl='<%# "~/Views/EventsCard.aspx?EventID=" + Eval("Event_ID") %>'>
                            <div>
                                <h3><%# Eval("Name") %></h3>
                                <p><strong>Data dodania:</strong> <%# Eval("Created_Date", "{0:yyyy-MM-dd}") %></p>
                            </div>
                        </asp:HyperLink>
                        <% } else { %>
                        <div>
                            <h3><%# Eval("Name") %></h3>
                            <p><strong>Data dodania:</strong> <%# Eval("Created_Date", "{0:yyyy-MM-dd}") %></p>
                        </div>
                        <% } %>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Sekcja Propozycji Dla Użytkownika (widoczna, jeśli użytkownik jest zalogowany) -->
        <% if (Session["UserID"] != null) { %>
        <div class="section-container">
            <div class="section-background">
                <h2 class="section-title">Propozycje dla Ciebie</h2>
            </div>
        </div>
        <div class="scroll-container" id="recommended-events">
            <asp:Repeater ID="RecommendedEventsRepeater" runat="server">
                <ItemTemplate>
                    <div class="event-tile middle-tile">
                        <asp:HyperLink ID="EventLink" runat="server" CssClass="tile-link" NavigateUrl='<%# "~/Views/EventsCard.aspx?EventID=" + Eval("Event_ID") %>'>
                            <div>
                                <h3><%# Eval("Name") %></h3>
                                <p><strong>Kategoria:</strong> <%# Eval("Type_Desc") %></p>
                                <p><strong>Data:</strong> <%# Eval("Event_Date", "{0:yyyy-MM-dd}") %></p>
                            </div>
                        </asp:HyperLink>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <% } %>
    </ContentTemplate>
</asp:UpdatePanel>
<asp:UpdateProgress ID="UpdateProgress" runat="server" AssociatedUpdatePanelID="MainUpdatePanel">
    <ProgressTemplate>
        <div class="proggressBar"></div>
    </ProgressTemplate>
</asp:UpdateProgress>

<style>
    .section-container {
    display: flex;
    justify-content: center; /* Wyśrodkowanie w poziomie */
    align-items: center; /* Wyśrodkowanie w pionie (opcjonalnie, jeśli potrzebne) */
    flex-direction: column; /* Układ w kolumnie */
    width: 100%; /* Ustawienie pełnej szerokości */
    text-align: center; /* Tekst wewnątrz kontenera jest wyśrodkowany */
    margin: 20px 0; /* Dodanie odstępu od góry i dołu */
}

/* Wyśrodkowanie tytułów sekcji */
.section-title {
    font-size: 28px;
    color: #333333;
    text-align: center; /* Wyśrodkowanie tekstu */
    text-shadow: 2px 2px 4px rgba(255, 255, 255, 0.8);
    -webkit-text-stroke: 1px #000000;
    width: fit-content; /* Dopasowanie szerokości do zawartości */
    margin: 0 auto; /* Wyśrodkowanie w poziomie */
}

/* Tło pod tytułami */
.section-background {
    background-color: wheat;
    padding: 10px 20px;
    border-radius: 5px;
    display: inline-block;
    margin: 0 auto; /* Wyśrodkowanie całej sekcji w poziomie */
    text-align: center;
}

    .welcome-title {
        font-size: 36px;
        color: #333333;
        text-shadow: 3px 3px 6px rgba(255, 255, 255, 0.8);
        -webkit-text-stroke: 1px #000000;
    }

    .welcome-lead {
        font-size: 20px;
        color: #333333;
        text-shadow: 2px 2px 4px rgba(255, 255, 255, 0.8);
        -webkit-text-stroke: 0.5px #000000;
    }

    .event-tile {
        background-color: rgba(255, 255, 255, 0.95);
        border: 2px solid #32a852;
        border-radius: 8px;
        box-shadow: 0 6px 12px rgba(0, 0, 0, 0.2);
        padding: 20px;
        text-align: center;
        min-width: 250px;
        margin: 10px;
        transition: transform 0.3s;
    }

    .middle-tile {
        transform: translateY(-10px);
    }

    .event-tile:hover {
        transform: scale(1.1) translateY(-10px);
    }

    .event-content {
        background-color: rgba(0, 0, 0, 0.75);
        color: #f1f1f1;
        padding: 15px;
        border-radius: 8px;
    }

    .event-title {
        -webkit-text-stroke: 1px #000000;
    }

    .scroll-container {
    display: flex;
    overflow-x: scroll;
    scroll-behavior: smooth;
    width: 800px;
    margin: 20px auto;
}

.scroll-container::-webkit-scrollbar {
    height: 16px; /* Zwiększono wysokość paska przewijania poziomego */
}

.scroll-container::-webkit-scrollbar-thumb {
    background: #32a852; /* Kolor uchwytu */
    border-radius: 8px; /* Zaokrąglone rogi uchwytu */
    border: 4px solid #f0f0f0; /* Tworzy odstęp między uchwytem a tłem */
}

.scroll-container::-webkit-scrollbar-track {
    background: #e0e0e0; /* Kolor tła paska przewijania */
    border-radius: 8px; /* Zaokrąglone rogi paska */

    .h3class {
    color: #333;
    font-weight:bold;
    font-size: 2em;
    margin-top: 20px;
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}
</style>


