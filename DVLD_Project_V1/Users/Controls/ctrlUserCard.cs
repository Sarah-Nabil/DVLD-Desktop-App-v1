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

namespace DVLD_Project_V1.Users.Controls
{
    public partial class ctrlUserCard : UserControl
    {
        private int _UserID = -1;
        private clsUser _User;

        public int UserID
        {
            get { return _UserID; }
        }

        public ctrlUserCard()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValues()
        {
            ctrlPersonCard1.ResetPersonInfo();
            lblUserID.Text = "[???]";
            lblUserName.Text= "[???]";
            lblIsActive.Text= "[???]";


        }
        private void _FillUserInfo()
        {
            ctrlPersonCard1.LoadPersonInfo(_User.PersonID);
            lblUserID.Text = _User.UserName.ToString();
            lblUserName.Text =_User.UserName.ToString();   
             if(_User.IsActive)
             {
                   lblIsActive.Text = "Yes";
             }
            else
            {
                lblIsActive.Text = "No";
            }

        }


        public void LoadUserInfo(int UserID)
        {

            _UserID = UserID;   
            _User=clsUser.Find(_UserID);
            if(_User == null )
            {
               _ResetDefaultValues();
                MessageBox.Show("No User With User ID "+UserID.ToString(),"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;

            }
            _FillUserInfo();


        }

        private void ctrlPersonCard1_Load(object sender, EventArgs e)
        {

        }
    }
}
