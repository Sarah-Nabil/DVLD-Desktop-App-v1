using DVLD_Business;
using DVLD_Project_V1.People;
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
using System.IO;
using System.Runtime.InteropServices;
namespace DVLD_Project_V1.Users.Controls
{
    public partial class ctrlUserCardInfo : UserControl
    {
        private int _UserID = -1;
        private clsUser _User;
        private int _PersonID=-1;
        public int UserID
        {
            get { return _UserID; }   
        }

        public clsUser User
        {
            get { return _User; }
        }


        public ctrlUserCardInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {

            if (_User.Person.Gendor == 0)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }

            string ImagePath=_User.Person.ImagePath;
            if(ImagePath !="")
            {
                if (File.Exists(ImagePath))
                {
                    pbPersonImage.ImageLocation = ImagePath;
                }
                else
                {
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }


        }
        public void _ResetUserInfo()
        {
            _UserID = -1;   
            lblUserID.Text = "[????]";
            lblPersonID.Text = "[????]";
            lblUserName.Text = "[????]";
            lblIsActive.Text = "[????]";
            lblPermission.Text ="[????]";
           //pbPersonImage.Image=Resources.Male_512;




        }

        private void _FillUserInfo()
        {
            llEditUser.Enabled = true;
            _UserID=_User.UserID;
            lblUserID.Text=_User.UserID.ToString();
            lblPersonID.Text=_User.PersonID.ToString();
            lblUserName.Text = _User.UserName;
            lblIsActive.Text = _User.IsActive ? "Yes" : "No";
            lblPermission.Text=_User.Permissions.ToString();
            _LoadPersonImage();
        }

        public void LoadUserInfo(int PersonID)
        {
            _PersonID = PersonID;   
            _User=clsUser.FindByPersonID(PersonID); 
            if (_User == null)
            {
                _ResetUserInfo();
                MessageBox.Show("No User with PersonID = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llEditUser.Enabled=false;
                return;
            }
            _FillUserInfo();    
        }

        private void llEditUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.DataBack += LoadUserInfo_DataBack;
            frm.ShowDialog();
           
        }

        private void LoadUserInfo_DataBack(object sender ,int PersonID)
        {

            LoadUserInfo(PersonID);

        }






      
    }
}
