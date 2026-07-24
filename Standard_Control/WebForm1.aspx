<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Standard_Control.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label>
        :&nbsp;&nbsp;
        <asp:TextBox ID="NameText" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="NameText" ErrorMessage="Name is required" ForeColor="Red"></asp:RequiredFieldValidator>
        <br />
        <br />
        <asp:Label ID="Label2" runat="server" Text="Password"></asp:Label>
        :&nbsp;&nbsp;
        <asp:TextBox ID="PasswordText" runat="server" OnTextChanged="TextBox2_TextChanged"></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="PasswordText" ErrorMessage="Password*" ForeColor="Red"></asp:RequiredFieldValidator>
        <br />
        <br />
        <asp:Label ID="Label3" runat="server" Text="conform password"></asp:Label>
        :&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="CPtxt" runat="server"></asp:TextBox>
        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="PasswordText" ControlToValidate="CPtxt" ErrorMessage="incorrect password" ForeColor="Red"></asp:CompareValidator>
        <br />
        <br />
        <asp:Label ID="Label4" runat="server" Text="Age"></asp:Label>
        :&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="Agetxt" runat="server"></asp:TextBox>
        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="Agetxt" ErrorMessage="age not valid" ForeColor="Red" MaximumValue="45" MinimumValue="18"></asp:RangeValidator>
        <br />
        <br />
        <asp:Label ID="Label5" runat="server" Text="Email"></asp:Label>
        :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="emailtxt" runat="server"></asp:TextBox>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="emailtxt" ErrorMessage="email invalid" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
        <br />
        <br />
        <asp:Label ID="conackNo" runat="server" Text="Contact No"></asp:Label>
        :&nbsp;&nbsp;
        <asp:TextBox ID="phoneTxt" runat="server"></asp:TextBox>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="phoneTxt" ErrorMessage="invalid" ForeColor="Red" ValidationExpression="d{10}"></asp:RegularExpressionValidator>
        <br />
        <p>
            <asp:Button ID="Button1" runat="server" Text="register" />
        </p>
    </form>
    <p>
        &nbsp;</p>
</body>
</html>
