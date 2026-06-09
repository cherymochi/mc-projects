using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace mc_class
{
    public partial class prison : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            refreshPrisonNames();

        }

        protected void check_male_CheckedChanged(object sender, EventArgs e)
        {
            refreshPrisonNames();
        }

        void refreshPrisonNames()
        {
            prison_list.Items.Clear();

            if (check_male.Checked)
            {
                prison_list.Items.Add("Barnett Street");
                prison_list.Items.Add("Cow's Pen");
                prison_list.Items.Add("Hamilton Pot");
                prison_list.Items.Add("Sandy Bay");
            }
            else
            {
                prison_list.Items.Add("Crow Path");
                prison_list.Items.Add("McCook's Pen");
                prison_list.Items.Add("Christiana");
            }
        }
    }
}