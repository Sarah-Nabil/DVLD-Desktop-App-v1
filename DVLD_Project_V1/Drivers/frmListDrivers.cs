using DVLD_Business;
using DVLD_Project_V1.Licenses;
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

namespace DVLD_Project_V1.Drivers
{
    public partial class frmListDrivers : Form
    {
        private DataTable _dtAllDrivers;

        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void _RefreshDriversList()
        {
            cbFilterBy.SelectedIndex = 0;
           _dtAllDrivers=clsDriver.GetAllDrivers();
            dgvDrivers.DataSource= _dtAllDrivers;
            dgvDrivers.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;    
            lblRecordsCount.Text=_dtAllDrivers.Rows.Count.ToString();

        }
        private void frmListDrivers_Load(object sender, EventArgs e)
        {

            _RefreshDriversList();

            if(dgvDrivers.Rows.Count > 0)
            {
                dgvDrivers.Columns[0].HeaderText = "Driver ID";
                dgvDrivers.Columns[1].HeaderText = "Person ID";
                dgvDrivers.Columns[2].HeaderText = "National No";
                dgvDrivers.Columns[3].HeaderText = "Full Name";
                dgvDrivers.Columns[4].HeaderText = "Date";
                dgvDrivers.Columns[5].HeaderText = "Active Licenses";


            }

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if(cbFilterBy.Text != "None")
            {
                txtFilterValue.Enabled = true;
            }
            else
            {
                txtFilterValue.Enabled = false;
            }
            txtFilterValue.Text = "";
            txtFilterValue.Focus();

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";
            switch(cbFilterBy.Text)
            {
                case "Driver ID":
                FilterColumn = "DriverID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No":
                    FilterColumn = "NationalNo";
                    break;


                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                default:
                    FilterColumn = "None";
                    break;



            }
           

          
            //    if (FilterColumn == "None"||txtFilterValue.Text=="")
            //{
            //    _dtAllDrivers.DefaultView.RowFilter = "";
            //    lblRecordsCount.Text=dgvDrivers.Rows.Count.ToString();

            //}
            if (FilterColumn == "None" || string.IsNullOrWhiteSpace(txtFilterValue.Text))
            {
                _dtAllDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllDrivers.DefaultView.Count.ToString();
                return;
            }

            if (FilterColumn != "FullName" && FilterColumn != "NationalNo")
                //in this case we deal with numbers not string.
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = _dtAllDrivers.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo((int)dgvDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();   
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilterBy.Text == "Driver ID"||cbFilterBy.Text=="Person ID")
            {
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar); 
            }
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvDrivers.CurrentRow.Cells[1].Value; 
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);    
            frm.ShowDialog();

        }

     
    }
}
