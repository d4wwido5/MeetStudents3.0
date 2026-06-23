<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserSettings.aspx.cs" Inherits="MeetStudents3._0.Views.UserSettings" %>
<%@ Register src="../UserViews/ShowUserSettings.ascx" tagname="ShowUserSettings" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowUserSettings ID="ShowUserSettings1" runat="server" />
</asp:Content>
