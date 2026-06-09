using System;
using System.Web;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;


namespace mc_class
{
    public partial class modules : System.Web.UI.Page
    {
        DataAccessModules dbAccess = new DataAccessModules();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                StartUp();
            }
        }

        // Misc Functions

        void DivsOff()
        {
            mainDiv.Visible = studMaintDiv.Visible = modMaintDiv.Visible = modInfoDiv.Visible = false;
        }

        void StartUp()
        {
            DropDownList_students.DataSource = dbAccess.GetAllStudents();
            DropDownList_students.DataBind();

            DivsOff();
            mainDiv.Visible = true;
            RefreshModules();
        }

        string Empty()
        {
            return  string.Empty;
        }

        void ClearMessages()
        {
            studMaintFeed.Text = Empty();
        }

        void BackToMain()
        {
            DivsOff();
            mainDiv.Visible = true;
        }

        // Refresh Functions

        void RefreshModules()
        {
            DropDownList_modules.DataSource = dbAccess.GetModules(int.Parse(DropDownList_students.SelectedValue));
            DropDownList_modules.DataBind();
            ShowModuleInfo();
            ShowStudentName();
            
        }

        void RefreshStudMaint()
        {
            FormsOff();
            studMaintList.DataSource = dbAccess.GetAllStudents();
            studMaintList.DataBind();
            ShowStudent();
        }

        // Show Functions

        void ShowModuleInfo()
        {
            Label_faculty_college_owner.Text = Label_lecturer.Text = Label_lecturer_email.Text = string.Empty;

            if(DropDownList_modules.Items.Count == 0) return;

            DataTable db = dbAccess.GetModule(int.Parse(DropDownList_modules.SelectedValue));

            Label_lecturer.Text = db.Rows[0]["lecturer"].ToString();
            Label_lecturer_email.Text = db.Rows[0]["email"].ToString();
            Label_faculty_college_owner.Text = db.Rows[0]["fc name"].ToString();

        }

        void ShowStudentName()
        {
            Label_student.Text = string.Empty;

            if (DropDownList_students.Items.Count == 0) return;

            DataTable db = dbAccess.GetOneStudent(int.Parse(DropDownList_students.SelectedValue));

            Label_student.Text = db.Rows[0]["student"].ToString();
        }

        void ShowModulesDoing()
        {
            DropDownList_students_doing_module.DataSource = dbAccess.GetDoing(int.Parse(DropDownList_modules.SelectedValue));
            DropDownList_students_doing_module.DataBind();
        }

        void ShowStudent()
        {
            DataTable db = dbAccess.GetStudent(int.Parse(studMaintList.SelectedValue));

            studMaintF.Text = db.Rows[0]["first name"].ToString();
            studMaintL.Text = db.Rows[0]["last name"].ToString();
        }

        // idk

        void FormsStudentsMaintOff()
        {
            studMaintF.Enabled = studMaintL.Enabled = studMaintAdd.Enabled = studMaintUp.Enabled = false;

            studMaintF.BackColor = studMaintL.BackColor = studMaintAdd.BackColor = studMaintUp.BackColor = System.Drawing.Color.LightGray;
        }

        void FormsOff()
        {
            FormsStudentsMaintOff();
        }


        // Droplist Functionality
        protected void DropDownList_students_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshModules();
            ShowStudentName();
            ShowModulesDoing();
        }

        protected void DropDownList_modules_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowModuleInfo();
            ShowModulesDoing();
        }

        protected void studMaintList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowStudent();
        }


        // Button Functionality
        protected void back_btn1_Click(object sender, EventArgs e)
        {
            BackToMain();
        }

        protected void mod_btn_Click(object sender, EventArgs e)
        {
            DivsOff();
            modInfoDiv.Visible = true;
        }

        protected void s_maint_btn_Click(object sender, EventArgs e)
        {
            DivsOff();
            studMaintDiv.Visible = true;
            ClearMessages();
            RefreshStudMaint();
        }

        protected void studMaintEdit_Click(object sender, EventArgs e)
        {

        }

        protected void back_btn2_Click(object sender, EventArgs e)
        {
            BackToMain();
        }

        
    }    

}