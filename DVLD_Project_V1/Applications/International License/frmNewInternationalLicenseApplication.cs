using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.Licenses;
using DVLD_Project_V1.Licenses.International_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Applications.International_License
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        private int _InternationalLicenseID = -1;

        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = clsFormate.DateToShort(DateTime.Now);
            lblExpirationDate.Text = clsFormate.DateToShort(DateTime.Now.AddYears(1));
            lblIssueDate.Text = lblApplicationDate.Text;
            lblFees.Text =clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;


        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {


            int _LocalLicenseID = obj;

            lblLocalLicenseID.Text = _LocalLicenseID.ToString();    
            llShowLicenseHistory.Enabled=(_LocalLicenseID!=-1); 

            if(_LocalLicenseID==-1)
            {
                return;
            }
            

            if(ctrlDriverLicenseInfoWithFilter1.License.LicenseClass!=3)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }


            if(ctrlDriverLicenseInfoWithFilter1.License.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is expired, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


           int ActiveInternationalLicense= clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(ctrlDriverLicenseInfoWithFilter1.License.DriverID);

            if (ActiveInternationalLicense!=-1)
            {
                MessageBox.Show("Selected License already has an active International License, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                llShowLicenseInfo.Enabled = true;
                _InternationalLicenseID = ActiveInternationalLicense;
                btnIssueLicense.Enabled = false;
                return;

            }
            else
            {
                btnIssueLicense.Enabled = true;
            }

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.License.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_InternationalLicenseID); 
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {


            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            clsApplication Application = new clsApplication();
            Application.ApplicantPersonID = ctrlDriverLicenseInfoWithFilter1.License.DriverInfo.PersonID;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationStatus=clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees;
            Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

           

            if (!Application.Save())
            {

                MessageBox.Show("Faild to Issue International License Application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;

            }


            int ApplicationID= Application.ApplicationID;


            clsInternationalLicense InternationalLicense = new clsInternationalLicense();

            InternationalLicense.ApplicationID = ApplicationID;
            InternationalLicense.DriverID = ctrlDriverLicenseInfoWithFilter1.License.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = ctrlDriverLicenseInfoWithFilter1.License.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;



            if(!InternationalLicense.Save())
            {
                MessageBox.Show("Faild to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }   


            _InternationalLicenseID = InternationalLicense.InternationalLicenseID;

            lblInternationalLicenseID.Text = _InternationalLicenseID.ToString();

            lblApplicationID.Text = ApplicationID.ToString();


            MessageBox.Show("International License Issued Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            btnIssueLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;


        }





    }
}
