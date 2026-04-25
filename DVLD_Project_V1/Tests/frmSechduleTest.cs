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

namespace DVLD_Project_V1.Tests
{
    public partial class frmSechduleTest : Form
    {

        private int _LocalDrivingLicenseID = -1;    
        private clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;
        private int _AppointmentID = -1;

        public frmSechduleTest(int LocalDrivingLicenseID,clsTestType.enTestType TestTypeID,int AppointmentID=-1)
        {
            InitializeComponent();
            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _TestType = TestTypeID;
            _AppointmentID = AppointmentID; 

        }

        private void frmSechduleTest_Load(object sender, EventArgs e)
        {
            ctrlScheudleTest1.TestType = _TestType;
            ctrlScheudleTest1.LoadInfo(_LocalDrivingLicenseID, _AppointmentID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
