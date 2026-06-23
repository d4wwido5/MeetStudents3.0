<%@ Page Title="Regulamin" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Regulamin.aspx.cs" Inherits="MeetStudents3._0.Views.Regulamin" %>
<%@ Register src="../UserViews/ShowRegulamin.ascx" tagname="ShowRegulamin" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowRegulamin ID="ShowRegulamin1" runat="server" />
</asp:Content>
