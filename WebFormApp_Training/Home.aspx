<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="WebFormApp_Training.Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Web Form</title>
      <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet">
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js"></script>

     <%--sweetalert referneces--%>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.0/sweetalert.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/1.1.0/sweetalert.min.css" rel="stylesheet" type="text/css" />

</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-3">
  <h2>Register Now</h2>
  
    <div class="mb-3 mt-3">
      <label>Name:</label>
        <asp:TextBox runat="server" CssClass="form-control" ID="txtName"></asp:TextBox>
     
    </div>
    <div class="mb-3 mt-3">
      <label>Email:</label>
        <asp:TextBox TextMode="Email" runat="server" CssClass="form-control" ID="txtEmail"></asp:TextBox>
     
    </div>
   
    <div class="mb-3 mt-3">
      <label>Contact:</label>
        <asp:TextBox runat="server" CssClass="form-control" ID="txtContact"></asp:TextBox>
     
    </div>
   
    <div class="mb-3 mt-3">
      <label>Select City:</label>
       <asp:DropDownList runat="server" ID="ddlCity" CssClass="form-control">
           <asp:ListItem Value="Select">Select City</asp:ListItem>
           <asp:ListItem>Kolhapur</asp:ListItem>
           <asp:ListItem>Pune</asp:ListItem>
           <asp:ListItem>Nagpur</asp:ListItem>
       </asp:DropDownList>
     
    </div>
   <asp:Button OnClientClick="return valid()" runat="server" OnClick="btnSubmit_Click" ID="btnSubmit" Text="Register" CssClass="btn btn-primary" />
   

</div>

        <script>
            function valid() {
var name = document.getElementById('<%= this.txtName.ClientID %>').value;
var email = document.getElementById('<%= this.txtEmail.ClientID %>').value;
var phone = document.getElementById('<%= this.txtContact.ClientID %>').value;
var city = document.getElementById('<%= this.ddlCity.ClientID %>').value;

var mobilecon = /^\d{10}$/;
var emailcon = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([com\co\.\in])+$/;

                if (name == "" || email == "" || phone == "" || city == "Select") {
    swal("Please fill all details to proceed..!","","warning");
    return false;
}
if (phone != '') {
    if (!phone.match(mobilecon)) {
        swal("Please Enter Valid Contact Number","","error");
        return false;

    }
}
if (email != '') {
    if (!email.match(emailcon)) {
        swal("Please Enter Valid Email-Id", "", "info");
        return false;
    }
}
                        
        return true;
}
        </script>
  </form>
</body>
</html>
