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

namespace DVLD_Project_V1.Licenses.Controls
{
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {

        public event Action<int> OnLicenseSelected;

        protected  void RaiseOnLicenseSelected(int licenseID)
        {

           Action <int> handler = OnLicenseSelected;
            if(handler != null)
            {
                handler(licenseID);
            }
        }

        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }


        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get {
                return _FilterEnabled;
            }
            set 
            { 
                _FilterEnabled = value; 
                 gbFilters.Enabled = _FilterEnabled;


            }
        }


        private int _LicenseID; 

        public int LicenseID
        {
            get
            {
               return  ctrlDriverLicenseInfo1.LicenseID;
            }
          
        }

        public clsLicense License
        {
            get
            {
                return ctrlDriverLicenseInfo1.License;
            }
        }

        public void LoadInfo(int LicenseID)
        {
            txtLicenseID.Text = LicenseID.ToString();
            ctrlDriverLicenseInfo1.LoadInfo(LicenseID);
            _LicenseID=ctrlDriverLicenseInfo1.LicenseID;
            if(OnLicenseSelected != null && FilterEnabled)
            {
                RaiseOnLicenseSelected(_LicenseID);
            }



        }

        private void btnFind_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicenseID.Focus();
                return;

            }
            _LicenseID = Convert.ToInt32( txtLicenseID.Text);
            LoadInfo(_LicenseID);   
        }

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            if(e.KeyChar == (char)Keys.Enter)
            {
                btnFind.PerformClick();
            }

        }

        private void txtLicenseID_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtLicenseID.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtLicenseID, "License ID is required!");
            }
            else
            {
                errorProvider1.SetError(txtLicenseID, "");
            }   
        }

        public void txtFocus()
        {
            txtLicenseID.Focus();
        }
    }
}
