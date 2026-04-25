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

namespace DVLD_Project_V1.Users
{
    public partial class frmListUsers : Form
    {
        private DataTable _dtAllUsers;
        public frmListUsers()
        {
            InitializeComponent();
        }

        private void _RefreshUserList()
        {
            _dtAllUsers=clsUser.GetAllUsers();
            dgvAllUsers.DataSource = _dtAllUsers;
            dgvAllUsers.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            lblNumOfRecords.Text=dgvAllUsers.Rows.Count.ToString();



        }
        private void frmListUsers_Load(object sender, EventArgs e)
        {
            _RefreshUserList();
         

            cbFilter.SelectedIndex = 0; 
            

            if(dgvAllUsers.Rows.Count > 0)
            {

                dgvAllUsers.Columns[0].HeaderText = "User ID";
                //dgvAllUsers.Columns[0].Width = 110;

                dgvAllUsers.Columns[1].HeaderText = "Person ID";
              //  dgvAllUsers.Columns[1].Width = 120;

                dgvAllUsers.Columns[2].HeaderText = "Full Name";
              //  dgvAllUsers.Columns[2].Width = 350;

                dgvAllUsers.Columns[3].HeaderText = "User Name";
              //  dgvAllUsers.Columns[3].Width = 120;

                dgvAllUsers.Columns[4].HeaderText = "Is Active";
               // dgvAllUsers.Columns[4].Width = 120;

                dgvAllUsers.Columns[5].HeaderText = "Permissions";
              //  dgvAllUsers.Columns[5].Width = 120;

            }


        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.Text=="Is Active")
            {
                txtFilterValue.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus(); 
                cbIsActive.SelectedIndex = 0;   
            }
            else
            {
                cbIsActive.Visible = false;
                txtFilterValue.Visible = (cbFilter.Text != "None");
                txtFilterValue.Focus();
                txtFilterValue.Text = "";

            }


        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;
            switch(FilterValue)
            {
                case "All":
                   break;

                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;

            }


            if(FilterValue=="All")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
               
            }
            else
            {
                _dtAllUsers.DefaultView.RowFilter=string.Format("[{0}] = {1}",FilterColumn,FilterValue);
            }

           lblNumOfRecords.Text=dgvAllUsers.Rows.Count.ToString();  



        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch(cbFilter.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "UserName":
                    FilterColumn = "UserName";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                    
                    default:
                    FilterColumn = "None";
                    break;

            }


            if(txtFilterValue.Text==""  ||  FilterColumn== "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblNumOfRecords.Text = dgvAllUsers.Rows.Count.ToString();
                return;
            }


            if(FilterColumn=="UserID"||FilterColumn=="PersonID")
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());



            lblNumOfRecords.Text = dgvAllUsers.Rows.Count.ToString();

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm=new frmAddUpdateUser();
            frm.ShowDialog();
            frmListUsers_Load(null,null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void showDetailsStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvAllUsers.CurrentRow.Cells[0].Value;
            frmShowUserInfo frm=new frmShowUserInfo(UserID  );  
            frm.ShowDialog();
        }

        private void addNewUserStripMenuItem_Click(object sender, EventArgs e)
        {

            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            frmListUsers_Load(null, null);
        }

        private void editStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID=(int)dgvAllUsers.CurrentRow.Cells[0].Value;
            frmAddUpdateUser frm = new frmAddUpdateUser(UserID);
            frm.ShowDialog();
            frmListUsers_Load(null, null);
        }

        private void deleteStripMenuItem4_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvAllUsers.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are You Sure You Want To Delete This User [ " + UserID.ToString() + "]", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if(clsUser.DeleteUser(UserID))
                {
                    MessageBox.Show("User has been deleted successfully","Deleted",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    frmListUsers_Load(null,null);

                }
                else
                {
                    MessageBox.Show("User is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
            }

        }

        private void changePasswordStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvAllUsers.CurrentRow.Cells[0].Value;
            frmChangPassword frm = new frmChangPassword(UserID);
            frm.ShowDialog();
            frmListUsers_Load(null, null);

        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Iplemented Yet", "Not Iplemented", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void phoneCallStripMenuItem_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Not Iplemented Yet", "Not Iplemented", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }



        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if(cbFilter.Text=="Person ID"||cbFilter.Text=="User ID")
            {
                e.Handled=!char.IsDigit(e.KeyChar)&& !char.IsControl(e.KeyChar);
            }



        }

        
    }
}
