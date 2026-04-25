using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Car_Plates
{
    public partial class frmCreateCarPlate : Form
    {
        public frmCreateCarPlate()
        {
            InitializeComponent();
        }

        private void frmCreateCarPlate_Load(object sender, EventArgs e)
        {
            dtpIssueDate.Value = DateTime.Now;  
            clsCarPlateGenerator generator = new clsCarPlateGenerator();
            txtPlateNumber.Text = generator.GenerateCarPlate();
              txtPlateNumber.ReadOnly = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            clsCarPlate carPlate = new clsCarPlate();
            carPlate.PlateNumber = txtPlateNumber.Text;
            carPlate.IssueDate = dtpIssueDate.Value;
            carPlate.Notes = txtNotes.Text;

            if (carPlate.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
