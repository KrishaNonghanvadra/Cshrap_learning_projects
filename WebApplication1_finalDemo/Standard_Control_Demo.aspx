<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Standard_Control_Demo.aspx.cs" Inherits="WebApplication1_finalDemo.Standard_Control_Demo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Calender Control Demo<br />
            <br />
            <asp:Calendar ID="Calendar1" runat="server" BackColor="#FFFFCC" BorderColor="#FFCC66" BorderWidth="1px" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="#663399" Height="227px" OnSelectionChanged="Calendar1_SelectionChanged" ShowGridLines="True" Width="303px">
                <DayHeaderStyle BackColor="#FFCC66" Font-Bold="True" Height="1px" />
                <NextPrevStyle Font-Size="9pt" ForeColor="#FFFFCC" />
                <OtherMonthDayStyle ForeColor="#CC9966" />
                <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                <SelectorStyle BackColor="#FFCC66" />
                <TitleStyle BackColor="#990000" Font-Bold="True" Font-Size="9pt" ForeColor="#FFFFCC" />
                <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
            </asp:Calendar>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
            <br />
            <br />
            <br />
            Radio Button<br />
            <br />
            <br />
            <asp:RadioButton ID="Male_btn" runat="server" GroupName="Gender" Text="Male" />
            <br />
            <br />
            <asp:RadioButton ID="Female_btn" runat="server" GroupName="Gender" Text="Female" />
            <br />
            <br />
            <asp:Button ID="Submit_m_f_btn" runat="server" OnClick="Submit_m_f_btn_Click" Text="Submit" />
            <br />
            <br />
            <br />
            Check Box<br />
            <br />
            <asp:CheckBox ID="C_Lang" runat="server" Text="C Language" />
            <br />
            <br />
            <asp:CheckBox ID="C_Sharp" runat="server" Text="C# Language" />
            <br />
            <br />
            <asp:CheckBox ID="java_language" runat="server" Text="Java Language" />
            <br />
            <br />
            <asp:Button ID="submit_check_btn" runat="server" OnClick="submit_check_btn_Click" Text="Total Course Fees" />
            <br />
            <br />
            List Box<br />
            <br />
            <asp:ListBox ID="ListBox1" runat="server" OnSelectedIndexChanged="ListBox1_SelectedIndexChanged">
                <asp:ListItem>Rajkot</asp:ListItem>
                <asp:ListItem>Gandhinagar</asp:ListItem>
                <asp:ListItem>Surat</asp:ListItem>
                <asp:ListItem>Vadodra</asp:ListItem>
            </asp:ListBox>
            <br />
            <br />
            <br />
            <br />
            Adrotator Contol<br />
            <br />
            <asp:AdRotator ID="AdRotator1" runat="server" Height="200px" OnAdCreated="AdRotator1_AdCreated" Width="300px" />
            <br />
            <br />
            <br />
            Validation COntrol</div>
    </form>
</body>
</html>
