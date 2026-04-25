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

namespace DVLD_Project_V1.Questions
{
    public partial class frmResults : Form
    {
        private frmQuiz.Result _Result;

        public bool PassedResult;

        public frmResults(frmQuiz.Result result)
        {
            
            InitializeComponent();

            _Result = result;

            PassedResult = result.Passed;


        }


        private void InitializeResult()
        {

            if (_Result.TimeOut)
            {
                lblResult.Text = "Time's Up! You Failed!";
                lblResult.ForeColor = Color.Red;
                return;
            }


            if (_Result.Passed)
            {
                lblResult.Text = "You Passed!";
                lblResult.ForeColor = Color.Green;
              
            }
            else
            {
                lblResult.Text = "You Failed!";
                lblResult.ForeColor = Color.Red;
            }
        }
        private void InitializeScore()
        {
            lblScore.Text = $"Score: {_Result.CorrectAnswers} / {_Result.TotalQuestions} ({_Result.Score}%)";
        }
        private void InitializeStartedAt()
        {
            lblStartedAt.Text = _Result.StartedAt.ToString("dd/MM/yyyy h:mm tt");
            
        }


        private void InitializeHeader()
        {

            InitializeResult();
            InitializeScore();
            InitializeStartedAt();
        }


        private void InitializeSummary()
        {
            lblCorrectAnswers.Text = _Result.CorrectAnswers.ToString();
            lblWrongAnswers.Text =_Result.WrongAnswers.ToString();
            lblTotalQuestions.Text = _Result.TotalQuestions.ToString();
          

            if (_Result.TimeOut)
                lblTimeTaken.Text = "Time Expired";
            else
                lblTimeTaken.Text = _Result.TimeElapsed.ToString(@"mm\:ss");



        }





        private void frmResults_Load(object sender, EventArgs e)
        {
           

            InitializeHeader();
            InitializeSummary();

        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    
    }
}
