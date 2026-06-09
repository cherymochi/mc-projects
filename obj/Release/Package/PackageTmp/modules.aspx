<!--

Programmer : Nathalea Evans - 2101707
Project : MC Lab 2
Date : Sept 28, 2024

-->

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="modules.aspx.cs" Inherits="mc_class.modules" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Modules</title>

    <!-- Includes -->
    <link href="~/CSS/styles.css" rel="stylesheet" type="text/css" media="all" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>

    <style type="text/css">
        .main_button {}
    </style>

</head>
<body>
    <form id="formModules" runat="server">

        <div class="heading">
            <h2>Module Info</h2>
        </div>

        <div class="container">

            <div class="content" id="mainDiv" runat="server">

                <br />
                <asp:Button CssClass="main_button" ID="s_maint_btn" runat="server" Text="Student Maintenance" OnClick="s_maint_btn_Click" Width="187px" />
                <br />

                <asp:Button CssClass="main_button" ID="m_maint_btn" runat="server" Text="Module Maintenance" Width="187px" />
                <br />

                <asp:Button CssClass="main_button" ID="mod_btn" runat="server" Text="Module Info" OnClick="mod_btn_Click" Width="187px" />
                <br />

                

            </div>

            <div class="content" id="studMaintDiv" runat="server">

                <br />
                <asp:Label runat="server" Text="Student : "></asp:Label>
                <asp:DropDownList CssClass="droplist" ID="studMaintList" runat="server" Height="20px" Width="120px" AutoPostBack="True" DataTextField="student" DataValueField="student num" OnSelectedIndexChanged="studMaintList_SelectedIndexChanged"></asp:DropDownList>
                <br /><br />
                <asp:Button CssClass="small_button" ID="studMaintEdit" runat="server" Text="Edit" OnClick="studMaintEdit_Click" Width="64px" />
                <br /><br />

                <asp:Label runat="server" Text="First Name : "></asp:Label>
                <asp:TextBox CssClass="textbox" ID="studMaintF" runat="server"></asp:TextBox>
                <br /><br />

                <asp:Label runat="server" Text="Last Name : "></asp:Label>
                <asp:TextBox CssClass="textbox" ID="studMaintL" runat="server"></asp:TextBox>
                <br /><br />

                <asp:Label ID="studMaintFeed" ForeColor="#1b264f" runat="server" Text="Label"></asp:Label>
                <br /><br />

                <asp:Button CssClass="small_button" ID="studMaintNew" runat="server" Text="New" />
                <asp:Button CssClass="small_button" ID="studMaintAdd" runat="server" Text="Add" />
                <asp:Button CssClass="small_button" ID="studMaintUp" runat="server" Text="Update" />
                <asp:Button CssClass="small_button" ID="back_btn2" runat="server" Text="Go Back" OnClick="back_btn2_Click" />
                <br /><br />

            </div>

            <div class="content" id="modMaintDiv" runat="server">

            </div>

            <div class="container" id="modInfoDiv" runat="server">
                <asp:Label runat="server" Text="Student : "></asp:Label>
                <asp:DropDownList CssClass="droplist" ID="DropDownList_students" AutoPostBack="true" runat="server" DataTextField="student" DataValueField="student num" OnSelectedIndexChanged="DropDownList_students_SelectedIndexChanged" Height="20px" Width="120px"></asp:DropDownList>
                <br /><br />

                <asp:Label runat="server" Text="Student Name: "></asp:Label>

                <asp:Label CssClass="text" ID="Label_student" ForeColor="#1b264f" runat="server" Text="Label"></asp:Label>
                <br /><br />

                <asp:Label runat="server" Text="Module : "></asp:Label>
                <asp:DropDownList CssClass="droplist"  ID="DropDownList_modules" DataTextField="module code" DataValueField="module num" runat="server" OnSelectedIndexChanged="DropDownList_modules_SelectedIndexChanged" AutoPostBack="True" Height="20px" Width="120px"></asp:DropDownList>
                <br /><br />

                <asp:Label runat="server" Text="Lecturer : "></asp:Label>

                <asp:Label ID="Label_lecturer" ForeColor="#1b264f" runat="server" Text="Label"></asp:Label>
                <br />

                <asp:Label ID="Label_lecturer_email" ForeColor="#1b264f" runat="server" Text="Label"></asp:Label>
                <br /><br />

                <asp:Label runat="server" Text="Faculty/College : "></asp:Label>

                <asp:Label ID="Label_faculty_college_owner" ForeColor="#1b264f" runat="server" Text="Label"></asp:Label>
                <br /><br />

                <asp:DropDownList CssClass="droplist"  ID="DropDownList_students_doing_module" DataTextField="student" runat="server" AutoPostBack="True" Height="20px" Width="120px"></asp:DropDownList>
                <br /><br />

                <asp:Button CssClass="button" ID="back_btn1" runat="server" Text="Go Back" OnClick="back_btn1_Click" />
                <br />

            </div>

            

            <hr />

            <footer class="footer">
                <small>
                    MC Lab 2/3
                    <br />
                    Nathalea Evans, 2101707
                </small>
            </footer>

        </div>
    </form>
</body>
</html>
