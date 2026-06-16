<%@ Page Title="" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="ShowDataFromDB.aspx.cs" Inherits="WebFormApp_Training.ShowDataFromDB" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <h3>Recently registered User:</h3>
        <div class="row">
            <div class="col-md-3">
                <label>Name:</label>
                <asp:Label runat="server" ID="lblName" CssClass="badge bg-secondary"></asp:Label>
            </div>
            <div class="col-md-3">
                <label>Email:</label>
                <asp:Label runat="server" ID="lblEmail" CssClass="badge bg-secondary"></asp:Label>
            </div>
            <div class="col-md-3">
                <label>Contact:</label>
                <asp:Label runat="server" ID="lblContact" CssClass="badge bg-secondary"></asp:Label>
            </div>
            <div class="col-md-3">
                <label>City:</label>
                <asp:Label runat="server" ID="lblCity" CssClass="badge bg-secondary"></asp:Label>
            </div>


        </div>
    </div>

</asp:Content>
