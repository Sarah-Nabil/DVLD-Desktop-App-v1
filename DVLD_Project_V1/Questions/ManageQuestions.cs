using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Questions
{
    public partial class frmManageQuestions : Form
    {
        private DataTable _dtQuestions;
        public frmManageQuestions()
        {
            InitializeComponent();
        }
        private void _ResetQuestions()
        {
            _dtQuestions = clsQuestions.GetAll();
            dgvQuestions.DataSource = _dtQuestions;
            dgvQuestions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

           
            lblRecordCount.Text=_dtQuestions.Rows.Count.ToString(); 
           
        }
        private void ManageQuestions_Load(object sender, EventArgs e)
        {

            cbFilterBy.SelectedIndex = 0;
            _ResetQuestions();



            if (dgvQuestions.Rows.Count > 0)
            {

                dgvQuestions.Columns[0].HeaderText = "Question ID";

                dgvQuestions.Columns[1].HeaderText = "License Class ";

                dgvQuestions.Columns[2].HeaderText = "Question Text";   

                dgvQuestions.Columns[3].HeaderText = "Answer";

                dgvQuestions.Columns[4].HeaderText = "Created At";

                dgvQuestions.Columns[5].HeaderText = "Created By UserID";
                

            }

         
        }


        private void btnAddEditQuestions_Click(object sender, EventArgs e)
        {
            frmAddEditQuestions frm=new frmAddEditQuestions();
            frm.ShowDialog();
            _ResetQuestions();
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbFilterBy.Text == "LicenseClassType")
            {
                cbLicenseClassList.Visible = true;
                cbLicenseClassList.Focus();
                cbLicenseClassList.SelectedIndex = 0;
                txtFilterValue.Visible = false;

            }
            else
            {

                txtFilterValue.Visible = (cbFilterBy.Text != "None");
                cbLicenseClassList.Visible = false;

                if (cbFilterBy.Text == "None")
                {
                    txtFilterValue.Enabled = false;
                }
                else
                {
                    txtFilterValue.Enabled = true;
                    txtFilterValue.Focus();
                    txtFilterValue.Text = "";
                }


            }


        }

        private void cbLicenseClassList_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "ClassName";
            string FilterValue = cbLicenseClassList.Text;


         
            if (FilterValue == "All")
            {
                _dtQuestions.DefaultView.RowFilter = "";
            }
            else
            {
                //البرنامج هيقارن  ال
                //"ClassName"
                //مع النص الموجود في الـ 
                //"ComboBox"
               

                _dtQuestions.DefaultView.RowFilter = string.Format("{0} = '{1}'", FilterColumn, FilterValue);
            }

            lblRecordCount.Text = _dtQuestions.Rows.Count.ToString();
            




        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {


            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "QuestionID":
                    FilterColumn = "QuestionID";
                    break;

                case "LicenseClassType":
                    
                        FilterColumn = "ClassName";
                        break;
                    
                    

                case "CreatedByUserID":
                    FilterColumn = "CreatedByUserID";
                    break;

              

                default:
                    FilterColumn = "None";
                    break;
            }


            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtQuestions.DefaultView.RowFilter = "";
                lblRecordCount.Text = _dtQuestions.Rows.Count.ToString();
               
                return;
            }



            _dtQuestions.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordCount.Text = _dtQuestions.Rows.Count.ToString();

          


        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "QuestionID"|| cbFilterBy.Text == "CreatedByUserID")
            {
                // Allow only digits and control characters (like backspace)
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);

            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   

        }

        private void ShowQuestionDetails_Click(object sender, EventArgs e)
        {
            if (dgvQuestions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a question first.");
                return;
            }

            string QuestionText = (string)dgvQuestions.CurrentRow.Cells[2].Value;

            MessageBox.Show(QuestionText, "Choice Details");
        }

        private void AddQuestion_Click(object sender, EventArgs e)
        {
            frmAddEditQuestions frmAddEditQuestions = new frmAddEditQuestions();
            frmAddEditQuestions.ShowDialog();
            ManageQuestions_Load(null, null);
        }

        private void EditQuestion_Click(object sender, EventArgs e)
        {
            int QuestionID = (int)dgvQuestions.CurrentRow.Cells[0].Value;
            frmAddEditQuestions frmAddEditQuestions = new frmAddEditQuestions(QuestionID);
            frmAddEditQuestions.ShowDialog();
            ManageQuestions_Load(null, null);
        }

        private void DeleteQuestion_Click(object sender, EventArgs e)
        {
            
         

            if (MessageBox.Show("Are you sure you want to delete this question?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) 
            {
                int QuestionID = (int)dgvQuestions.CurrentRow.Cells[0].Value;


                clsQuestionChoice.DeleteByQuestionID(QuestionID);

                if (clsQuestions.DeletedQuestion(QuestionID))
                {

                        MessageBox.Show("Question deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                         _ResetQuestions();
                        //ManageQuestions_Load(null, null);

                }
                else
                {

                    MessageBox.Show("Failed to delete the Question.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }


          
        }


    }
}
