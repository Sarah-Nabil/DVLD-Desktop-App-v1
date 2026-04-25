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
using static DVLD_Business.clsLicense;

namespace DVLD_Project_V1.Applications.ReplaceLostOrDamagedLicense
{
    public partial class frmReplaceLostOrDamagedLicense : Form
    {
        private int _LicenseID = -1; 
        public frmReplaceLostOrDamagedLicense()
        {
            InitializeComponent();
        }
        private enIssueReason _GetIssueReason()
        {
            if (rbDamagedLicense.Checked)
            {
                return enIssueReason.ReplaceMentForDamaged;
            }
            else
            {
                  return enIssueReason.ReplaceMentForLost; 
            }
          
        }   
        private void frmReplaceLostOrDamagedLicense_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = clsFormate.DateToShort(DateTime.Now);
            lblCreatedByUser.Text=clsGlobal.CurrentUser.UserName;
            rbDamagedLicense.Checked = true;


        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int LicenseID = obj;    

            lblOldLicenseID.Text = LicenseID.ToString();

             llShowLicenseHistory.Enabled = (LicenseID != -1);

           
             if(LicenseID==-1)
            {
                return;
            }


             if(!ctrlDriverLicenseInfoWithFilter1.License.IsActive)
            {



                MessageBox.Show("Selected License is not active, you cannot apply for replacement of a non active license"
                   , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }



             btnIssueReplacement.Enabled = true;    



        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Damaged License Replacement Application";
            this.Text = lblTitle.Text;  
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense).Fees.ToString(); 

        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {

            lblTitle.Text = "Lost License Replacement Application";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplaceLostDrivingLicense).Fees.ToString();

        }
        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to Issue a Replacement for the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            clsLicense newLicense=ctrlDriverLicenseInfoWithFilter1.License.Replace(_GetIssueReason(), clsGlobal.CurrentUser.UserID);


            if(newLicense == null)
            {
                MessageBox.Show("Failed to issue replacement license", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }   


            _LicenseID = newLicense.LicenseID;  

            lblRreplacedLicenseID.Text = _LicenseID.ToString();   
            lblApplicationID.Text = newLicense.ApplicationID.ToString();    




            MessageBox.Show("Replacement License Issued Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);    

            btnIssueReplacement.Enabled = false;  
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            gbReplacementFor.Enabled = false;   
            llShowLicenseInfo.Enabled = true;  
            



        }
        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm =new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.License.DriverInfo.PersonID);
            frm.ShowDialog();

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm=new frmShowLicenseInfo(_LicenseID);   
            frm.ShowDialog();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
    }
}
