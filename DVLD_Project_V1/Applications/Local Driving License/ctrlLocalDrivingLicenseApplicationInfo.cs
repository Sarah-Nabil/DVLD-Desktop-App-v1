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

namespace DVLD_Project_V1.Applications.Local_Driving_License
{
    public partial class ctrlLocalDrivingLicenseApplicationInfo : UserControl
    {
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int LocalDrivingLicenseApplicationID = -1;
        private int LicenseID = -1;    


        public int LocalDrivingLicenseApplicationID1
        {
            get { return LocalDrivingLicenseApplicationID; }
        }   

        public ctrlLocalDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValues()
        {
            LocalDrivingLicenseApplicationID = -1;
           
            ctrlApplicationBasicInfo1._ResetDefaultValues();
            lblLocalDrivingLicenseApplicationID.Text = "[????]";
            lblAppliedFor.Text = "[????]";
        }
        private void _FillInfo()
        {
            LicenseID=_LocalDrivingLicenseApplication.GetActiveLicenseID();


            llShowLicenceInfo.Visible = (LicenseID != -1);

            lblLocalDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
           lblAppliedFor.Text=clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName;
           lblPassedTests.Text ="111";
            ctrlApplicationBasicInfo1.LoadInfo(_LocalDrivingLicenseApplication.ApplicationID);
        }

        public void LoadApplicationInfoByLocalDrivingApplicationID(int LocalDrivingLicenseApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetDefaultValues();
                MessageBox.Show("No Application with LicenseID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                _FillInfo();
            }



        }


        public void LoadApplicationInfoByApplicationID(int ApplicationID)
        {

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                _ResetDefaultValues();
                MessageBox.Show("No Application with LicenseID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                _FillInfo();
            }


        }

        private void llShowLicenceInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Not Implemented Yet", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
