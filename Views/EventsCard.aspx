<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EventsCard.aspx.cs" Inherits="MeetStudents3._0.Views.EventsCard" %>
<%@ Register src="../UserViews/ShowEventsCard.ascx" tagname="ShowEventsCard" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowEventsCard ID="ShowEventsCard1" runat="server" />
</asp:Content>
