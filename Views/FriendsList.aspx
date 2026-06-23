<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FriendsList.aspx.cs" Inherits="MeetStudents3._0.Views.FriendsList" %>
<%@ Register src="../UserViews/ShowFriendsList.ascx" tagname="ShowFriendsList" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowFriendsList ID="ShowFriendsList1" runat="server" />
</asp:Content>
