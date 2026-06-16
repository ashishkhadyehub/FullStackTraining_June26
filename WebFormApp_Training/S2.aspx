<%@ Page Title="" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="S2.aspx.cs" Inherits="WebFormApp_Training.S2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div style="margin:30px">
    <h3>Session Example : Accessing session data</h3>
            <asp:Label runat="server" ID="lblName"></asp:Label>
<asp:TextBox runat="server" ID="txtName"></asp:TextBox>
<asp:TextBox runat="server" ID="txtContact"></asp:TextBox>
        
        </div>
</asp:Content>
