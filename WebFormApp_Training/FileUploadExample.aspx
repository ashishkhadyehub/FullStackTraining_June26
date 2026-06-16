<%@ Page Title="" Language="C#" MasterPageFile="~/User.Master" AutoEventWireup="true" CodeBehind="FileUploadExample.aspx.cs" Inherits="WebFormApp_Training.FileUploadExample" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="row">
            <div class="col-md-6">
                <div class="form-group">
                    <label>Upload Photo</label>
                <asp:FileUpload runat="server" AllowMultiple="true" ID="fuPhoto" CssClass="form-control my-2" />
                </div>
                <asp:Button ID="btnUpload" OnClick="btnUpload_Click"  CssClass="btn btn-outline-success" runat="server" Text="Upload Images" />
            </div>
        </div>
    </div>
</asp:Content>
