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

namespace DVLD_Project_V1.Vehicles
{
    public partial class frmListVehicles : Form
    {
        private DataTable _dtVehicles;

        private clsVehicle _Vehicle;
        private string _PLateNumber;
        public enum enMode { Add=0,Update=1};
        private enMode _Mode=enMode.Add;

        public delegate void DataBackEventHandler(object sender, int VehicleID );
        public event DataBackEventHandler DataBack;

        public frmListVehicles()
        {
            InitializeComponent();
            _Mode = enMode.Add; 
        }
        public frmListVehicles(string PlateNumber)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _PLateNumber = PlateNumber.ToString();

        }
        private void _ResetVehicleInfo()
        {

            _dtVehicles = clsVehicle.GetAllVehicles();
          
            dgvAllVehicles.DataSource = _dtVehicles;
            dgvAllVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            //dgvAllVehicles.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            //dgvAllVehicles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            lblNumOfRecords.Text = dgvAllVehicles.Rows.Count.ToString();

        }
        public void RefreshData()
        {
            _ResetVehicleInfo();
        }

        private void frmListVehicles_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _ResetVehicleInfo();

                dgvAllVehicles.Columns[0].HeaderText = "Vehicle ID";
                dgvAllVehicles.Columns[1].HeaderText = "Vehicle Type";
                dgvAllVehicles.Columns[2].HeaderText = "Vehicle Model";
                dgvAllVehicles.Columns[3].HeaderText = "Vehicle Color";
                dgvAllVehicles.Columns[4].HeaderText = "Vehicle Plate Number";
                dgvAllVehicles.Columns[5].HeaderText = "Person ID";
                
            

        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            frmAddUpdateVehicle frm = new frmAddUpdateVehicle();
            frm.ShowDialog();
            frmListVehicles_Load  (null,null);



        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.Text != "None")
            {
                txtSearch.Visible = true;
                 txtSearch.Focus();
                 txtSearch.Text = "";
            }
            else
            {
                txtSearch.Visible = false;
                txtSearch.Text = "";
                _ResetVehicleInfo();
            }
             
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";
            //Map Selected Filter to real Column name
            switch (cbFilterBy.Text)
            {
                case "Vehicle ID":
                    FilterColumn = "VehicleID";
                    break;
                case "Vehicle Type":
                    FilterColumn = "VehicleType";
                    break;

                case "Vehicle Model":
                    FilterColumn = "VehicleModel";
                    break;

                case "Vehicle Color":
                    FilterColumn = "VehicleColor";
                    break;

                case "Vehicle Plate Number":
                    FilterColumn = "VehiclePlateNumber";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if(txtSearch.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtVehicles.DefaultView.RowFilter = "";
                lblNumOfRecords.Text = dgvAllVehicles.Rows.Count.ToString();
                return;
            }
           
            if(FilterColumn == "VehicleID" || FilterColumn == "PersonID")
            {
                _dtVehicles.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtSearch.Text.Trim());
            }
            else
            {
                _dtVehicles.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtSearch.Text.Trim().Replace("'", "''"));
            }   

            lblNumOfRecords.Text = dgvAllVehicles.Rows.Count.ToString();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void AsignPlateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int VehicleID = (int)dgvAllVehicles.CurrentRow.Cells[0].Value;  

            _Vehicle= clsVehicle.FindByVehicleID(VehicleID); 
            if (_Vehicle != null)
            {

                _Vehicle.VehiclePlateNumber = _PLateNumber;
                if (_Vehicle.Save())
                {
                    MessageBox.Show("Vehicle Plate Number Assigned Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //هنا بنسال مين الفورم اللي نادت الفورم الحالية واشتركت ف الحدث بتاعنا وعايزة ال VehicleID اللي اتعينت عليه اللوحة الجديدة
                    DataBack?.Invoke(this, VehicleID);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to Assign Vehicle Plate Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {

                MessageBox.Show("Vehicle not found", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;

            }
           
        }

        private void addNewVehicleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateVehicle frm = new frmAddUpdateVehicle();
            frm.ShowDialog();
            frmListVehicles_Load(null, null);
        }

        private void updateVehicleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int VehicleID = (int)dgvAllVehicles.CurrentRow.Cells[0].Value;  
            frmAddUpdateVehicle frm = new frmAddUpdateVehicle(VehicleID);
            frm.ShowDialog();
            frmListVehicles_Load(null, null);

        }

        private void deleteVehicleToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int VehicleID = (int)dgvAllVehicles.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are You Sure You Want To Delete This Vehicle [ " + VehicleID.ToString() + "]", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsVehicle.DeleteVehicles(VehicleID))
                {
                    MessageBox.Show("Vehicle has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListVehicles_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Vehicle is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }


        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if(_Mode == enMode.Add)
            {
               AsignPlateToolStripMenuItem.Enabled = false;
            }
            else
            {
               AsignPlateToolStripMenuItem.Enabled = true;
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Vehicle ID" || cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void frmListVehicles_Activated(object sender, EventArgs e)
        {
            frmListVehicles_Load(null, null);
        }
    }
}
