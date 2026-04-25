using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {

        private int _LicenseID;
        private clsLicense _License;

        public int LicenseID
        {
           get { return _LicenseID; }
        }
        public clsLicense License
        {
            get { return _License; }
        }
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadImage()
        {
            if (_License.DriverInfo.PersonInfo.Gendor == 0)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if(ImagePath != "" )
                if(File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
                 else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }


        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License=clsLicense.Find(LicenseID);

            if( _License == null )
            {
                MessageBox.Show("Could't Find License ID " + _LicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;

                return;

            }

            lblClass.Text=_License.LicenseClassinfo.ClassName;
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text=_License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblIssueDate.Text=clsFormate.DateToShort(_License.IssueDate);
            lblIssueReason.Text=_License.IssueReasonText;    
            lblNotes.Text = _License.Notes==""?"No Notes":_License.Notes;
            lblIsActive.Text = _License.IsActive ? "Yes" : "NO";
            lblDateOfBirth.Text =clsFormate.DateToShort( _License.DriverInfo.PersonInfo.DateOfBirth);
            lblDriverID.Text=_License.DriverID.ToString();
            lblExpirationDate.Text = clsFormate.DateToShort(_License.ExpirationDate);
            lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";


            _LoadImage();
        }


    }
}
