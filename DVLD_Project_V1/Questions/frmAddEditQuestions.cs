using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.Questions.Choices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsTestType;

namespace DVLD_Project_V1.Questions
{
    public partial class frmAddEditQuestions : Form
    {

        public enum enMode { Add = 0, Update = 1 };
        private enMode _Mode=enMode.Add;
        private int _QuestionID = -1;   
        private clsQuestions _Question;
        public frmAddEditQuestions()
        {
            InitializeComponent();
            _Mode = enMode.Add;   
            _Question = new clsQuestions(); 
        }
        public frmAddEditQuestions(int QuestionID)
        {
            InitializeComponent();
            _Question = clsQuestions.GetByID(QuestionID);
            if (_Question == null)
            {
                MessageBox.Show("Question not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            _QuestionID = QuestionID;
           
            _Mode = enMode.Update;
        }


        private void _LoadComboBox()
        {
            DataTable dt = clsLicenseClass.GetAllLicenseClasses();

            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";
            cbLicenseClass.DataSource = dt;
        }

        private void _LoadChoices()
        {

            DataTable dt = _Question.GetAllChoices();

            cbCorrectChoice.DataSource = dt;
            cbCorrectChoice.DisplayMember = "ChoiceText";
            cbCorrectChoice.ValueMember = "ChoiceID";

            cbCorrectChoice.SelectedValue = _Question.CorrectChoiceID;


            dgvChoicesList.DataSource = dt;

            dgvChoicesList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            lblChoicesCount.Text = dt.Rows.Count.ToString();
           

            if (dgvChoicesList.Rows.Count > 0 )
            {
                cbCorrectChoice.Enabled = true; 
            }




        }

        private void _LoadQuestions()
        {
            lblQuestionID.Text=_Question.QuestionID.ToString();
            cbLicenseClass.SelectedValue = _Question.LicenseClassID;
           txtQuestionText.Text = _Question.QuestionText.ToString();
           lblCreatedAt.Text = _Question.CreatedAt.ToString();  
            lblCreatedByUserID.Text = _Question.CreatedByUserID.ToString();



        }

        private void _ChangFormTitle()
        {
            this.Text = "Edit Question";
            cbCorrectChoice.Enabled = true;    
            btnAddChoices.Enabled = true;

        }
        private void frmAddEditQuestions_Load(object sender, EventArgs e)
        {
            _LoadComboBox();
            cbCorrectChoice.Enabled = false; 
            if (_Mode == enMode.Update)
            {
                _ChangFormTitle();   
                _LoadChoices();
                _LoadQuestions();   
            }
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();   

        }

        private void Save_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Question cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //ضبط Mode للكائن _Question أولًا:
            _Question.Mode = (_Mode == enMode.Add) ? clsQuestions.enMode.AddNew : clsQuestions.enMode.Update;

            //التعيينات الخاصة بالعملية (Add/Update):
            if (_Mode== enMode.Add)
            {
                _Question.CreatedAt = DateTime.Now;
                _Question.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            }
            else if (_Mode == enMode.Update)
            {
                _Question.CorrectChoiceID = Convert.ToInt32(cbCorrectChoice.SelectedValue);
            }

            //التعيينات العامة:

            _Question.QuestionText = txtQuestionText.Text;
            _Question.LicenseClassID = Convert.ToInt32(cbLicenseClass.SelectedValue);




         
        

            // إذا المستخدم اختار إجابة صحيحة، خزّنها
            if (cbCorrectChoice.SelectedValue != null)
            {
                _Question.CorrectChoiceID = Convert.ToInt32(cbCorrectChoice.SelectedValue);
            }




         //   _Question.Mode = (_Mode == enMode.Add) ? clsQuestions.enMode.AddNew : clsQuestions.enMode.Update;


            if (_Question.Save())
            {
                _QuestionID = _Question.QuestionID;
                lblQuestionID.Text = _QuestionID.ToString();
                lblCreatedAt.Text = _Question.CreatedAt.ToString();
                lblCreatedByUserID.Text = clsGlobal.CurrentUser.UserName;

                _ChangFormTitle();   // غير عنوان الفورم لو السؤال اتخزن لأول مرة
                _Mode = enMode.Update;  // بعد الحفظ، الوضع يبقى Update

                MessageBox.Show("Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            else
            {
                MessageBox.Show("Save Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
            
        private void QuestionText_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtQuestionText.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtQuestionText, "This field can't be empty!");
            }
            else
            {
                errorProvider1.SetError(txtQuestionText, "");
            }
        }

        private void btnAddChoices_Click(object sender, EventArgs e)
        {
             frmAddEditChoices frm = new frmAddEditChoices(_Question.QuestionID); 
            frm.ShowDialog();
            _LoadChoices();




        }

        private void ShowChoiceDetails_Click(object sender, EventArgs e)
        {
            if (dgvChoicesList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a choice first.","Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string choiceText =(string) dgvChoicesList.CurrentRow.Cells[2].Value;

            MessageBox.Show(choiceText,"Choice Details",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void AddChoice_Click(object sender, EventArgs e)
        {
            frmAddEditChoices frm = new frmAddEditChoices(_Question.QuestionID);
            frm.ShowDialog();
            _LoadChoices();

        }

        private void EditChoice_Click(object sender, EventArgs e)
        {
            int choiceID = (int)dgvChoicesList.CurrentRow.Cells[0].Value;

            frmAddEditChoices form = new frmAddEditChoices(_QuestionID, choiceID);
            form.ShowDialog();
            _LoadChoices();
        }

        private void DeleteChoice_Click(object sender, EventArgs e)
        {

            int choiceID = (int)dgvChoicesList.CurrentRow.Cells[0].Value;

            if (dgvChoicesList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a choice first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           

            // 2️⃣ منع حذف الإجابة الصحيحة
            if (choiceID == _Question.CorrectChoiceID)
            {
                MessageBox.Show("You cannot delete the correct answer!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (MessageBox.Show("Are you sure you want to delete this choice?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            {

              

                if (clsQuestionChoice.DeleteByChoiceID(choiceID))
                {
                    MessageBox.Show("Choice deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadChoices();


                }
                else
                {

                    MessageBox.Show("Failed to delete the choice.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }








            }
          
        }

        private void dgvChoicesList_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvChoicesList.SelectedRows.Count > 0)
            {
                btnEditChoice.Enabled = true;
                btnDeleteChoice.Enabled = true;
            }
            else
            {
                btnEditChoice.Enabled = false;
                btnDeleteChoice.Enabled = false;
            }
        }
    }
}
