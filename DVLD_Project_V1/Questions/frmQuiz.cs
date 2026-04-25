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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DVLD_Project_V1.Questions
{
    public partial class frmQuiz : Form
    {
       private int _LicenseClassID;
        private int _TestAppointmentID; 
        private clsQuizResult _QuizResult=new clsQuizResult();
        private clsLicenseClassSettings _LicenseClassSettings;


        private DataTable _Questions;
        private int _CurrentQuestionIndex = 0;
        private int[] _userAnswers;
        public struct Result
        {
            public int Score;
            public int CorrectAnswers;
            public int WrongAnswers;
            public int TotalQuestions;
            public TimeSpan TimeElapsed;
            public bool Passed;
            public DateTime StartedAt;
            public bool TimeOut;
        }

        private Result _result;


        public bool finalResult;

        private bool _timeIsUp = false;
        public frmQuiz(int LicenseClassID,int TestAppointmentID)
        {
            InitializeComponent();
            _LicenseClassID = LicenseClassID;
            _TestAppointmentID = TestAppointmentID;
            _QuizResult.TestAppointmentID =TestAppointmentID ;  

        }
    
        
        private void frmQuiz_Load(object sender, EventArgs e)
        {

          


            _LicenseClassSettings = clsLicenseClassSettings.GetByID(_LicenseClassID);

            if (_LicenseClassSettings == null)
            {
                MessageBox.Show("Settings for this license class not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            _QuizResult.LicenseClassSettingID = _LicenseClassSettings.ID;

            _Questions = clsQuestions.GetRandomQuestions(_LicenseClassSettings.LicenseClassID);

            
            if (_Questions.Rows.Count == 0)
            {
                MessageBox.Show("There is no question fo this test!","Warn",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }


            _userAnswers = new int[_Questions.Rows.Count];

            _QuizResult.StartDate = DateTime.Now;   // وقت بداية الامتحان
            timer1.Interval = 1000;   // كل ثانية يحدث Tick
            timer1.Start();           // شغل الـ Timer



            // 3- عرض أول سؤال
            _CurrentQuestionIndex = 0;
            DisplayQuestion();



        }
        private void DisplayQuestion()
        {
            DataRow row = _Questions.Rows[_CurrentQuestionIndex];

            // تحديث النصوص في الفورم
            lblCurrentQuestion.Text = $"Question {_CurrentQuestionIndex + 1} Of {_Questions.Rows.Count}";
            lblQuestion.Text = row["QuestionText"].ToString();

            rb1.Text = row["Choice1"].ToString();
            rb1.Tag = row["ChoiceID1"];

            rb2.Text = row["Choice2"].ToString();
            rb2.Tag = row["ChoiceID2"];

            rb3.Text = row["Choice3"].ToString();
            rb3.Tag = row["ChoiceID3"];

            rb4.Text = row["Choice4"].ToString();
            rb4.Tag = row["ChoiceID4"];

            // إعادة تحديد الاختيار لو المستخدم جاوب قبل كده
            int previousAnswer = _userAnswers[_CurrentQuestionIndex];


            rb1.Checked = (previousAnswer != 0 && previousAnswer == Convert.ToInt32(rb1.Tag));
            rb2.Checked = (previousAnswer != 0 && previousAnswer == Convert.ToInt32(rb2.Tag));
            rb3.Checked = (previousAnswer != 0 && previousAnswer == Convert.ToInt32(rb3.Tag));
            rb4.Checked = (previousAnswer != 0 && previousAnswer == Convert.ToInt32(rb4.Tag));



        }


        private void timer1_Tick(object sender, EventArgs e)
        {
           

            // 1- مدة الامتحان المخصصة للفئة الحالية بالـ دقائق
            TimeSpan duration = TimeSpan.FromMinutes(_LicenseClassSettings.DurationMinutes);

            // 2- الوقت المتبقي = مدة الامتحان - الوقت اللي مضى
            TimeSpan remaining = duration - (DateTime.Now - _QuizResult.StartDate);

            // 3- لو الوقت انتهى
            if (remaining <= TimeSpan.Zero)
            {
                timer1.Stop();           // يوقف الـ Timer
                lblTimer.Text = "00:00"; // يعرض الوقت صفر
                lblTimer.ForeColor = Color.Red;
                _timeIsUp = true;
                MessageBox.Show(" Time is up! The test will be submitted automatically.", "Warn", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                EndQuiz();
            }
            else
            {
                // 4- نعرض الوقت المتبقي على الفورم
                lblTimer.Text = remaining.ToString(@"mm\:ss");
            }

            

        }



        private void SaveCurrentAnswer()
        {
            if (rb1.Checked) _userAnswers[_CurrentQuestionIndex] = Convert.ToInt32(rb1.Tag);
            else if (rb2.Checked) _userAnswers[_CurrentQuestionIndex] = Convert.ToInt32(rb2.Tag);
            else if (rb3.Checked) _userAnswers[_CurrentQuestionIndex] = Convert.ToInt32(rb3.Tag);
            else if (rb4.Checked) _userAnswers[_CurrentQuestionIndex] = Convert.ToInt32(rb4.Tag);
            else _userAnswers[_CurrentQuestionIndex] = 0;
        }


        private void CalculateCorrectAnswers()
        {
            _QuizResult.CorrectAnswers = 0; // مهم جدا

            for (int i = 0; i < _Questions.Rows.Count; i++)
            {
                int correctAnswer = Convert.ToInt32(_Questions.Rows[i]["CorrectChoiceID"]);

                if (_userAnswers[i] == correctAnswer)
                    _QuizResult.CorrectAnswers++;
            }
        }


        private bool HasCompletedAllQuestions()
        {
            for (int i = 0; i < _userAnswers.Length; i++)
            {
                if (_userAnswers[i] == 0)
                    return false; // فيه سؤال ما اتجاوبش
            }
            return true;
        }




        private bool HasPassed()
        {
            decimal percentage = (decimal)_QuizResult.CorrectAnswers * 100 / _Questions.Rows.Count;

            return percentage >= _LicenseClassSettings.PassPercentage;
        }
        private void btnNext_Click(object sender, EventArgs e)
        {

            if (_timeIsUp)
                return;
            SaveCurrentAnswer();

          
            // 2-بيأكد إننا لسه مش في آخر سؤال
            if (_CurrentQuestionIndex < _Questions.Rows.Count - 1)
            {
                //نزوّد رقم السؤال الحالي عشان ننتقل للسؤال اللي بعده.
                _CurrentQuestionIndex++;

                //نعرض السؤال الجديد على الفورم مع الاختيارات.
                DisplayQuestion(); 
            }
        }

        private void EndQuiz()
        {
            timer1.Stop();
            _QuizResult.EndDate = DateTime.Now;
            //_QuizResult.LicenseClassSettingID= _LicenseClassSettings.ID;    
            _QuizResult.TotalQuestions = _Questions.Rows.Count;
           
            CalculateCorrectAnswers();  
            _QuizResult.Passed = HasPassed();
            _QuizResult.CreatedAt = DateTime.Now;



            if (_QuizResult.Save())
            {
               


                _result.Passed = _QuizResult.Passed;
                _result.StartedAt = _QuizResult.StartDate;
                _result.CorrectAnswers = _QuizResult.CorrectAnswers;
                _result.WrongAnswers = _QuizResult.TotalQuestions - _QuizResult.CorrectAnswers;
                _result.TotalQuestions = _QuizResult.TotalQuestions;
                _result.TimeElapsed = _QuizResult.EndDate - _QuizResult.StartDate;
                _result.Score = (int)((decimal)_QuizResult.CorrectAnswers * 100 / _QuizResult.TotalQuestions);
                _result.TimeOut = _timeIsUp;
                frmResults frm = new frmResults(_result);
                this.Hide();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                  
                   finalResult = frm.PassedResult;  // دلوقتي عندك النتيجة
                                                    // هنا هنبعت النتيجة للفورم اللي فتح frmQuiz (TakeTest)



                    if (finalResult)
                        MessageBox.Show(" Congratulations! You passed the test!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show(" Unfortunately, you failed the test.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);



                }
              this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            else
            {
                MessageBox.Show("Couldn't save the quiz result. Please contact with the admin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (_timeIsUp)
                return;

            SaveCurrentAnswer();


            if (!HasCompletedAllQuestions())
            {
                MessageBox.Show("You still have some questions without answers!", "Uncompleted Questions", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Are you sure you want to submit the quiz?", "Submit Quiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            EndQuiz();

        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_timeIsUp)
                return;

            SaveCurrentAnswer();
          
            // 2- نتأكد إننا مش في أول سؤال
            if (_CurrentQuestionIndex > 0)
            {
                _CurrentQuestionIndex--;  // نرجع للسؤال السابق
                DisplayQuestion();        // عرض السؤال الجديد
            }
        }

     
    }
}
