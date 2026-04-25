using DVLD_Business;
using DVLD_Project_V1.People.Controls;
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
    public partial class frmAddUpdateVehicle : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode= enMode.AddNew;    
        private int _VehicleID = -1;
        private clsVehicle _Vehicle = null; 
        private int _PersonID = -1;


        public frmAddUpdateVehicle()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;

        }
        public frmAddUpdateVehicle(int VehicleID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _VehicleID = VehicleID;
        }
        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;    
        }
        private void _OpenVehicleTab()
        {
            btnSave.Enabled = true;
            tbVehicleInfo.Enabled = true;
            tcVehicleInfo.SelectedTab = tcVehicleInfo.TabPages["tbVehicleInfo"];
        }
        private void btnNext_Click(object sender, EventArgs e)
        {

            if (_Mode == enMode.Update)
            {

               _OpenVehicleTab();
                return;


            }


            if (_PersonID    != -1)
            {
               _OpenVehicleTab();
                return;
            }
            else
            {

                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();


            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("PersonID = " + _PersonID);
            if (_PersonID == -1)
            {
                MessageBox.Show("Please select a person");
                return;
            }
            if (_Vehicle == null)
                _Vehicle = new clsVehicle();

         
            _Vehicle.VehicleType=txtVehicleType.Text;
            _Vehicle.VehicleModel=txtVehicleModel.Text;
            _Vehicle.VehicleColor=txtVehicleColor.Text;
            _Vehicle.PersonID = _PersonID;


            try
            {
                if (_Vehicle.Save())
                {
                    MessageBox.Show("Saved Successfully");
                    _Mode = enMode.Update;
                    this.Text = "Update Vehicle";
                    lblTitle.Text = "Update Vehicle";
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Save returned false");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message);
            }
            //if (_Vehicle.Save ())
            //{

            //    MessageBox.Show("Vehicle Information Saved Successfully", "Vehicle Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    _Mode = enMode.Update;
            //    this.Text = "Update Vehicle";
            //    lblTitle.Text = "Update Vehicle";
            //    this.Close();
            //    return;
            //}
            //else
            //{
            //   MessageBox.Show("An Error Occurred While Saving Vehicle Information", "Error Saving Vehicle", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return; 
            //}


        }

        private void frmAddUpdateVehicle_Load(object sender, EventArgs e)
        {

            btnSave.Enabled = false;
            tbVehicleInfo.Enabled = false;

            if (_Mode == enMode.Update)
            {
                _Vehicle = clsVehicle.FindByVehicleID(_VehicleID);

                if (_Vehicle != null)
                {
                    _PersonID = _Vehicle.PersonID;
                    ctrlPersonCardWithFilter1.LoadPersonInfo(_PersonID);

                    txtVehicleType.Text = _Vehicle.VehicleType;
                    txtVehicleModel.Text = _Vehicle.VehicleModel;
                    txtVehicleColor.Text = _Vehicle.VehicleColor;

                   
                }
            }

          
        }


        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This Feild Is Required!");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }


        }


    }
}
