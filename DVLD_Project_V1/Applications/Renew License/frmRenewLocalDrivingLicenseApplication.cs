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

namespace DVLD_Project_V1.Applications.Renew_License
{
    public partial class frmRenewLocalDrivingLicenseApplication : Form
    {

        private int _LicenseID = -1;    
        public frmRenewLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmRenewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtFocus();


            lblApplicationDate.Text = clsFormate.DateToShort(DateTime.Now);
             lblIssueDate.Text=lblApplicationDate.Text;
            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees.ToString();
            lblCreatedByUser.Text =clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int licenseID = obj;

            lblOldLicenseID.Text = licenseID.ToString();

            llShowLicenseHistory.Enabled = (licenseID != -1);

            if(licenseID==-1)
            {
                return;
            }

            int DefaultValidityLength = ctrlDriverLicenseInfoWithFilter1.License.LicenseClassinfo.DefaultValidityLength;
            lblExpirationDate.Text = clsFormate.DateToShort(DateTime.Now.AddYears(DefaultValidityLength));
            lblLicenseFees.Text = ctrlDriverLicenseInfoWithFilter1.License.LicenseClassinfo.ClassFees.ToString();
            txtNotes.Text=ctrlDriverLicenseInfoWithFilter1.License.Notes;
            lblTotalFees.Text =Convert.ToSingle(  lblApplicationFees .Text)+ Convert.ToSingle(lblLicenseFees.Text) + " $";


            if (!ctrlDriverLicenseInfoWithFilter1.License.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + clsFormate.DateToShort(ctrlDriverLicenseInfoWithFilter1.License.ExpirationDate)
                   , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;

            }


            if(!ctrlDriverLicenseInfoWithFilter1.License.IsActive)
            {

                MessageBox.Show("Selected License is not Not Active, choose an active license."
                   , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;


            }
            btnRenewLicense.Enabled = true;




        }
        private void btnRenewLicense_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.License.RenewLicense(txtNotes.Text, clsGlobal.CurrentUser.UserID);


            if (NewLicense == null)
            {
                MessageBox.Show("Failed to Renew the license, try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();

            _LicenseID = NewLicense.LicenseID;

            lblRenewedLicenseID.Text = _LicenseID.ToString();

            MessageBox.Show("Licensed Renewed Successfully with ID=" + _LicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenewLicense.Enabled = false;    

            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

    }
}
