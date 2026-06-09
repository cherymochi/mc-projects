<!-- 
Programmer : Nathalea Evans - 2101707
Project : MC_Lab1 : Prison Enrollment Form
Date : Sept 7, 2024
-->

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="prison.aspx.cs" Inherits="mc_class.prison" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Prison</title>

    <!-- Includes -->
    <link href="../CSS/styles.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
</head>

<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="heading" runat="server" Text="PRISON ENROLLMENT"></asp:Label>
            <br/><br/>

            <asp:Label ID="lname" runat="server" Text="Last Name"></asp:Label>
            <asp:TextBox ID="lname_box" runat="server"></asp:TextBox>
            <br/><br/>

            <asp:Label ID="fname" runat="server" Text="First Name"></asp:Label>
            <asp:TextBox ID="fname_box" runat="server"></asp:TextBox>
            <br/><br/>

            <asp:CheckBox ID="check_male" text="Male" AutoPostBack="true" runat="server" OnCheckedChanged="check_male_CheckedChanged" />
            <br/><br/>

            <asp:Label ID="prison_label" runat="server" Text="Prison"></asp:Label>
            <asp:DropDownList ID="prison_list" runat="server"></asp:DropDownList>

        </div>
    </form>
</body>
</html>
