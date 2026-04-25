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

namespace DVLD_Project_V1.Applications.Application_Type
{
    public partial class frmListApplicationType : Form
    {
        private DataTable _dtList;
        private void _RefreshApplicationType()
        {
            _dtList=clsApplicationType.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtList;   
            dgvApplicationTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
            lblRecordsCount.Text=dgvApplicationTypes.Rows.Count.ToString();

        }
        public frmListApplicationType()
        {
            InitializeComponent();
        }

        private void frmListApplicationType_Load(object sender, EventArgs e)
        {
            _RefreshApplicationType();


            if(dgvApplicationTypes.Rows.Count > 0)
            {
                dgvApplicationTypes.Columns[0].HeaderText = "ID";
                dgvApplicationTypes.Columns[1].HeaderText = "Title";
                dgvApplicationTypes.Columns[2].HeaderText = "Fees";

            }

        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ID=(int)dgvApplicationTypes.CurrentRow.Cells[0].Value;
            frmEditApplicationType frm = new frmEditApplicationType(ID);
            frm.ShowDialog();
            frmListApplicationType_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
