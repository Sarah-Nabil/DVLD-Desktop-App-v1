using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsQuestions
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int QuestionID { get; set; }
        public int LicenseClassID { get; set; }
        public string QuestionText { get; set; }
        public int CorrectChoiceID { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedByUserID { get; set; }

        public clsQuestions()
        {
        }

        public clsQuestions(int questionID, int licenseClassID,
                            string questionText, int correctChoiceID,
                            DateTime createdAt, int createdByUserID)
        {
            QuestionID = questionID;
            LicenseClassID = licenseClassID;
            QuestionText = questionText;
            CorrectChoiceID = correctChoiceID;
            CreatedAt = createdAt;
            CreatedByUserID = createdByUserID;
        }

        public static DataTable GetAll()
        {
            return clsQuestionData.GetAll();
        }

        private bool _AddQuestion()
        {
            QuestionID = clsQuestionData.AddQuestion(
                LicenseClassID,
                QuestionText,
   
                CreatedAt,
                CreatedByUserID);

            return (QuestionID > 0);

        }

        private bool _UpdateQuestion()
        {
            return clsQuestionData.UpdateQuestion(
                QuestionID,
                LicenseClassID,
                QuestionText,
                CorrectChoiceID,
                CreatedAt,
                CreatedByUserID);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddQuestion())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateQuestion();

            }

            return false;

        }

        public static clsQuestions GetByID(int id)
        {
            int licenseClassID = 0;
            string questionText = "";
            int correctChoiceID = 0;
            DateTime createdAt = DateTime.Now;
            int createdByUserID = 0;

            bool isFound = clsQuestionData.GetByID(
                id,
                ref licenseClassID,
                ref questionText,
                ref correctChoiceID,
                ref createdAt,
                ref createdByUserID);

            if (!isFound)
                return null;

            return new clsQuestions(
                id,
                licenseClassID,
                questionText,
                correctChoiceID,
                createdAt,
                createdByUserID);
        }


        public DataTable GetAllChoices()
        {

            return clsQuestionChoiceData.GetAllByQuestionID(QuestionID);   
        }



        public static bool DeletedQuestion(int questionID)
        {
            return clsQuestionData.DeleteQuestion(questionID);
        }



        public static DataTable GetRandomQuestions(int LicenseClassID)
        {
            return clsQuestionData.GetRandomQuestions(LicenseClassID);  
        }





    }
}