using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsQuizResult
    {

        public int ID { get; private set; }
        public int TestAppointmentID { get; set; }
        public int LicenseClassSettingID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public bool Passed { get; set; }
        public DateTime CreatedAt { get; set; }

        public clsQuizResult()
        {

        }
   
        private bool Add()
        {
            this.ID = clsQuizResultData.Add(this.TestAppointmentID, this.LicenseClassSettingID, this.StartDate, this.EndDate,
                                          this.TotalQuestions, this.CorrectAnswers, this.Passed, this.CreatedAt);

            return (this.ID != -1);

        }
        public bool Save()
        {
           return Add();    
        }









































    }
}
