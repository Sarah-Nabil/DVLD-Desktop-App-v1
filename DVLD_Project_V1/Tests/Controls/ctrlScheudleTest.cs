using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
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

namespace DVLD_Project_V1.Tests.Controls
{
    public partial class ctrlScheudleTest : UserControl
    {
        public ctrlScheudleTest()
        {
            InitializeComponent();
        }
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _mode = enMode.AddNew;

        public enum enCreationMode { FirstTime=0,RetakeTest=1 } 
        private enCreationMode _creationMode = enCreationMode.FirstTime;

        private clsTestType.enTestType _testType = clsTestType.enTestType.VisionTest;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID;

        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID;

        public clsTestType.enTestType TestType
        {
            get { return _testType; }
            set 
            {
                _testType = value; 

                switch(_testType)
                {
                    case clsTestType.enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pbTestTypeImage.Image = Resources.Vision_512;
                        break;
                    case clsTestType.enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";
                        pbTestTypeImage.Image = Resources.Written_Test_512;
                        break;
                    case clsTestType.enTestType.StreetTest:
                        gbTestType.Text = "Street Test";
                        pbTestTypeImage.Image = Resources.driving_test_512;
                        break;
                }


            }
        }

        public void LoadInfo(int LocalDrivingLicenseApplicationID, int AppointmentID=-1)
        {
            if(AppointmentID==-1)
            {
               _mode = enMode.AddNew;   
            }
            else 
            {
               _mode = enMode.Update;
            }

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;   
            _LocalDrivingLicenseApplication=clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);
            _TestAppointmentID = AppointmentID;

            if(_LocalDrivingLicenseApplication==null)
            {
                MessageBox.Show("Error loading Local Driving License Application Information,It Not Found!","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }


            if(_LocalDrivingLicenseApplication.DoesAttendTestType(_testType))
            {
                _creationMode = enCreationMode.RetakeTest;
            }
            else
            {
                _creationMode = enCreationMode.FirstTime;
            }



           if(_creationMode==enCreationMode.RetakeTest)
            {
                lblTitle.Text = "Schedule Retake Test";
                gbRetakeTestInfo.Enabled = true;
                lblRetakeTestAppID.Text = "0";
                lblRetakeAppFees.Text=clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).Fees.ToString();


            }
            else
            {
                lblTitle.Text = "Schedule Test";
                gbRetakeTestInfo.Enabled = false;
                lblRetakeTestAppID.Text = "N/A";
                lblRetakeAppFees.Text = "0";
            }


           lblLocalDrivingLicenseAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();

           // lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName; //_LocalDrivingLicenseApplication.Class
         
            if (_LocalDrivingLicenseApplication.LicenseClassInfo != null)
                lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            else
                lblDrivingClass.Text = "N/A";

            lblFullName.Text = _LocalDrivingLicenseApplication.PersonFullName;
            lblTrial.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest( _testType).ToString();


            if(_mode==enMode.AddNew)
            {

                lblFees.Text=clsTestType.Find(_testType).Fees.ToString();
                dtpTestDate.MinDate = DateTime.Now;
                lblRetakeTestAppID.Text = "N/A";
                _TestAppointment=new clsTestAppointment();
            }
            else
            {
                if(!_LoadTestAppointmentData())
                {
                    return;
                }


            }


            lblTotalFees.Text=(Convert.ToSingle(lblFees.Text)+Convert.ToSingle(lblRetakeAppFees.Text)).ToString();


            if(!_HandleActiveTestAppointmentConstraint()) { return; }



            if(!_HandleAppointmentLockedConstraint())
            {
                return ;
            }


            if (!_HandlePreviouesTestDateConstraint())
            {
                return;
            }


        }   



        private bool _LoadTestAppointmentData()
        {
            _TestAppointment=clsTestAppointment.Find(_TestAppointmentID);
            if(_TestAppointment==null)
            {

                MessageBox.Show("Error: No Appointment with ID = " + _TestAppointmentID.ToString(),
              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;



            }

            lblFees.Text=_TestAppointment.PaidFees.ToString();

           if(DateTime.Compare(DateTime.Now,_TestAppointment.AppointmentDate)<0)
            {
                dtpTestDate.MinDate= DateTime.Now;
            }
            else
            {
                dtpTestDate.MinDate=_TestAppointment.AppointmentDate;
            }


           dtpTestDate.Value=_TestAppointment.AppointmentDate;



            if(_TestAppointment.RetakeTestApplicationID==-1)
            {
                lblRetakeAppFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";



            }
            else
            {
                lblRetakeAppFees.Text = _TestAppointment.PaidFees.ToString();
                lblRetakeTestAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
                     lblTitle.Text = "Schedule Retake Test";
                gbRetakeTestInfo.Enabled = true;
            }
            return true;
        }



        private bool _HandleActiveTestAppointmentConstraint()
        {
            if(_mode==enMode.AddNew&&clsLocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_LocalDrivingLicenseApplicationID,_testType))
            {
                lblUserMessage.Text = "Person Already have an active appointment for this test";
              
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;
                return false;
            }
            return true;

        }

        private bool _HandleAppointmentLockedConstraint()
        {
            if(_TestAppointment.IsLocked)
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text= "Person already sat for the test, appointment loacked.";
                btnSave.Enabled=false;
                dtpTestDate.Enabled=false;
                return false;
            }
            else
            {
                lblUserMessage.Visible = false;


            }


            return true;


        }

        private bool _HandlePreviouesTestDateConstraint()
        {
           switch(TestType)
            {

                case clsTestType.enTestType.VisionTest:
                    lblUserMessage.Visible = false;

                  return true;

                case clsTestType.enTestType.WrittenTest:

                    if(!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest))
                    {
                        lblUserMessage.Visible = true;
                        lblUserMessage.Text = "Cannot Sechule, Vision Test should be passed first";
                        btnSave.Enabled=false;
                        dtpTestDate.Enabled = false;
                       


                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;

                    }
                    return true;


                case clsTestType.enTestType.StreetTest:

                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest))
                    {
                        lblUserMessage.Visible = true;
                        lblUserMessage.Text = "Cannot Sechule, Written Test should be passed first";
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                     


                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;

                    }
                    return true;


            }


            return true;


        }

        private bool _HandleRetakeTest()
        {
            if(_mode==enMode.AddNew&&_creationMode==enCreationMode.RetakeTest)
            {
               clsApplication Application=new clsApplication();
                Application.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees=clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).Fees;
                Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                if(!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Error creating Retake Test Application","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return false;
                }
                _TestAppointment.RetakeTestApplicationID= Application.ApplicationID;
               
            }
            return true;



        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!_HandleRetakeTest())
            {
                return;
            }

            _TestAppointment.AppointmentDate = dtpTestDate.Value;
            _TestAppointment.TestTypeID = _testType;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID    ;
            _TestAppointment.PaidFees = Convert.ToSingle(lblTotalFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            if(_TestAppointment.Save())
            {
                _mode = enMode.Update;  
                MessageBox.Show("Test Appointment Saved Successfully","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error Saving Test Appointment","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }


        }


    }
}
