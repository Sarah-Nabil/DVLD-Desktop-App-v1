using DVLD_Project_V1.Global_Classes;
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

namespace DVLD_Project_V1.Licenses.Detain_License
{
    public partial class frmDetainLicenseApplication : Form
    {
        private int _LicenseID = -1;
       private  int _DetainID = -1;  
        public frmDetainLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = clsFormate.DateToShort(DateTime.Now);  
            lblCreatedByUser.Text =clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {

            _LicenseID = obj;

            lblLicenseID.Text = _LicenseID.ToString();
            llShowLicenseHistory.Enabled = (_LicenseID != -1);
           
            if (_LicenseID==-1)
            {
                return;
            }


            if(ctrlDriverLicenseInfoWithFilter1.License.IsDetained)
            {
                MessageBox.Show("This License is already detained!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtFineFees.Focus();
            btnDetain.Enabled = true;   
           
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

        private void btnDetain_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to detain this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            _DetainID=ctrlDriverLicenseInfoWithFilter1.License.DetainLicense(Convert.ToSingle( txtFineFees.Text), clsGlobal.CurrentUser.UserID);  

            if(_DetainID==-1)
            {
                MessageBox.Show("Failed to detain license!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainID.ToString();

            MessageBox.Show("License detained successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            btnDetain.Enabled = false;  
            txtFineFees.Enabled = false;
            llShowLicenseInfo.Enabled = true;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;

        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFineFees.Text))
            {
         
               e.Cancel = true;
               errorProvider1.SetError(txtFineFees, "Fees can't be empty!");
                
               
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }

            if(!clsValidation.IsNumber(txtFineFees.Text) )
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Invalid Number!");
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }

        }

        private void frmDetainLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtFocus();
        }

      
    }
}
