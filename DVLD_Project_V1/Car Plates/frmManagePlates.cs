using DVLD_Business;
using DVLD_Project_V1.Vehicles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsCarPlate;

namespace DVLD_Project_V1.Car_Plates
{
    public partial class frmManagePlates : Form
    {
        private clsCarPlate _CarPlates;
        private DataTable _dtPlates = clsCarPlate.GetAllPlates();
        public frmManagePlates()
        {
            InitializeComponent();
        }

        private void _ResetCarPLates()
        {
            _dtPlates=clsCarPlate.GetAllPlates();
            dgvAllCarPlates.DataSource= _dtPlates;
            dgvAllCarPlates.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;   
            lblRecordsCount.Text=dgvAllCarPlates.Rows.Count.ToString();

        }
        private void frmManagePlates_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _ResetCarPLates();
       
           
              dgvAllCarPlates.Columns[0].HeaderText = "Plate ID";
              dgvAllCarPlates.Columns[1].HeaderText = "Plate Number";
              dgvAllCarPlates.Columns[2].HeaderText = "Vehicle ID";
              dgvAllCarPlates.Columns[3].HeaderText = "Issue Date";
              dgvAllCarPlates.Columns[4].HeaderText = "Plate Status";
              dgvAllCarPlates.Columns[5].HeaderText = "Notes";
            
            


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.Text!="None")
            {
                txtSearch.Visible = true;
                txtSearch.Focus();
                txtSearch.Text = "";
            }
            else
            {
                txtSearch.Visible = false;
                txtSearch.Text = "";
                _ResetCarPLates();
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
           
            switch (cbFilterBy.Text)
            {
                case "Plate ID":
                    FilterColumn = "PlateID";
                    break;
                case "Plate Number":
                    FilterColumn = "PlateNumber";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtSearch.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPlates.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvAllCarPlates.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "PlateID")
                //in this case we deal with integer not string.
                _dtPlates.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtSearch.Text.Trim());
            else
                _dtPlates.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtSearch.Text.Trim());

            lblRecordsCount.Text = dgvAllCarPlates.Rows.Count.ToString();

        }

        private void btnAddPlate_Click(object sender, EventArgs e)
        {
            frmCreateCarPlate frm=new frmCreateCarPlate();
            //frm.ShowDialog();
            if(frm.ShowDialog()==DialogResult.OK)
            {
                frmManagePlates_Load(null, null);
            }

               
        }

        private void assignPlateToVehicleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string PlateNumber= (string)dgvAllCarPlates.CurrentRow.Cells[1].Value;
            frmListVehicles frm = new frmListVehicles(PlateNumber);

            frm.DataBack += VehicleSelected;
            frm.ShowDialog();
            frmManagePlates_Load(null, null);


        }

        private void VehicleSelected(object sender,int VehicleID)
        {
            int PlateID = (int)dgvAllCarPlates.CurrentRow.Cells[0].Value;

            _CarPlates=clsCarPlate.Find(PlateID);
            if(_CarPlates!=null)
            {
                _CarPlates.VehicleID = VehicleID;
                _CarPlates.PlateStatus = clsCarPlate.enPlateStatus.Assigned.ToString();
                if(_CarPlates.Save())
                {
                    MessageBox.Show("Plate assigned to vehicle successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManagePlates_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to assign plate to vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Selected plate not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




        }

        private void reservePlateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlateID = (int)dgvAllCarPlates.CurrentRow.Cells[0].Value;   

            _CarPlates = clsCarPlate.Find(PlateID);
            if(_CarPlates!=null)
            {
                _CarPlates.PlateStatus = clsCarPlate.enPlateStatus.Reserved.ToString();
                if(_CarPlates.Save())
                {
                    MessageBox.Show("Plate reserved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManagePlates_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to reserve plate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Selected plate not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void canceleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlateID = (int)dgvAllCarPlates.CurrentRow.Cells[0].Value;   

            _CarPlates = clsCarPlate.Find(PlateID);

            if(_CarPlates!=null) 
                {
                _CarPlates.PlateStatus = clsCarPlate.enPlateStatus.Cancelled.ToString();
                if(_CarPlates.Save())
                {
                    MessageBox.Show("Plate cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManagePlates_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to cancel plate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Selected plate not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }   



        }
        private void makeActiveReverseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlateID = (int)dgvAllCarPlates.CurrentRow.Cells[0].Value;

            _CarPlates = clsCarPlate.Find(PlateID);

            if(_CarPlates!=null) 
            {
                _CarPlates.PlateStatus = clsCarPlate.enPlateStatus.Active.ToString();
                if(_CarPlates.Save())
                {
                    MessageBox.Show("Plate status updated to active successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmManagePlates_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to update plate status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Selected plate not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlateID = (int)dgvAllCarPlates.CurrentRow.Cells[0].Value;

            _CarPlates = clsCarPlate.Find(PlateID);

            if(_CarPlates!=null)
            {
                if (MessageBox.Show("Are You Sure You Want To Delete This Plate [ " + PlateID.ToString() + "]", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsCarPlate.DeleteCarPlate(PlateID))
                    {
                        MessageBox.Show("Plate has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmManagePlates_Load(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Plate is not deleted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }

            }
            else
            {
                MessageBox.Show("Selected plate not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilterBy.Text=="Plate ID")
            {
                // Allow only digits
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
               
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvAllCarPlates.CurrentRow == null)
                return;

            string PlateStatus = dgvAllCarPlates.CurrentRow.Cells[4].Value.ToString();

            // الأول نخلي كل حاجة متاحة
            assignPlateToVehicleToolStripMenuItem.Enabled = true;
            reservePlateToolStripMenuItem.Enabled = true;
            canceleToolStripMenuItem.Enabled = true;
            deleteToolStripMenuItem.Enabled = true;
            makeActiveReverseToolStripMenuItem.Enabled = true;
            UnassigntoolStripMenuItem1.Enabled = true;

            
            if (PlateStatus == clsCarPlate.enPlateStatus.Active.ToString())
            {
                makeActiveReverseToolStripMenuItem.Enabled = false;
                UnassigntoolStripMenuItem1.Enabled = false;
            }

            else if (PlateStatus == clsCarPlate.enPlateStatus.Assigned.ToString())
            {
                reservePlateToolStripMenuItem.Enabled = false;
                canceleToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
                makeActiveReverseToolStripMenuItem.Enabled = false;
                UnassigntoolStripMenuItem1.Enabled = true;
                assignPlateToVehicleToolStripMenuItem.Enabled = false;
            }

           
            else if (PlateStatus == clsCarPlate.enPlateStatus.Reserved.ToString())
            {
                deleteToolStripMenuItem.Enabled = true;
                makeActiveReverseToolStripMenuItem.Enabled = true;
                UnassigntoolStripMenuItem1.Enabled = false;
                assignPlateToVehicleToolStripMenuItem.Enabled = true;
            }

           
            else if (PlateStatus == clsCarPlate.enPlateStatus.Cancelled.ToString())
            {
                assignPlateToVehicleToolStripMenuItem.Enabled = false;
                reservePlateToolStripMenuItem.Enabled = false;
                canceleToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
                UnassigntoolStripMenuItem1.Enabled = false;

                makeActiveReverseToolStripMenuItem.Enabled = true;
            }

        }

        private void UnassigntoolStripMenuItem1_Click(object sender, EventArgs e)
        {

            int PlateID = (int)dgvAllCarPlates.CurrentRow.Cells[0].Value;

            _CarPlates = clsCarPlate.Find(PlateID);

            if (_CarPlates != null)
            {
                int oldVehicleID = _CarPlates.VehicleID;
                _CarPlates.VehicleID = -1;
                _CarPlates.PlateStatus = clsCarPlate.enPlateStatus.Active.ToString();
               
                if (_CarPlates.Save())
                {
                    var vehicle = clsVehicle.FindByVehicleID(oldVehicleID);

                    if (vehicle != null)
                    {
                        vehicle.VehiclePlateNumber = "";
                        vehicle.Save();
                    }

                    MessageBox.Show("Plate unassigned successfully.");
                    frmManagePlates_Load(null, null);
                }
            }

         
        }
    }
}
