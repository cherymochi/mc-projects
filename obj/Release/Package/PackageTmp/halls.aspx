<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="halls.aspx.cs" Inherits="mc_class.halls" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Halls</title>

    <!-- Includes 
<link rel="stylesheet" type="text/css" href="../CSS/styles.css"/> -->
<meta name="viewport" content="width=device-width, initial-scale=1.0"/>
</head>
<body>
    <div class="container">
        <form id="form1" runat="server">
            <div>
                <asp:Label ID="heading" runat="server" Text="UTech Residential Hall Applications"></asp:Label>

                <br /><br /><br />

                <asp:CheckBox ID="std_box" runat="server" Text="Student" AutoPostBack="true" OnCheckedChanged="std_box_CheckedChanged" />
                <br /><br />

                <asp:CheckBox ID="ath_box" runat="server" Enabled="false" Text="Is an athlete" AutoPostBack="true" OnCheckedChanged="ath_box_CheckedChanged" />
                <br /><br />

                <asp:Label ID="hall_lbl" runat="server" Text="Hall"></asp:Label>
                <br />
                <asp:DropDownList ID="hall_list" Enabled="false" runat="server" Height="19px" Width="103px"></asp:DropDownList>
                <br />
                <br />

                <asp:Button ID="reset"  runat="server" Text="Reset" OnClick="resetClick" />
            </div>
        </form>
    </div>
</body>
</html>
