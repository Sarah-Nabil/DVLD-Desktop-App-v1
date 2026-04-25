using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.Find(txtUserName.Text, txtPassword.Text);
            if(User != null)
            {
                if(chkRememberMe.Checked )
                {
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text, txtPassword.Text);  
                }
                else
                {
                    clsGlobal.RememberUsernameAndPassword("", "");
                }

                if(!User.IsActive)
                {
                    txtUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                }
                clsGlobal.CurrentUser = User;   
                //FrmMain frm=new FrmMain(this);
                //frm.ShowDialog();

                FrmMain frm = new FrmMain(this);
                this.Hide();
                frm.ShowDialog();
                //this.Close(); // يقفل البرنامج لما main يتقفل


            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string UserName = "", Password = "";

            if(clsGlobal.GetStoredCredential(ref UserName,ref  Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;

                chkRememberMe.Checked = true;

            }
            else
            {
                chkRememberMe.Checked = false;   
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
          this.Close();
          //  Application.Exit();
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "This Feild Is Required!");
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "This Feild Is Required!");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
