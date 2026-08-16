using System;
using System.Xml.Linq;

namespace prac4
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string gender = "";

                if (rbMale.Checked)
                {
                    gender = "Male";
                }
                else if (rbFemale.Checked)
                {
                    gender = "Female";
                }

                if (!chkTerms.Checked)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "Please agree to the Terms and Conditions.";
                    return;
                }

                lblMessage.ForeColor = System.Drawing.Color.Green;

                lblMessage.Text = "Registration Successful!<br/>" +
                                  "Name: " + txtName.Text + "<br/>" +
                                  "Email: " + txtEmail.Text + "<br/>" +
                                  "Phone: " + txtPhone.Text + "<br/>" +
                                  "Gender: " + gender + "<br/>" +
                                  "Event: " + ddlEvent.SelectedValue;
            }
        }
    }
}