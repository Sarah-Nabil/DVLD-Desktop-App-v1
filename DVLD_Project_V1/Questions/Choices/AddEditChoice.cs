using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.Questions.Choices
{
    public partial class frmAddEditChoices : Form
    {

        public enum enMode { Add = 0, Update = 1 };
        private enMode _Mode = enMode.Add;
        private int _QuestionID = -1;
        private clsQuestionChoice _Choice;
        public frmAddEditChoices(int QuestionID, int ChoiceID = -1)
        {
            InitializeComponent();

            _QuestionID = QuestionID;

            if (ChoiceID == -1)
            {
                _Choice = new clsQuestionChoice();
                _Mode = enMode.Add;
            }
            else
            {
                _Choice = clsQuestionChoice.GetByChoiceID(ChoiceID); // 👈 مهم
                _Mode = enMode.Update;
            }
        }
        private void ChangeFormTitle()
        {
            if (_Mode == enMode.Add)
                this.Text = "Add New Choice";
            else
                this.Text = "Edit Choice";
        }   

        private void LoadChoiceData()
        {
            if(_Choice==null)
            {
                MessageBox.Show("Question Choice not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblChoiceID.Text = _Choice.ChoiceID.ToString();
            lblQuestionID.Text = _Choice.QuestionID.ToString();
            txtChoiceText.Text = _Choice.ChoiceText.ToString();
            DisplayOrder.Value = _Choice.DisplayOrder;
            lblCreatedAT.Text = _Choice.CreatedAt.ToString();
            CreatedBy.Text = _Choice.CreatedByUser.UserName; 

        }
        private void frmAddEditChoices_Load(object sender, EventArgs e)
        {
            if(_Mode == enMode.Update)
            {
                this.Text = "Edit Choice";
                LoadChoiceData();
            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Choice cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_Mode == enMode.Add)
            {

                _Choice.CreatedAt = DateTime.Now;
                _Choice.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                _Choice.QuestionID = _QuestionID;
            }

            _Choice.ChoiceText = txtChoiceText.Text;
            _Choice.DisplayOrder =(int) DisplayOrder.Value;


            if (_Choice.Save())
            {
               lblChoiceID.Text = _Choice.ChoiceID.ToString();
                lblQuestionID.Text = _QuestionID.ToString();
                lblCreatedAT.Text=_Choice.CreatedAt.ToString();
                lblCreatedByUserID.Text = clsGlobal.CurrentUser.UserName;
                ChangeFormTitle();
                _Mode = enMode.Update;

                MessageBox.Show("Saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Save failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtChoiceText_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChoiceText.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtChoiceText, "This field can't be empty!");
            }
            else
            {
                errorProvider1.SetError(txtChoiceText, "");
            }
        }
    }
}
