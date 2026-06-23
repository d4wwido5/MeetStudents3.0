<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Chat.aspx.cs" Inherits="MeetStudents3._0.Views.Chat" %>
<%@ Register src="../UserViews/ShowChat.ascx" tagname="ShowChat" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowChat ID="ShowChat1" runat="server" />
</asp:Content>
