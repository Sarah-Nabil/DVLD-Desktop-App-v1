using DVLD_Business;
using DVLD_Project_V1.Users.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Users
{
    public partial class frmChangPassword : Form
    {
        private int _UserID;
        private clsUser _User;
        public frmChangPassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;   
        }
        private void _ResetDefaultValues()
        {
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
           txtCurrentPassword.Focus();  



        }
        private void frmChangPassword_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            _User = clsUser.Find(_UserID);
            if (_User == null)
            {

                MessageBox.Show("Could not Find User with id = " + _UserID,
                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();

                return;
            }
            ctrlUserCard1.LoadUserInfo(_UserID);
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "Cant be blank!");
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword,null);

            }

            if(_User.Password != txtCurrentPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "Current Password Is Wrong!");
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, null);
            }


        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "Cant be blank!");
            }
            else
            {
                errorProvider1.SetError(txtNewPassword, null);

            }

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(txtConfirmPassword.Text != txtNewPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Password Confimation is not matched the password !");

            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }

        }

      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {

                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _User.Password=txtConfirmPassword.Text; 
            if(_User.Save())
            {
                MessageBox.Show("Password Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ResetDefaultValues();
            }
            else
            {
                MessageBox.Show("Password Not Saved Successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            




        }







    }
}
