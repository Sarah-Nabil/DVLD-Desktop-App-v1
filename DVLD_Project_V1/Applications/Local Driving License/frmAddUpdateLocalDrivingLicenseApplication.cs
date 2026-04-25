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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD_Project_V1.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _SelectedPersonID = -1;

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;  
        }

        public frmAddUpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _LocalDrivingLicenseApplicationID=LocalDrivingLicenseApplicationID; 
        }

        private void _FillLicenseClassInComboBox()
        {
            DataTable dtLicenseClasses=clsLicenseClass.GetAllLicenseClasses();
            foreach(DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);

            }

        }

        private void _RefreshDefaultValues()
        {
            _FillLicenseClassInComboBox();
            if(_Mode==enMode.AddNew)
            {
                lblTitle.Text = "New Local Driving License Application ";
                this.Text= lblTitle.Text;

                ctrlPersonCardWithFilter1.FilterFocus();
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();

                 tpApplicationInfo.Enabled = false;


                cbLicenseClass.SelectedIndex = 2;
                lblApplicationDate.Text = DateTime.Now.ToString();
                lblFees.Text =clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees.ToString();
                lblCreatedByUser.Text =clsGlobal.CurrentUser.UserName;


            }
            else
            {


                lblTitle.Text = "Update Local Driving License Application ";
                this.Text = lblTitle.Text;

                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;    


            }




        }
        private void _LoadInfo()
        {
           ctrlPersonCardWithFilter1.FilterEnabled = false;
            _LocalDrivingLicenseApplication=clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication==null)
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseApplicationID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicantPersonID);   
            lblLocalDrivingLicebseApplicationID.Text=_LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();   
            lblApplicationDate.Text=clsFormate.DateToShort( _LocalDrivingLicenseApplication.ApplicationDate);
            lblCreatedByUser.Text=clsGlobal.CurrentUser.UserName;
            lblFees.Text=_LocalDrivingLicenseApplication.PaidFees.ToString();
            cbLicenseClass.SelectedIndex =cbLicenseClass.FindString( clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName);


        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _RefreshDefaultValues();
           if(_Mode == enMode.Update)
            {
                _LoadInfo();
            }
        }
        private void btnApplicationInfoNext_Click(object sender, EventArgs e)
        {
            if(_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];
                return;
            }

            if(ctrlPersonCardWithFilter1.PersonID!=-1)
            {

                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];

            }
            else
            {

                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
            }


        }

      
        private void btnSave_Click(object sender, EventArgs e)
        {

            int LicenseClassID = clsLicenseClass.Find(cbLicenseClass.Text).LicenseClassID;
           
            int ActiveApplicationID=clsApplication.GetActiveApplicationIDForLicenseClass(_SelectedPersonID,clsApplication.enApplicationType.NewDrivingLicense,LicenseClassID);

            if(ActiveApplicationID!=-1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;

            }



            _LocalDrivingLicenseApplication.ApplicantPersonID=ctrlPersonCardWithFilter1.PersonID;
            _LocalDrivingLicenseApplication.ApplicationDate=DateTime.Now;
            _LocalDrivingLicenseApplication.ApplicationTypeID = 1;
            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;  
            _LocalDrivingLicenseApplication.PaidFees=Convert.ToSingle(lblFees.Text);
            _LocalDrivingLicenseApplication.CreatedByUserID=clsGlobal.CurrentUser.UserID;
            _LocalDrivingLicenseApplication.LicenseClassID=LicenseClassID;

            if(_LocalDrivingLicenseApplication.Save())
            {
                lblLocalDrivingLicebseApplicationID.Text=_LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                _Mode = enMode.Update;
                lblTitle.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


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

        private void frmAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }
    }
}
