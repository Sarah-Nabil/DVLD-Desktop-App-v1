using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.Licenses;
using DVLD_Project_V1.Licenses.Local_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Applications.Release_Detained_License
{
    public partial class frmReleaseDetainedLicense : Form
    {
        private int _LicenseID = -1;

        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
        }
        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            ctrlDriverLicenseInfoWithFilter1.LoadInfo(_LicenseID);
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
        }
        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {

            _LicenseID = obj;

            llShowLicenseHistory.Enabled=(_LicenseID != -1);    

            if(_LicenseID == -1)
            {
                return;
            }
          

            if(!ctrlDriverLicenseInfoWithFilter1.License.IsDetained)
            {
                MessageBox.Show("Selected License  is not detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
       
            lblDetainID.Text = ctrlDriverLicenseInfoWithFilter1.License.DetainedInfo.DetainedID.ToString();
            lblLicenseID.Text = ctrlDriverLicenseInfoWithFilter1.License.LicenseID.ToString();

            //  lblCreatedByUser.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DetainedInfo.CreatedByUserInfo.UserName;
            lblDetainDate.Text = clsFormate.DateToShort(ctrlDriverLicenseInfoWithFilter1.License.DetainedInfo.DetainedDate);
            lblFineFees.Text = ctrlDriverLicenseInfoWithFilter1.License.DetainedInfo.FineFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();

            btnRelease.Enabled = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {


            if (MessageBox.Show("Are you sure you want to release this detained license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            int ApplicationID = -1;

            bool IsReleased = ctrlDriverLicenseInfoWithFilter1.License.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID, ref ApplicationID);

            lblApplicationID.Text=ApplicationID.ToString(); 

            if(!IsReleased)
            {
                MessageBox.Show("Failed to release the detained license, try again.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Detained license released successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);    


            btnRelease.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled=false;
            llShowLicenseInfo.Enabled = true;   

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.License.DriverInfo.PersonID);
            frm.ShowDialog();

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

       
    }
}
