using DVLD_Business;
using DVLD_Project_V1.Applications.Application_Type;
using DVLD_Project_V1.Applications.International_License;
using DVLD_Project_V1.Applications.Local_Driving_License;
using DVLD_Project_V1.Applications.Release_Detained_License;
using DVLD_Project_V1.Applications.Renew_License;
using DVLD_Project_V1.Applications.ReplaceLostOrDamagedLicense;
using DVLD_Project_V1.Car_Plates;
using DVLD_Project_V1.Drivers;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.Licenses.Detain_License;
using DVLD_Project_V1.Login;
using DVLD_Project_V1.People;
using DVLD_Project_V1.Permissions;
using DVLD_Project_V1.Questions;
using DVLD_Project_V1.Tests.Test_Type;
using DVLD_Project_V1.Users;
using DVLD_Project_V1.Vehicles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1
{
    public partial class FrmMain : Form
    {
        frmLogin _frmLogin;  
        public FrmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPeople frm=new frmListPeople();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers frm=new frmListUsers();
            frm.ShowDialog();
        }

      
        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            clsGlobal.CurrentUser = null;
         //   _frmLogin.Show();
          Application.Exit();

        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmListApplicationType frm=new frmListApplicationType();
            frm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestType frm=new frmListTestType();
            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm=new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm=new frmListLocalDrivingLicenseApplications();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications frm = new frmListLocalDrivingLicenseApplications();
            frm.ShowDialog();   
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm=new frmListDrivers();    
            frm.ShowDialog();
        }

        private void renewDrivindLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication frm=new frmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void replacementForDamagesOrDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicense frm = new frmReplaceLostOrDamagedLicense();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();   
        }

        private void releaseDetainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }

        private void manageDetainToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicense frm = new frmListDetainedLicense();
            frm.ShowDialog();   
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();    
            frm.ShowDialog();
        }

        private void questionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageQuestions frm= new frmManageQuestions();   
            frm.ShowDialog();   
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserInfo frm=new frmShowUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangPassword frm = new frmChangPassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void signOUtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
           
            _frmLogin.Show();

           this.Close();
        }

        private void internationalDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicenseApplicationcs frm = new frmListInternationalLicenseApplicationcs();
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();   
        }

        private void permissionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePermissions frm=new frmAddUpdatePermissions();
            frm.ShowDialog();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if(clsCheckPermissions.CheckPermission(clsUser.enPermissions.eAll,clsGlobal.CurrentUser))
            {
                permissionsToolStripMenuItem.Visible = true;
            }
            else
            {
                permissionsToolStripMenuItem.Visible = false;
            }


            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pDrivingLicenseServices, clsGlobal.CurrentUser))
                drivingLicenseServicesToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManageApplications, clsGlobal.CurrentUser))
                manageApplicationsToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pDetainLicense, clsGlobal.CurrentUser))
                detainLicenseToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManageApplicationTypes, clsGlobal.CurrentUser))
                manageApplicationTypesToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManageTestTypes, clsGlobal.CurrentUser))
                manageTestTypesToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManagePeople, clsGlobal.CurrentUser))
                peopleToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManageDrivers, clsGlobal.CurrentUser))
                driversToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManageUsers, clsGlobal.CurrentUser))
                usersToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pAccountSettings, clsGlobal.CurrentUser))
                accountSettingsToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pVehiclePlates, clsGlobal.CurrentUser))
                vehiclesPlatesToolStripMenuItem.Enabled = false;

            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManageVehicles, clsGlobal.CurrentUser))
                vehiclesToolStripMenuItem.Enabled = false;


            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManagePermissions, clsGlobal.CurrentUser))
                permissionsToolStripMenuItem.Enabled = false;


            if (!clsCheckPermissions.CheckPermission(clsUser.enPermissions.pManageQuestions, clsGlobal.CurrentUser))
                questionsToolStripMenuItem.Enabled = false;


        }

        private void vehiclesPlatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePlates frm = new frmManagePlates();
            frm.ShowDialog();
        }

        private void vehiclesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListVehicles frm = new frmListVehicles();
            frm.ShowDialog();
        }
    }
}
