using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsQuestionChoice
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ChoiceID { get; set; }    
         public int QuestionID { get; set; }
        public string ChoiceText { get; set; }
         public int DisplayOrder { get; set; }  
        public DateTime CreatedAt { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUser { get; }
        public clsQuestionChoice()
        {
            // Default constructor
        }




        private clsQuestionChoice(int ChoiceID, int QuestionID, string ChoiceText, int DisplayOrder,DateTime CreatedAt,int CreatedByUserID)
        {
            this.ChoiceID = ChoiceID;  
            this.QuestionID = QuestionID;
            this.ChoiceText = ChoiceText;
            this.DisplayOrder = DisplayOrder;
            this.CreatedAt = CreatedAt;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUser = clsUser.Find(CreatedByUserID);
            this.Mode = enMode.Update;
        }

        public static DataTable GetChoicesByQuestionID(int QuestionID)
        {
            return clsQuestionChoiceData.GetAllByQuestionID(QuestionID);
        }

        public static clsQuestionChoice GetByChoiceID(int ChoiceID)
        {
            string ChoiceText = "";
            DateTime CreatedAt=DateTime.Now;
            int QuestionID=-1, DisplayOrder=-1, CreatedByUserID = -1;


            if(clsQuestionChoiceData.GetByChoiceID(ChoiceID,ref QuestionID,ref ChoiceText,ref DisplayOrder,ref CreatedAt,ref CreatedByUserID))
            {
                return new clsQuestionChoice(ChoiceID,QuestionID,ChoiceText,DisplayOrder,CreatedAt,CreatedByUserID);
            }

            return null;


        }

        private bool _Add()
        {
             this.ChoiceID = clsQuestionChoiceData.AddNewChoice(QuestionID, ChoiceText, DisplayOrder, CreatedAt, CreatedByUserID);
            return (ChoiceID != -1);


        }



        private bool _Update()
        {
          return  clsQuestionChoiceData.UpdateChoice(ChoiceID, ChoiceText, DisplayOrder);
         
        }



        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if(_Add())
                    {
                        Mode = enMode.Update;
                        return true;

                    }
                    else
                    {
                        return false;
                    }

                    case enMode.Update:
                    return _Update();

            }
            return false;

         }



        public static bool DeleteByChoiceID (int ChoiceID)
        {
            return clsQuestionChoiceData.DeleteChoiceByChoiceID(ChoiceID);

        }


        public static bool DeleteByQuestionID(int QuestionID)
        {
            return clsQuestionChoiceData.DeleteChoicesByQuestionID(QuestionID);

        }




    }
}
