<!--Programmer : Nathalea Evans - 2101707
Project : MC Lab Test 1
Date : Oct 6, 2024-->

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="staffmembers.aspx.cs" Inherits="mc_class.staffmembers" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Staff Members</title>

    <!-- Includes -->
    <link href="~/CSS/styles.css" rel="stylesheet" type="text/css" media="all" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
</head>
<body>

    <form id="staff_form" runat="server">
    
    <div class="heading">
        <h2>Staff Members</h2>
    </div>

        <div class="container">
            <asp:CheckBox ID="turn_off" runat="server" Text="Turn Off" OnCheckedChanged="turn_off_CheckedChanged" AutoPostBack="true" />
            <br /><br />

            <asp:Label ID="department" runat="server" Text="Department"></asp:Label>
            <br />
            <asp:DropDownList ID="dept_list" runat="server" DataTextField="Department Name" DataValueField="Department Num" AutoPostBack="true" OnSelectedIndexChanged="dept_list_SelectedIndexChanged" Width="170px" ></asp:DropDownList>
            <br /><br />

            <asp:Label ID="staff" runat="server" Text="Staff Member"></asp:Label>
            <br />
            <asp:DropDownList ID="staff_list" runat="server" AutoPostBack="true" OnSelectedIndexChanged="staff_list_SelectedIndexChanged" Width="170px" DataTextField="Staff_Name" DataValueField="Member Num" ></asp:DropDownList>
            <br /><br />

            <asp:Label ID="contact" runat="server" Text="Contact No for Staff Member"></asp:Label>
            <br />
            <asp:Label ID="contact_label" runat="server" Text="Label" ForeColor="crimson"></asp:Label>
            <br /><br />

            <asp:Label ID="address" runat="server" Text="Full Address for Staff Member"></asp:Label>
            <br />
            <asp:Label ID="address_label" runat="server" Text="Label" ForeColor="crimson"></asp:Label>
            <br /><br />

            <asp:Label ID="countries" runat="server" Text="Countries travelled to in the past by staff member"></asp:Label>
            <br />
            <asp:DropDownList ID="country_list" runat="server" Width="170px " AutoPostBack="True" DataTextField="Country Name"></asp:DropDownList>
            <br /><br />

            <hr />

            <footer class="footer">
                <small>
                    MC Lab Test 1
                    <br /><br />
                    Nathalea Evans, 2101707
                </small>
            </footer>

        </div>
    </form>
</body>
</html>
