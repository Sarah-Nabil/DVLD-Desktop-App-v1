using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Permissions
{
    public partial class frmAddUpdatePermissions : Form
    {
        public enum enMode {Add=0,Update=1}    
        enMode _Mode = enMode.Add;   
        private int _UserID = -1;
        private clsUser _user;
        private int _Permissions = 0;
        public frmAddUpdatePermissions()
        {
            InitializeComponent();
            _Mode =enMode.Add;
        }
        public frmAddUpdatePermissions(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            _Mode=enMode.Update;
        }

        private void rbYes_CheckedChanged(object sender, EventArgs e)
        {
            pnlPermissions.Enabled = true;
            chkDrivingLicenseServices.Checked = true;
            chkManageApplications.Checked = true;
            chkDetainLicenses.Checked = true;
            chkManageApplicationTypes.Checked = true;
            chkManageTestTypes.Checked = true;
            chkManagePeople.Checked = true;
            chkManageDrivers.Checked = true;
            chkManageUsers.Checked = true;
            chkAccountSettings.Checked = true;
            chkVehiclePlates.Checked = true;
            chkManageVehicles.Checked = true;
            chkManagePermissions.Checked = true;
            chkManageQuestions.Checked = true;
        }

        private void rbNo_CheckedChanged(object sender, EventArgs e)
        {
            pnlPermissions.Enabled = true;
            chkDrivingLicenseServices.Checked = false;
            chkManageApplications.Checked = false;
            chkDetainLicenses.Checked = false;
            chkManageApplicationTypes.Checked = false;
            chkManageTestTypes.Checked = false;
            chkManagePeople.Checked = false;
            chkManageDrivers.Checked = false;
            chkManageUsers.Checked = false;
            chkAccountSettings.Checked = false;
            chkVehiclePlates.Checked = false;
            chkManageVehicles.Checked = false;
            chkManagePermissions.Checked = false;
            chkManageQuestions.Checked = false;

        }


        private void btnNext_Click(object sender, EventArgs e)
        {

            if(ctrlUserCardWithFilter1.UserID!=-1)
            {
                tbPermission.Enabled = true;
                btnSave.Enabled = true;
                tcPermissions.SelectedTab = tcPermissions.TabPages["tbPermission"];

            }
            else
            {

                MessageBox.Show("Please Select a User", "Select a User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlUserCardWithFilter1.FilterFocus();

            }

            if(_Mode==enMode.Update)
            {

                tbPermission.Enabled = true;
                btnSave.Enabled = true;
                tcPermissions.SelectedTab = tcPermissions.TabPages["tbPermission"];
                return;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _user = clsUser.Find(ctrlUserCardWithFilter1.UserID);

            if (_user == null)
            {
                MessageBox.Show("Error: User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;


            }

            _Permissions = 0;

            if (rbYes.Checked)
            {
                _Permissions = (int)clsUser.enPermissions.eAll;
            }
            else
            {

                if (chkDrivingLicenseServices.Checked)
                {
                    _Permissions += (int)clsUser.enPermissions.pDrivingLicenseServices;
                }


                if (chkManageApplications.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManageApplications;

                if (chkDetainLicenses.Checked)
                    _Permissions += (int)clsUser.enPermissions.pDetainLicense;

                if (chkManageApplicationTypes.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManageApplicationTypes;

                if (chkManageTestTypes.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManageTestTypes;

                if (chkManagePeople.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManagePeople;

                if (chkManageDrivers.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManageDrivers;

                if (chkManageUsers.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManageUsers;

                if (chkAccountSettings.Checked)
                    _Permissions += (int)clsUser.enPermissions.pAccountSettings;

                if (chkVehiclePlates.Checked)
                    _Permissions += (int)clsUser.enPermissions.pVehiclePlates;


                if (chkManageVehicles.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManageVehicles;

                if (chkManagePermissions.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManagePermissions;

                if (chkManageQuestions.Checked)
                    _Permissions += (int)clsUser.enPermissions.pManageQuestions;

            }
            _user.Permissions = _Permissions;

                if (_user.Save())
                {
                    _Mode = enMode.Update;
                    lblTitle.Text = "Update Permissions";

                    this.Text = "Update Permissions";

                    MessageBox.Show("Permissions Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error: Failed to add permissions!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
          










        }

        private void frmAddUpdatePermissions_Load(object sender, EventArgs e)
        {
          
            ctrlUserCardWithFilter1.FilterEbabled = true;
        }
    }
}
