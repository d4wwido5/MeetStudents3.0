<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyProfile.aspx.cs" Inherits="MeetStudents3._0.Views.MyProfile" %>
<%@ Register src="../UserViews/ShowMyProfile.ascx" tagname="ShowMyProfile" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ShowMyProfile ID="ShowMyProfile1" runat="server" />
</asp:Content>
