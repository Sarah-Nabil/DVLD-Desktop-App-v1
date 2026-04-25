using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsQuizResultData
    {

        public static int Add(int TestAppointmentID, int LicenseClassSettingID,
                              DateTime StartDate, DateTime EndDate, int TotalQuestions, int CorrectAnswers, bool Passed, DateTime CreatedAt)
        {
            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO QuizResults (TestAppointmentID, LicenseClassSettingID, StartDate, EndDate, TotalQuestions, CorrectAnswers, Passed, CreatedAt)
                             VALUES (@TestAppointmentID, @LicenseClassSettingID, @StartDate, @EndDate, @TotalQuestions, @CorrectAnswers, @Passed, @CreatedAt);

                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@LicenseClassSettingID", LicenseClassSettingID);
            command.Parameters.AddWithValue("@StartDate", StartDate);
            command.Parameters.AddWithValue("@EndDate", EndDate);
            command.Parameters.AddWithValue("@TotalQuestions", TotalQuestions);
            command.Parameters.AddWithValue("@CorrectAnswers", CorrectAnswers);
            command.Parameters.AddWithValue("@Passed", Passed);
            command.Parameters.AddWithValue("@CreatedAt", CreatedAt);

            try
            {
                connection.Open();

              object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ID = insertedID;
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }

            return ID;



        }





















































    }
}
