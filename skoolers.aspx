<!--

Programmer : Nathalea Evans - 2101707
Project : MC Lab Test 2
Date : Nov 3, 2024

-->

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="skoolers.aspx.cs" Inherits="mc_class.skoolers" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>High School</title>

    <!-- Includes -->
    <link href="~/CSS/styles.css" rel="stylesheet" type="text/css" media="all" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>

</head>
<body>
    <form id="schoolForm" runat="server">
        <div class="heading">
            <h2>Module Info</h2>
        </div>

        <div class="container">

            <div id="loginDiv" runat="server" class="content">

                <h3>Login</h3>
                <br /><br />


                <asp:Label ID="user" runat="server" Text="Username : "></asp:Label>
                <asp:TextBox ID="user_box" runat="server"></asp:TextBox>
                <br />
                <asp:Label CssClass="error" ID="user_error" runat="server" Text="User Error"></asp:Label>
                <br /><br />

                <asp:Label ID="pass" runat="server" Text="Password : "></asp:Label>
                <asp:TextBox ID="pass_box" runat="server"></asp:TextBox>
                <br />
                <asp:Label CssClass="error" ID="pass_error" runat="server" Text="Password Error"></asp:Label>
                <br /><br />

                <asp:Label CssClass="error" ID="error_text" runat="server" Text="Login Error"></asp:Label>
                <br /><br />
                <asp:Button ID="login_b" runat="server" Text="Login" OnClick="login_b_Click" />
            </div>

            <div id="main" runat="server" class="content">

                <h3>Main Menu</h3>
                <br /><br />

                <asp:Button ID="hs_main" CssClass="button" runat="server" Text="High School Maintenance" OnClick="hs_main_Click" />
                <br />
                
                <asp:Button ID="hs_view" CssClass="button" runat="server" Text="View School" OnClick="hs_view_Click" />
                <br />
                
                <asp:Button ID="logoff" CssClass="button" runat="server" Text="Logoff" OnClick="logoff_Click" />
                <br />
            </div>

            <div id="maint" runat="server" class="content">

                <h3>High School Maintenance</h3>
                <br /><br />

                <asp:Button ID="add" CssClass="button" runat="server" Text="Add School" />
                <br />
    
                <asp:Button ID="edit" CssClass="button" runat="server" Text="Update School" />
                <br />
    
                <asp:Button ID="remove" CssClass="button" runat="server" Text="Remove School" />
                <br />

                <asp:Button ID="back" CssClass="button" runat="server" Text="Back" OnClick="back_Click" />
                <br />
            </div>

            <div id="viewDiv" runat="server" class="content">

                <h3>View School</h3>
                <br /><br />

                <asp:Label runat="server" Text="School : "></asp:Label>
                <asp:DropDownList ID="school_list" runat="server" Height="16px" Width="129px" AutoPostBack="True" OnSelectedIndexChanged="school_list_SelectedIndexChanged"></asp:DropDownList>
                <br /><br />

                <asp:Label runat="server" Text="Head Student : "></asp:Label>

                <asp:TextBox ID="head_box" runat="server"></asp:TextBox>
                <br /><br />

                <asp:Button ID="back1" CssClass="button" runat="server" Text="Back" OnClick="back_Click" />
                <br />
            </div>

            <br />
            <hr />

            <footer class="footer">
                <small>
                    MC Lab 2
                    <br />
                    Nathalea Evans, 2101707
                </small>
            </footer>
        </div>
    </form>
</body>
</html>
