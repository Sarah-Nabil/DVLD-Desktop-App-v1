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

namespace DVLD_Project_V1.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;
        protected virtual void  PersonSelected(int personId)
        {
            Action<int>handler=OnPersonSelected;
            if(handler != null )
            {
                handler(personId);
            }

        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }
        private bool _ShowAddPerson= true;
        public bool ShowAddPerson
        {
            get
            {
              return _ShowAddPerson; 
            }


            set
            {
                _ShowAddPerson = value;
                btnAddNewPerson.Enabled = _ShowAddPerson;

            }


        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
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


        private int _PersonID = -1;
        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }

        public clsPerson Person
        {
            get { return ctrlPersonCard1.SelectedPersonInfo;}
        }


        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text=PersonID.ToString();
          ctrlPersonCard1.LoadPersonInfo(PersonID); 
        }

      
        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

     
        private void FindNow()
        {
            switch(cbFilterBy.Text)
            {
                case "Person ID":
                    ctrlPersonCard1.LoadPersonInfo(int.Parse(txtFilterValue.Text));
                    break;

                case "National No":
                    ctrlPersonCard1.LoadPersonInfo(txtFilterValue.Text); 
                    break;

                    default:
                    break;
            }

            if(OnPersonSelected != null&&FilterEnabled)
            {
                PersonSelected(ctrlPersonCard1.PersonID);
            }




        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtFilterValue.Text=="")
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }


            FindNow();



        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frmAdd = new frmAddUpdatePerson();
            frmAdd.DataBack += DataBack;
            frmAdd.ShowDialog();
        }


        private void DataBack(object sender, int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);

        }
        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar ==(char)13)
            {
                btnFind.PerformClick();
            }

            if(cbFilterBy.Text== "Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

    }
}
