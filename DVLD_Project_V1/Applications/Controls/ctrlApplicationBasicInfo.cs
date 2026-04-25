using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private int _ApplicationID = -1;
        private clsApplication _Application;
        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public int ApplicationID
        {
            get { return _ApplicationID; }
        }
        public void _ResetDefaultValues()
        {
            _ApplicationID = -1;

            lblApplicationID.Text = "[????]";
            lblStatus.Text = "[????]";
            lblType.Text = "[????]";
            lblFees.Text = "[????]";
            lblApplicant.Text = "[????]";
            lblDate.Text = "[????]";
            lblStatusDate.Text = "[????]";
            lblCreatedByUser.Text = "[????]";


        }

        private void _FillInfo()
        {
            _ApplicationID=_Application.ApplicationID;
            lblApplicationID.Text=_Application.ApplicationID.ToString();
            lblStatus.Text = _Application.StatusText;
            lblType.Text = _Application.ApplicationTypeInfo.Title;
            lblFees.Text = _Application.PaidFees.ToString();
            lblDate.Text = clsFormate.DateToShort(  _Application.ApplicationDate);
            lblStatusDate.Text =clsFormate.DateToShort( _Application.LastStatusDate);
            lblApplicant.Text = _Application.ApplicantFullName;
            lblCreatedByUser.Text = _Application.CreatedByUserInfo.UserName;



        }

        public void LoadInfo(int ApplicationID)
        {

            _Application=clsApplication.FindBaseApplication(ApplicationID);
            if(_Application==null)
            {
               _ResetDefaultValues();
                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            _FillInfo();


        }
        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo(_Application.ApplicantPersonID);
            frm.ShowDialog();

            LoadInfo(_ApplicationID);
        }
    }
}
