using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicenseClassSettings
    {
        public int ID { get; private set; }
        public int LicenseClassID { get; private set; }
        public int DurationMinutes { get; set; }
        public int NumberOfQuestions { get; set; }
        public decimal PassPercentage { get; set; }

        private clsLicenseClassSettings(int id, int licenseClassID, int durationInMinutes, int numberOfQuestions, decimal passPercentage)
        {
            this.ID = id;
            this.LicenseClassID = licenseClassID;
            this.DurationMinutes = durationInMinutes;
            this.NumberOfQuestions = numberOfQuestions;
            this.PassPercentage = passPercentage;
        }

        public static DataTable GetAll()
        {
            return clsLicenseClassSettingsData.GetAll();
        }
        public static clsLicenseClassSettings GetByID(int licenseClassID)
        {
            int ID=0,durationInMinutes = 0, numberOfQuestions = 0;
            decimal passPercentage = 0m;

            if (clsLicenseClassSettingsData.GetByLicenseClassID( licenseClassID,ref ID, ref durationInMinutes, ref numberOfQuestions, ref passPercentage))
            {
                return new clsLicenseClassSettings(ID, licenseClassID, durationInMinutes, numberOfQuestions, passPercentage);
            }

            return null;
        }
        //private bool Update()
        //{
        //    return WrittenTestTypeDAL.Update(ID, DurationInMinutes, NumberOfQuestions, PassPercentage);
        //}
        //public bool Save()
        //{
        //    return ID < 1 ? false : Update();
        //}
        //public int GetQuestionsCount()
        //{
        //    return QuestionDAL.GetQuestionsCountByWrittenTestTypeID(ID);
        //}
































    }
}
