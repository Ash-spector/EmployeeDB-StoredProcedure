<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Emp_SP.aspx.cs" Inherits="Employee_SP.Emp_SP" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <p>
            Emp No :&nbsp;
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        </p>
        <p>
            Name :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        </p>
        <p>
            Address :&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        </p>
        <p>
            Salary :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
        </p>
        <p>
            Phoneno.&nbsp;&nbsp;
            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
        </p>
        <p>
            &nbsp;</p>
        <p>
            <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" OnClick="Button2_Click" Text="Save" />
&nbsp;
            <asp:Button ID="Button3" runat="server" Font-Bold="True" Font-Size="Medium" Text="Update" />
&nbsp;
            <asp:Button ID="Button4" runat="server" Font-Bold="True" Font-Size="Medium" Text="Delete" />
&nbsp;&nbsp;
            <asp:Button ID="Button5" runat="server" Font-Bold="True" Font-Size="Medium" Text="Display " />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        </p>
    </form>
</body>
</html>
