/*Programmer : Nathalea Evans - 2101707
Project : MC Lab Test 1
Date : Oct 6, 2024*/

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace mc_class
{
    public partial class staffmembers : System.Web.UI.Page
    {
        DataAccessStaff dbAccess = new DataAccessStaff();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                StartUp();
            }
        }

        void StartUp()
        {
            // Populate Departments Droplist
            dept_list.DataSource = dbAccess.GetDepartments();
            dept_list.DataBind();

            // Function Calls
            EnableLists();
            ShowStaffInfo();
        }

        void EnableLists()
        {
            if (turn_off.Checked == false)
            {
                // Enable all dropdown lists
                dept_list.Enabled = true;
                staff_list.Enabled = true;
                country_list.Enabled = true;
            }
            else if (turn_off.Checked == true)
            {
                // Disable all dropdown  lists
                dept_list.Enabled = false;
                staff_list.Enabled = false;
                country_list.Enabled = false;
            }
        }

        void RefreshStaffNames()
        {
            // Populates Staff Droplist based on selected Department
            staff_list.DataSource = dbAccess.GetStaffNames(int.Parse(dept_list.SelectedValue));
            staff_list.DataBind();

            // Function Calls
            ShowStaffInfo() ;
        }

        void ShowStaffInfo()
        {
            contact_label.Text = address_label.Text = string.Empty;
            if (staff_list.Items.Count == 0) return;

            DataTable dt = dbAccess.GetStaffInfo(int.Parse(staff_list.SelectedValue));

            contact_label.Text = dt.Rows[0]["Contact No"].ToString();
            address_label.Text = dt.Rows[0]["Full Address"].ToString();

            // Function Calls
            ShowCountriesVisited();
        }

        void ShowCountriesVisited()
        {
            // Clear dropdown list
            country_list.Items.Clear();

            if(staff_list.Items.Count == 0) return;
            DataTable dt = dbAccess.GetCountriesVisited(int.Parse(staff_list.SelectedValue));

            // Populates Countries Droplist based on selected Staff Member
            country_list.DataSource = dt;
            country_list.DataBind();
        }

        protected void turn_off_CheckedChanged(object sender, EventArgs e)
        {
            EnableLists();
        }

        protected void dept_list_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshStaffNames();
        }

        protected void staff_list_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowStaffInfo();
        }
    }
}