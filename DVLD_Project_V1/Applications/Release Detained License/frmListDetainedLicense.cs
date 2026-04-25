using DVLD_Business;
using DVLD_Project_V1.Licenses;
using DVLD_Project_V1.Licenses.Detain_License;
using DVLD_Project_V1.Licenses.Local_Licenses;
using DVLD_Project_V1.People;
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
    public partial class frmListDetainedLicense : Form
    {

        private DataTable _dtAllDetainedLicenses;
        public frmListDetainedLicense()
        {
            InitializeComponent();
        }
        private void RefreshDetainedLicense()
        {
            _dtAllDetainedLicenses=clsDetainedLicense.GetAllDetainedLicenses();
            dgvDetainedLicenses.DataSource = _dtAllDetainedLicenses;    
            dgvDetainedLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblTotalRecords.Text = dgvDetainedLicenses.Rows.Count.ToString();


        }
        private void frmListDetainedLicense_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;

              RefreshDetainedLicense();
            if (_dtAllDetainedLicenses.Rows.Count>0)
            {
                dgvDetainedLicenses.Columns[0].HeaderText = "D.ID";

                dgvDetainedLicenses.Columns[1].HeaderText= "L.ID";

                dgvDetainedLicenses.Columns[2].HeaderText = "D.Date";

                dgvDetainedLicenses.Columns[3].HeaderText = "Is Released";

                dgvDetainedLicenses.Columns[4].HeaderText = "Release Date";

                dgvDetainedLicenses.Columns[5].HeaderText = "Fine Fees";

                dgvDetainedLicenses.Columns[6].HeaderText = "Full Name";

                dgvDetainedLicenses.Columns[7].HeaderText = "National No";

                dgvDetainedLicenses.Columns[8].HeaderText = "Rlease App.ID";





            }


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (cbFilterBy.Text == "Is Released")
            {
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.SelectedIndex = 0;
                cbIsReleased.Focus();

            }
            else
            {

                txtFilterValue.Visible = (cbFilterBy.Text != "None");
                cbIsReleased.Visible = false;

                if (cbFilterBy.Text == "None")
                {
                    txtFilterValue.Enabled = false;

                }
                else
                {
                    txtFilterValue.Enabled = true;
                    txtFilterValue.Focus();
                }


                txtFilterValue.Text = "";
                txtFilterValue.Focus();



            }

        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
           string FilterColumn = "IsReleased";
            string FilterValue = cbIsReleased.Text;

            switch(FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;

                case "No":  
                    FilterValue = "0";
                    break;
            
            }

            if(FilterValue=="All")
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, FilterValue);   
            }
           lblTotalRecords.Text = dgvDetainedLicenses.Rows.Count.ToString();




        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";


            switch (cbFilterBy.Text)
            {
                 case "Detain ID":
                FilterColumn = "DetainID";
                break;

            case "Is Released":
                    FilterColumn = "IsReleased";
                    break;
 
            case "National No.":
                FilterColumn = "NationalNo";
                break;


            case "Full Name":
                FilterColumn = "FullName";
                break;

            case "Release Application ID":
                FilterColumn = "ReleaseApplicationID";
                break;

            default:
                FilterColumn = "None";
                break;

            }

            if(txtFilterValue.Text.Trim() ==""&&FilterColumn== "None")
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = ""; 
                lblTotalRecords.Text = dgvDetainedLicenses.Rows.Count.ToString();
                return;
            }



            if(FilterColumn == "DetainID" || FilterColumn == "ReleaseApplicationID")
            
               _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());

            else
            
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
          


            lblTotalRecords.Text = dgvDetainedLicenses.Rows.Count.ToString();



        }


        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);  
            frm.ShowDialog();
            frmListDetainedLicense_Load(null, null);
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
            frmListDetainedLicense_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PesonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicenses.CurrentRow.Cells[1].Value;
            int PersonID = clsLicense.Find(LicenseID).DriverInfo.PersonID;

            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);    
            frm.ShowDialog();   

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicenses.CurrentRow.Cells[1].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);    
              frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicenses.CurrentRow.Cells[1].Value; 
            int PersonID = clsLicense.Find(LicenseID).DriverInfo.PersonID;


            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);   
            frm.ShowDialog();   
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
                frm.ShowDialog();
                frmListDetainedLicense_Load(null, null);
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilterBy.Text == "Detain ID" || cbFilterBy.Text == "Release Application ID")
            {
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
               
            }   
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvDetainedLicenses.CurrentRow.Cells[3].Value;
        }









    }
}
