<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EventsList.aspx.cs" Inherits="MeetStudents3._0.Views.EventsList" %>
<%@ Register src="../UserViews/ShowEventsList.ascx" tagname="ShowEventsList" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowEventsList ID="ShowEventsList1" runat="server" />
</asp:Content>
