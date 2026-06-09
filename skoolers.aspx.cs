// Programmer : Nathalea Evans
// Project : MC Lab Test 2
// Date : Nov 3, 2024

using System;
using System.Web;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace mc_class
{
    public partial class skoolers : System.Web.UI.Page
    {
        DataAccessHighSchool dbAccess = new DataAccessHighSchool();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                StartUp();
            }
        }

        void StartUp()
        {
            ClearMessages();
            DivsOff();

            // Show Login Page
            loginDiv.Visible = true;
        }

        // Function to turn off all divs
        void DivsOff()
        {
            loginDiv.Visible = main.Visible = maint.Visible = viewDiv.Visible = false;
        }
        
        // Function to show schools in drop down list
        void RefreshSchools()
        {
            school_list.Items.Clear();

            school_list.DataSource = dbAccess.GetSchools();
            school_list.DataBind();

        }

        protected void login_b_Click(object sender, EventArgs e)
        {
            ClearMessages();

            DataTable db = dbAccess.VerifyLogin(user_box.Text, pass_box.Text);

            // Display error messages if fields are empty
            if (user_box.Text == Empty())
            {
                user_error.Text = "Please enter a User ID.";
                return;
            } // end if
            if (pass_box.Text == Empty())
            {
                pass_error.Text = "Please enter a Password.";
                return;
            } // end if

            // Verify Login
            else if (int.Parse(db.Rows[0]["c"].ToString()) == 0)
            {
                error_text.Text = "Incorrect username or password";
                return;
            }

            DivsOff();
            main.Visible = true;
            ClearMessages();

        } // ends function

        // Function to go to Maintenance Menu
        void MaintMen()
        {
            DivsOff();
            maint.Visible = true;
            ClearMessages();
        }

        protected void hs_main_Click(object sender, EventArgs e)
        {
            MaintMen();
        }

        // Functions to Clear Feedback Messages
        string Empty()
        {
            return string.Empty;
        }

        void ClearMessages()
        {
            user_error.Text = pass_error.Text = error_text.Text = Empty();
        }

        protected void back_Click(object sender, EventArgs e)
        {
            DivsOff();
            main.Visible = true;
            ClearMessages();
        }

        protected void logoff_Click(object sender, EventArgs e)
        {
            DivsOff();
            loginDiv.Visible = true;
            ClearMessages();

            user_box.Text = pass_box.Text = Empty();
        }

        void ShowHeadStudent()
        {
            head_box.Text = string.Empty;

            DataTable db = dbAccess.GetHeadStudent(int.Parse(school_list.SelectedValue));   

            head_box.Text = db.Rows[0]["student"].ToString();
        }

        protected void school_list_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void hs_view_Click(object sender, EventArgs e)
        {
            DivsOff();
            viewDiv.Visible = true;
            ClearMessages();

            ShowHeadStudent();

            head_box.Enabled = false;
            head_box.BackColor = System.Drawing.Color.LightGray;
        }
    }
}