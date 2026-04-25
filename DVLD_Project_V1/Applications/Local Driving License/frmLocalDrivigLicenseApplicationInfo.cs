using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Applications.Local_Driving_License
{
    public partial class frmLocalDrivigLicenseApplicationInfo : Form
    {
        private int _localDrivingApplicationID = -1;
        public frmLocalDrivigLicenseApplicationInfo(int localDrivingApplicationID)
        {
            InitializeComponent();
            _localDrivingApplicationID = localDrivingApplicationID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void frmLocalDrivigLicenseApplicationInfo_Load(object sender, EventArgs e)
        {
            ctrlLocalDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingApplicationID(_localDrivingApplicationID);
        }
    }
}
