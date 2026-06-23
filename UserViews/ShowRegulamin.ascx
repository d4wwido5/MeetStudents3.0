<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ShowRegulamin.ascx.cs" Inherits="MeetStudents3._0.UserViews.ShowRegulamin" %>

<style>
    .regulamin-wrapper {
        display: flex;
        justify-content: center;
        align-items: center;
        min-height: 100vh;
        background-color: #f4f4f4;
        padding: 20px;
    }
    .regulamin-container {
        background-color: #ffffff;
        padding: 20px 40px;
        border-radius: 8px;
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        font-family: Arial, sans-serif;
        line-height: 1.6;
        max-width: 800px;
        width: 100%;
    }
    .regulamin-container h1 {
        text-align: center;
        margin-bottom: 20px;
    }
    .regulamin-container h2 {
        margin-top: 20px;
    }
    .regulamin-container p {
        margin-bottom: 10px;
    }
    .regulamin-container ul {
        margin-left: 20px;
        list-style-type: disc;
    }
</style>

<asp:UpdatePanel ID="MainUpdatePanel" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
<div class="regulamin-wrapper">
        <div class="regulamin-container">
            <h1>Regulamin aplikacji "MeetsStudents"</h1>

    <h2>1. Postanowienia ogólne</h2>
    <p>1. Niniejszy regulamin określa zasady korzystania z aplikacji "MeetsStudents".</p>
    <p>2. Aplikacja jest własnością Dawid Kwaśnicki, z siedzibą w 47-303 Krapkowice ul.Waryńskiego 15a/11.</p>
    <p>3. Kontakt z administratorem aplikacji jest możliwy poprzez adres e-mail: dawidex@autograf.pl lub telefon: 662280163.</p>

    <h2>2. Zakres świadczonych usług</h2>
    <p>1. Aplikacja "MeetsStudents" umożliwia organizację i uczestnictwo w wydarzeniach oraz zarządzanie płatnościami związanymi ze składkami na wydarzenia.</p>
    <p>2. Składki wpłacane przez uczestników trafiają na konto aplikacji i są przekazywane organizatorowi wydarzenia maksymalnie do końca następnego dnia roboczego.</p>
    <p>3. Aplikacja nie prowadzi sprzedaży produktów ani usług.</p>

    <h2>3. Płatności</h2>
    <p>1. Transakcje finansowe realizowane są za pośrednictwem bramki płatniczej HotPay.</p>
    <p>2. Dostępne formy płatności obejmują:</p>
    <ul>
        <li>e-przelewy,</li>
        <li>karty płatnicze,</li>
        <li>inne metody udostępniane przez HotPay.</li>
    </ul>
    <p>3. Wysokość składki określa organizator wydarzenia.</p>

    <h2>4. Realizacja płatności i przekazanie środków</h2>
    <p>1. Składki wpłacane przez uczestników są przechowywane na koncie aplikacji do momentu ich przekazania organizatorowi wydarzenia.</p>
    <p>2. Środki zostaną przekazane organizatorowi maksymalnie do końca następnego dnia roboczego od momentu zaksięgowania wpłaty.</p>
    <p>3. Organizator wydarzenia zobowiązuje się wykorzystywać otrzymane składki zgodnie z celem wydarzenia.</p>

    <h2>5. Reklamacje</h2>
    <p>1. Wszelkie reklamacje dotyczące płatności lub funkcjonowania aplikacji należy zgłaszać na adres e-mail: dawidex@autograf.pl.</p>
    <p>2. Reklamacje będą rozpatrywane w terminie do 14 dni roboczych od daty ich otrzymania.</p>
    <p>3. Administrator aplikacji nie ponosi odpowiedzialności za błędne dane wprowadzone przez użytkowników podczas realizacji płatności.</p>

    <h2>6. Ochrona danych osobowych</h2>
    <p>1. Administrator aplikacji przetwarza dane osobowe użytkowników zgodnie z obowiązującymi przepisami prawa oraz polityką prywatności dostępną na stronie aplikacji.</p>
    <p>2. Dane osobowe użytkowników są wykorzystywane wyłącznie w celu realizacji usług świadczonych przez aplikację "MeetsStudents".</p>

    <h2>7. Postanowienia końcowe</h2>
    <p>1. Administrator aplikacji zastrzega sobie prawo do wprowadzania zmian w niniejszym regulaminie. O wszelkich zmianach użytkownicy zostaną poinformowani z wyprzedzeniem co najmniej 14 dni.</p>
    <p>2. Korzystanie z aplikacji oznacza akceptację niniejszego regulaminu.</p>
    <p>3. W sprawach nieuregulowanych w regulaminie mają zastosowanie przepisy prawa polskiego.</p>
        </div>
</div>
    </ContentTemplate>
</asp:UpdatePanel>