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

namespace DVLD_Project_V1.Tests.Test_Type
{
    public partial class frmListTestType : Form
    {
        private DataTable _dtAllTestTypes;

        public frmListTestType()
        {
            InitializeComponent();
        }
        private void _ResfreshTestTypeList()
        {

            _dtAllTestTypes=clsTestType.GetAllTestTypes();
            dgvTestTypes.DataSource= _dtAllTestTypes;
            dgvTestTypes.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            lblRecordsCount.Text=dgvTestTypes.Rows.Count.ToString();

        }

        private void frmListTestType_Load(object sender, EventArgs e)
        {
            _ResfreshTestTypeList();
            if(dgvTestTypes.Rows.Count > 0)
            {
                dgvTestTypes.Columns[0].HeaderText = "ID";
                dgvTestTypes.Columns[1].HeaderText = "Title";
                dgvTestTypes.Columns[2].HeaderText = "Description";
                dgvTestTypes.Columns[3].HeaderText = "Fees";


            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateTestType frm=new frmUpdateTestType((clsTestType.enTestType)dgvTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListTestType_Load(null,null);
        }
    }
}
