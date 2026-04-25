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
    public partial class ctrlUserCardWithFilter : UserControl
    {
        public event Action<int> OnUserSelected;
        protected virtual void UserSelected(int UserID)
        {
            Action <int>handler= OnUserSelected;
            if(handler != null)
            {
                handler(UserID);
            }
        }
        public ctrlUserCardWithFilter()
        {
            InitializeComponent();
        }

        private bool _FilterEnabled = true;
        public bool FilterEbabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }

        }

        public int UserID
        {
            get { return ctrlUserCardInfo1.UserID; }    
        }
        private void _FindNow()
        {
            if(cbFilterBy.Text=="Person ID")
            {
                ctrlUserCardInfo1.LoadUserInfo(int.Parse(txtFilterValue.Text));

            }

            if(OnUserSelected!=null&&FilterEbabled)
            {
                UserSelected(ctrlUserCardInfo1.UserID);
            }


        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            if(txtFilterValue.Text=="")
            {
                MessageBox.Show("This Field Cant be blank !","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FindNow();  


        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar==(char)13)
            {
                btnFind.PerformClick();
            }

            if(cbFilterBy.Text=="Person ID")
            {
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }
        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

        private void ctrlUserCardInfo1_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
        }
    }
}
