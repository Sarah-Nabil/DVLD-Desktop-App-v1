using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Licenses.International_Licenses
{
    public partial class frmShowInternationalLicenseInfo : Form
    {
        private int _internationalLicenseId;
        public frmShowInternationalLicenseInfo(int internationalLicenseId)
        {
            InitializeComponent();
            _internationalLicenseId = internationalLicenseId;
        }

        private void frmShowInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlInternationalLicensesInfo1.LoadInternationalLicenseInfo(_internationalLicenseId);
        }

     
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
