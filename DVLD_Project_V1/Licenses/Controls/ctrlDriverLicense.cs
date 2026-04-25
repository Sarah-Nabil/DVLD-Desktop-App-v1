using DVLD_Business;
using DVLD_Project_V1.Licenses.International_Licenses;
using DVLD_Project_V1.Licenses.Local_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Licenses.Controls
{
    public partial class ctrlDriverLicense : UserControl
    {

        private DataTable _dtDriverLocalDrivingLicenseHistory;
        private DataTable _dtDriverInternationalLicenseHistory;

        private int _DriverID;
        private clsDriver _Driver;
        public ctrlDriverLicense()
        {
            InitializeComponent();
        }


       private void _ResetLocalDrivingLicenseHistory()
       {
            _dtDriverLocalDrivingLicenseHistory = clsDriver.GetLicenses(_DriverID);

            dgvLocalLicensesHistory.DataSource = _dtDriverLocalDrivingLicenseHistory;
            lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.Rows.Count.ToString();


            dgvLocalLicensesHistory.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;   


       }

        private void _ResetInternationalDrivingLicenseHistory()
        {
          _dtDriverInternationalLicenseHistory = clsDriver.GetInternationalLicenses(_DriverID);

            dgvInternationalLicensesHistory.DataSource = _dtDriverInternationalLicenseHistory;
            lblInternationalLicensesRecords.Text = dgvInternationalLicensesHistory.Rows.Count.ToString();


            dgvInternationalLicensesHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


        }
        private void _LoadLocalLicenseHistory()
        {
            _ResetLocalDrivingLicenseHistory();

            if(dgvLocalLicensesHistory.Rows.Count > 0 )
            {

                dgvLocalLicensesHistory.Columns[0].HeaderText = "LDL.ID";
               
                dgvLocalLicensesHistory.Columns[1].HeaderText = "Application.ID";
            
                dgvLocalLicensesHistory.Columns[2].HeaderText = "Class Name";
            
                dgvLocalLicensesHistory.Columns[3].HeaderText = "Issue Date";
               
                dgvLocalLicensesHistory.Columns[4].HeaderText = "Expiration Date";

                dgvLocalLicensesHistory.Columns[5].HeaderText = "Is Active";




            }



        }
        private void _LoadInternationalLicenseHistory()
        {
            _ResetInternationalDrivingLicenseHistory();

            if (dgvInternationalLicensesHistory.Rows.Count > 0)
            {

                dgvInternationalLicensesHistory.Columns[0].HeaderText = "Int License.ID";

              dgvInternationalLicensesHistory.Columns[1].HeaderText = "Application.ID";
          
              dgvInternationalLicensesHistory.Columns[2].HeaderText = "L.License ID";
              
              dgvInternationalLicensesHistory.Columns[3].HeaderText = "Issue Date";
      
              dgvInternationalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
    
              dgvInternationalLicensesHistory.Columns[5].HeaderText = "Is Active";


            }


        }


        public void LoadInfoByDriverID(int DriverID)
        {

            _DriverID = DriverID;
            _Driver=clsDriver.FindByDriverID(_DriverID);

            if (_Driver == null)
            {

                MessageBox.Show("No Driver ID With "+_DriverID,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);  
                return;
            }


            _LoadLocalLicenseHistory();
            _LoadInternationalLicenseHistory();



        }

        public void LoadInfoByPersonID(int PersonID)
        {

            _Driver=clsDriver.FindByPersonID(PersonID);

            if(_Driver == null)
            {
                MessageBox.Show("There Is No Driver With Person ID " + PersonID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _DriverID = _Driver.DriverID;   
            _LoadLocalLicenseHistory();
            _LoadInternationalLicenseHistory(); 


        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID=(int)dgvLocalLicensesHistory.CurrentRow.Cells[0].Value;

            frmShowLicenseInfo frm=new frmShowLicenseInfo(LicenseID);  
            
            frm.ShowDialog();




        }

        private void InternationalLicenseHistorytoolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmShowInternationalLicenseInfo frm=new frmShowInternationalLicenseInfo((int)dgvInternationalLicensesHistory.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }


        public void Clear()
        {
            _dtDriverLocalDrivingLicenseHistory.Clear();    
            _dtDriverInternationalLicenseHistory.Clear();
        }
    }
}
