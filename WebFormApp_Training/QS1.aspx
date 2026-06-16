<%@ Page Title="" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="QS1.aspx.cs" Inherits="WebFormApp_Training.QS1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div style="margin:30px">
    <h3>Querystring Example</h3>
<asp:TextBox runat="server" placeholder="Name" ID="txtName"></asp:TextBox>
<asp:TextBox runat="server" placeholder="Contact" ID="txtContact"></asp:TextBox>
        <asp:Button runat="server" OnClick="btnConfirm_Click" Text="Confirm Details" ID="btnConfirm"   />
        </div>
</asp:Content>
