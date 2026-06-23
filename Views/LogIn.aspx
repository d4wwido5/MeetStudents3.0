<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"CodeBehind="LogIn.aspx.cs" Inherits="MeetStudents3._0.Views.LogIn" %>
<%@ Register src="../UserViews/ShowLogIn.ascx" tagname="ShowLogIn" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowLogIn ID="ShowLogIn1" runat="server" />
</asp:Content>
