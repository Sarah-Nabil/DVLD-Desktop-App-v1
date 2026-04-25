using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Users
{
    public partial class frmAddUpdateUser : Form
    {
       public enum enMode { Add=0,Update=1};
        public enMode Mode = enMode.Add;

        private int _UserID = -1;
        private clsUser _User;


        public frmAddUpdateUser()
        {
            InitializeComponent();
            Mode = enMode.Add;
        }
        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            Mode = enMode.Update;
        }
        private void _ResetDefaultValues()
        {
            if(Mode==enMode.Add)
            {

                lblTitle.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUser();
                tbLoginInfo.Enabled = false;
                ctrlPersonCardWithFilter1.FilterFocus();

            }
            else
            {
                lblTitle.Text = "Update User";
                this.Text = "Update User";
                tbLoginInfo.Enabled = true;
                btnSave.Enabled = true;    

            }



            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            chkIsActive.Checked = true;




        }
        private void _LoadData()
        {
            _User = clsUser.Find(_UserID);

            ctrlPersonCardWithFilter1.FilterEnabled = false;

            if( _User == null )
            {
                MessageBox.Show("No User with ID = " +_UserID, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;


            }

            lblUserID.Text = _User.UserID.ToString();    
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;   
            txtConfirmPassword.Text=_User.Password;  
            chkIsActive.Checked=_User.IsActive; 
            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if (Mode == enMode.Update)
            {
                _LoadData();
            }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if(Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tbLoginInfo.Enabled = true;
                tcUserInfo.SelectedTab = tcUserInfo.TabPages["tbLoginInfo"];
                return;

            }

            if(ctrlPersonCardWithFilter1.PersonID!=-1)
            {
                if(clsUser.IsUserExistByPersonID(ctrlPersonCardWithFilter1.PersonID))
                {

                    MessageBox.Show("Selected Person already has a user, choose another one.", "Select another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ctrlPersonCardWithFilter1.FilterFocus();


                }
                else
                {

                    btnSave.Enabled = true;
                    tbLoginInfo.Enabled=true;
                    tcUserInfo.SelectedTab = tcUserInfo.TabPages["tbLoginInfo"];

                }


            }
            else
            {

                MessageBox.Show("Please Select a Person ", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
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
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _User.PersonID = ctrlPersonCardWithFilter1.PersonID;    
            _User.UserName=txtUserName.Text;    
            _User.Password=txtConfirmPassword.Text;
            _User.IsActive=chkIsActive.Checked;
            if (_User.Save())
            {
                lblUserID.Text = _User.UserID.ToString();

                lblTitle.Text = "Update User";
                this.Text = "Update User";
                Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Username cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }


            if (Mode == enMode.Add)
            {
                if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                {
                     e.Cancel = true;
                     errorProvider1.SetError(txtUserName, "Username Is Used By Another User !");

                }
                else
                {
                   
                    errorProvider1.SetError(txtUserName, null);

                }


            }
            else
            {
                if(txtUserName.Text!=_User.UserName)
                {
                    if(clsUser.IsUserExist(txtUserName.Text))
                    {
                        e.Cancel= true;
                        errorProvider1.SetError(txtUserName, "Username Is Used By Another User !");
                        return;
                    }
                    else
                    {
                        errorProvider1.SetError(txtUserName, null);
                    }
                
                }
              
            }

        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Password Canno't be blank !");

            }
            else
            {
              
                errorProvider1.SetError(txtPassword, null);
            }

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(txtConfirmPassword.Text!=txtPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Password Confirmation does not match Password!");

            }
            else
            {
              
                errorProvider1.SetError(txtConfirmPassword, null);
            }
        }

        private void frmAddUpdateUser_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }

        private void tbLoginInfo_Click(object sender, EventArgs e)
        {
            txtUserName.Focus();
        }
    }
}
