using DVLD_Business;
using DVLD_Project_V1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Tests
{
    public partial class frmListTestAppointments : Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseID = -1;
        private clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;

        public frmListTestAppointments(int LocalDrivingLicenseAppID,clsTestType.enTestType TestTYpe)
        {
            InitializeComponent();
            _LocalDrivingLicenseID = LocalDrivingLicenseAppID;
            _TestType = TestTYpe;
        }
        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTestTypeImage.Image = null;
                    lblTitle.Text = "Vision Test Appointments";
                    this.Text = "Vision Test Appointments";
                    break;
                case clsTestType.enTestType.WrittenTest:
                    pbTestTypeImage.Image = null;
                    lblTitle.Text = "Theoretical Test Appointments";
                    this.Text=lblTitle.Text;    
                    break;
                case clsTestType.enTestType.StreetTest:
                    pbTestTypeImage.Image = null;
                    lblTitle.Text = "Practical Test Appointments";
                    this.Text = lblTitle.Text;
                    break;
              
                    
            }
        }   

        private void RefreshAppointmentsList()
        {
            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseID, _TestType);
            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            dgvLicenseTestAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblRecordsCount.Text=dgvLicenseTestAppointments.Rows.Count.ToString();

        }
        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();
            ctrlLocalDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingApplicationID(_LocalDrivingLicenseID);
            RefreshAppointmentsList();

            if(dgvLicenseTestAppointments.Rows.Count>0)
            {
                dgvLicenseTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns[3].HeaderText = "Is Locked";

            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseID);


           if(localDrivingLicenseApplication.DoesPassTestType(_TestType))
            {
                MessageBox.Show("The applicant has already passed this test type. You cannot schedule another test for this type.", "Test Already Passed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

         

            if (localDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("There is already an active scheduled test for this test type. You cannot schedule another test until the existing one is completed or canceled.", "Active Scheduled Test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmSechduleTest frm = new frmSechduleTest(_LocalDrivingLicenseID, _TestType);

            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);   



        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value; 

            frmSechduleTest frm = new frmSechduleTest(_LocalDrivingLicenseID, _TestType, TestAppointmentID);
            frm.ShowDialog();

            frmListTestAppointments_Load(null, null);



        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
         
            int AppointmentID=(int)dgvLicenseTestAppointments.CurrentRow.Cells [0].Value;

            frmTakeTest frm = new frmTakeTest(AppointmentID, _TestType);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);


        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
