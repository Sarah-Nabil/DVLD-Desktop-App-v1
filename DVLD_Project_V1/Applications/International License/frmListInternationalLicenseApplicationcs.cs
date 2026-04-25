using DVLD_Business;
using DVLD_Project_V1.Licenses;
using DVLD_Project_V1.Licenses.International_Licenses;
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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Project_V1.Applications.International_License
{
    public partial class frmListInternationalLicenseApplicationcs : Form
    {
        private DataTable _dtInternationalLicenseApplications;
        public frmListInternationalLicenseApplicationcs()
        {
            InitializeComponent();
        }

        private void _ResetInternationalLicenseApplications()
        {
            _dtInternationalLicenseApplications=clsInternationalLicense.GetAllInternationalLicenses();
            dgvInternationalLicenses.DataSource= _dtInternationalLicenseApplications;
            dgvInternationalLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblInternationalLicensesRecords.Text = dgvInternationalLicenses.Rows.Count.ToString();


        }

        private void frmListInternationalLicenseApplicationcs_Load(object sender, EventArgs e)
        {

            cbFilterBy.SelectedIndex = 0;
            _ResetInternationalLicenseApplications();


            if (dgvInternationalLicenses.Rows.Count > 0)
            {

                dgvInternationalLicenses.Columns[0].HeaderText= "Int.License ID";

                dgvInternationalLicenses.Columns[1].HeaderText = "Application ID";

                dgvInternationalLicenses.Columns[2].HeaderText = "Driver ID";

                dgvInternationalLicenses.Columns[3].HeaderText = "L.License ID";

                dgvInternationalLicenses.Columns[4].HeaderText = "IssueDate";

                dgvInternationalLicenses.Columns[5].HeaderText = "ExpirationDate";

                dgvInternationalLicenses.Columns[6].HeaderText = "IsActive";


            }


        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.Text == "Is Active")
            {
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
                txtFilterValue.Visible = false;
              
            }
            else
            {

                txtFilterValue.Visible = (cbFilterBy.Text != "None");
                cbIsActive.Visible = false;

                if (cbFilterBy.Text == "None")
                {
                    txtFilterValue.Enabled = false;
                }
                else
                {
                    txtFilterValue.Enabled = true;
                    txtFilterValue.Focus();
                    txtFilterValue.Text = "";
                }

              
            }

        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {

            string FilterColumn="IsActive";
            string FilterValue = cbIsActive.Text;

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

            if (FilterValue == "All")
            {
              _dtInternationalLicenseApplications.DefaultView.RowFilter = "";
            }
            else
            {
                _dtInternationalLicenseApplications.DefaultView.RowFilter =string.Format("{0} = '{1}'", FilterColumn, FilterValue);
            }

            lblInternationalLicensesRecords.Text = dgvInternationalLicenses.Rows.Count.ToString();  

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "International License ID":
                    FilterColumn = "InternationalLicenseID";
                    break;
                case "Application ID":
                    {
                        FilterColumn = "ApplicationID";
                        break;
                    }
                    ;

                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;

                case "Local License ID":
                    FilterColumn = "IssuedUsingLocalLicenseID";
                    break;

                case "Is Active":
                    FilterColumn = "IsActive";
                    break;


                default:
                    FilterColumn = "None";
                    break;
            }


            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtInternationalLicenseApplications.DefaultView.RowFilter = "";
                lblInternationalLicensesRecords.Text = dgvInternationalLicenses.Rows.Count.ToString();
                return;
            }



            _dtInternationalLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());

            lblInternationalLicensesRecords.Text = _dtInternationalLicenseApplications.Rows.Count.ToString();

        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void btnNewApplication_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PesonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsDriver.FindByPersonID((int)dgvInternationalLicenses.CurrentRow.Cells[2].Value).PersonID; 


            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();

        }

        private void showInternationalLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo((int)dgvInternationalLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();


        }
        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int PersonID = clsDriver.FindByPersonID((int)dgvInternationalLicenses.CurrentRow.Cells[2].Value).PersonID;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();

        }

     
    
    }
}
