<!--

Programmer : Nathalea Evans - 2101707
Project : MC Lab Test 3
Date : Dec 1, 2024

-->

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="inmates.aspx.cs" Inherits="mc_class.inmates" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Spanish Town Prison Oval</title>

    <!-- Includes -->
<link href="~/CSS/styles.css" rel="stylesheet" type="text/css" media="all" />
<meta name="viewport" content="width=device-width, initial-scale=1.0"/>

</head>
<body>
    <form id="form1" runat="server">
        <div class="heading">
            <h2>Spanish Town Prison Oval</h2>
        </div>

        <div class="container">
            <div class="content" id="main_div" runat="server">

                <h3>Main Menu</h3>
                <br /><br />

                <asp:Button ID="block_btn" CssClass="button" runat="server" Text="Block Info" OnClick="block_btn_Click" />
                <br />

                <asp:Button ID="transfer_btn" CssClass="button" runat="server" Text="Transfer Inmate" OnClick="transfer_btn_Click" />
                <br />

                <asp:Button ID="add_btn" CssClass="button" runat="server" Text="Add Inmate" OnClick="add_btn_Click" />
                <br />

            </div> <!-- end main_div -->

            <div class="content" id="block_div" runat="server">

                <h3 id="block_head" runat="server">Block Information</h3>
                <br />
 
                <asp:GridView ID="block_grid" runat="server" BorderStyle="None" AutoGenerateColumns="false" Width="431px">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="block_sel" CssClass="small_button" runat="server" Text="Select" OnClick="block_sel_Click" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Block Num" />
                        <asp:BoundField DataField="Block Name" HeaderText="Block Name" />
                        <asp:BoundField DataField="Year Opened" HeaderText="Year Opened" />
                        <asp:BoundField DataField="Gender" HeaderText="Gender" />
                    </Columns>
                </asp:GridView>

                <br /><br />

                <h3 id="in_head" runat="server">Inmates in Block</h3>
                <br />
                
                <asp:GridView ID="inmates_grid" BorderStyle="None" AutoGenerateColumns="false" Visible="false" runat="server" Width="438px">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="inmate_sel" CssClass="small_button" runat="server" Text="Select" OnClick="inmate_sel_Click" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Inmate Num" />
                        <asp:BoundField DataField="Full_Name" HeaderText="Full Name" />
                        <asp:BoundField DataField="Year Incarcerated" HeaderText="Year Incarcerated" />
                        
                    </Columns>
                </asp:GridView>

                <br />

                <h3 id="deets_head" runat="server">Inmate Details</h3>
                <br />

                <asp:GridView ID="details_grid" BorderStyle="None" AutoGenerateColumns="false" Visible="false" runat="server" Width="704px">
                    <Columns>
                        <asp:BoundField DataField="Last Name" HeaderText="Last Name" />
                        <asp:BoundField DataField="First Name" HeaderText="First Name" />
                        <asp:BoundField DataField="Block Name" HeaderText="Block Name" />
                        <asp:BoundField DataField="Year Incarcerated" HeaderText="Year Incarcerated" />
                        <asp:BoundField DataField="Year Due for Release" HeaderText="Year Due for Release" />
                        <asp:BoundField DataField="Offence Name" HeaderText="Offence Name" />
                    </Columns>

                </asp:GridView>

                <br /><br />

                <asp:Button CssClass="small_button" ID="back_btn" runat="server" Text="Back" OnClick="back_btn_Click" />

            </div> <!-- end block_div -->

            <div class="content" id="transfer_div" runat="server">

                <h3>Transfer Inmate</h3>
                <br /><br />

                <asp:Label ID="feedback2" ForeColor="#1b264f" runat="server" Text="Label"></asp:Label>
                <br /><br />

                <asp:Label runat="server" Text="Inmates:"></asp:Label>
                <asp:DropDownList ID="all_in_list" DataTextField="Full_Name" DataValueField="Inmate Num" runat="server" AutoPostBack="True" Width="158px" OnSelectedIndexChanged="all_in_list_SelectedIndexChanged"></asp:DropDownList>
                <br /><br />

                <asp:Label runat="server" Text="Block:"></asp:Label>
                <asp:DropDownList ID="gen_block_list" DataTextField="Block Name" DataValueField="Block Num" runat="server" AutoPostBack="True" Width="158px"></asp:DropDownList>
                <br /><br />

                <asp:Button CssClass="small_button" ID="transfer_in_btn" runat="server" Text="Transfer" OnClick="transfer_in_btn_Click" />

                <br />

                <asp:Button CssClass="small_button" ID="back_btn3" runat="server" Text="Back" OnClick="back_btn_Click" />
                

            </div> <!-- end transfer_div -->

            <div class="content" id="add_div" runat="server">
                
                <h3>Add Inmate</h3>
                <br /><br />

                <asp:Label ID="feedback" ForeColor="#1b264f" runat="server" Text="Label"></asp:Label>
                <br /><br />

                <asp:Label ID="l_label" runat="server" Text="Last Name:"></asp:Label>
                <asp:TextBox ID="last_box" runat="server"></asp:TextBox>
                <br /><br />

                <asp:Label ID="f_label" runat="server" Text="First Name:"></asp:Label>
                <asp:TextBox ID="first_box" runat="server"></asp:TextBox>
                <br /><br />

                <asp:CheckBox ID="gender_m" Text=" Male " runat="server" OnCheckedChanged="gender_m_CheckedChanged" AutoPostBack="True" />
                <br /><br />

                <asp:Label ID="block_l" runat="server" Text="Block:"></asp:Label>
                <asp:DropDownList ID="block_list" runat="server" AutoPostBack="True" DataTextField="Block Name" DataValueField="Block Num" Width="158px"></asp:DropDownList>
                <br /><br />

                <asp:Label ID="yearin_l" runat="server" Text="Year Incarcerated:"></asp:Label>
                <asp:TextBox ID="year_in" runat="server" MaxLength="4"></asp:TextBox>
                <br /><br />

                <asp:Label ID="off_l" runat="server" Text="Offence:"></asp:Label>
                <asp:DropDownList ID="off_list" runat="server" AutoPostBack="True"  DataTextField="Offence Name" DataValueField="Offence Num" Width="158px"></asp:DropDownList>
                <br /><br />

                <asp:Label ID="yearout_l" runat="server" Text="Year Due for Release:"></asp:Label>
                <asp:TextBox ID="year_out" runat="server" MaxLength="4"></asp:TextBox>
                <br /><br />

                <asp:Button CssClass="small_button" ID="add_in_btn" runat="server" Text="Add" OnClick="add_in_btn_Click" />
                <br />
                <asp:Button CssClass="small_button" ID="back_btn2" runat="server" Text="Back" OnClick="back_btn_Click" />

            </div> <!-- end add_div -->


            <hr />

            <footer class="footer">
                <small>
                    MC Lab Test 3
                    <br />
                    Nathalea Evans, 2101707
                </small>
            </footer>
        </div> <!-- end container div -->
    </form>
</body>
</html>
