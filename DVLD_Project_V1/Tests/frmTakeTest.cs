using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.Questions;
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
    public partial class frmTakeTest : Form
    {

        private clsTestType.enTestType _TestType;
        private int _AppointmentID;
        public frmTakeTest(int AppointmentID,clsTestType.enTestType TestType)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _TestType = TestType;
        }


        private int _TestID = -1;
        private clsTest _Test;

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
           ctrlScheduledTest1.TestTypeID=_TestType;
            ctrlScheduledTest1.LoadInfo(_AppointmentID);    

            if(ctrlScheduledTest1.TestAppointmentID==-1)
            
                btnSave.Enabled = false;
            else
               btnSave.Enabled = true;


            if(_TestType==clsTestType.enTestType.VisionTest || _TestType == clsTestType.enTestType.StreetTest)
            {
                linkLabel1.Visible = false;
                rbPass.Enabled = true;
                rbFail.Enabled = true;
                btnSave.Enabled = true;
            }
            else
            {
                linkLabel1.Visible=true;
                rbPass.Enabled = false;
                rbFail.Enabled = false;
                btnSave.Enabled = false;

            }


            _TestID = ctrlScheduledTest1.TestID;    

            if(_TestID!=-1)
            {
                _Test = clsTest.Find(_TestID);

                if (_Test.TestResult)
                    rbPass.Checked = true;
                else
                    rbFail.Checked = true;
                

                txtNotes.Text = _Test.Notes;


                lblUserMessage.Visible=true;
                rbFail.Enabled=false;
                rbPass.Enabled=false;   
            }
            else
           
                _Test = new clsTest();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the Pass/Fail results after you save?.",
                     "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No
            )
            {
                return;
            }


            _Test.TestAppointmentID =_AppointmentID;
            _Test.TestResult=rbPass.Checked;
            _Test.Notes=txtNotes.Text;
            _Test.CreatedByUserID=clsGlobal.CurrentUser.UserID;

            if(_Test.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;

            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int ID = ctrlScheduledTest1.LicenseClassID;
            frmQuiz frm=new frmQuiz(ID,_AppointmentID);
            frm.ShowDialog();


            if (frm.DialogResult == DialogResult.OK)
            {
                // نفعل الRadio Buttons وSave Button
                rbPass.Enabled = true;
                rbFail.Enabled = true;
                btnSave.Enabled = true;

                // نحدد النتيجة في RadioButtons مباشرة
                if (frm.finalResult)
                    rbPass.Checked = true;
                else
                    rbFail.Checked = true;
            }


        }
    }
}
