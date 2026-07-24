using System;

namespace WebApplication1_finalDemo
{
    public partial class Standard_Control_Demo : System.Web.UI.Page
    {
        string gender;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label1.Text = "Selected Date is : " + Calendar1.SelectedDate.ToString("dd-MM-yyyy") + Calendar1.SelectedDate.DayOfWeek.ToString();
            //Label only allow string value
        }

        protected void Submit_m_f_btn_Click(object sender, EventArgs e)
        {
            //if (Male_btn.Checked)
            //{
            //    Label1.Text = "Male";
            //}
            //else if (Female_btn.Checked)
            //{
            //    Label1.Text = "Female";
            //}
            //else
            //{
            //    Label1.Text = "Please select Gender";
            //}
        }

        protected void submit_check_btn_Click(object sender, EventArgs e)
        {
            int total = 0;

            if (C_Lang.Checked)
            {
                total += 1000;
            }
            if (C_Sharp.Checked)
            {
                total += 2000;
            }
            if (java_language.Checked)
            {
                total += 3000;
            }

            Label1.Text = "Total Price of Courses is : " + total;
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Label1.Text = "Your City : " + ListBox1.SelectedItem.ToString();
        }

        protected void AdRotator1_AdCreated(object sender, System.Web.UI.WebControls.AdCreatedEventArgs e)
        {

        }
    }
}