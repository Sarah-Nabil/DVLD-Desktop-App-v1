using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsLicenseClassSettingsData
    {




        public static bool GetByLicenseClassID(int licenseClassID, ref int ID, ref int durationInMinutes, ref int numberOfQuestions, ref decimal passPercentage)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * FROM LicenseClassSettings 
                 
                     WHERE LicenseClassID = @LicenseClassID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ID =(int) reader["ID"];
                    durationInMinutes = (int)reader["DurationMinutes"];
                    numberOfQuestions = (int)reader["NumberOfQuestions"];
                    passPercentage = (int)reader["PassPercentage"];


                    //ID = Convert.ToInt32(reader["ID"]);
                    //durationInMinutes = Convert.ToInt32(reader["DurationMinutes"]);
                    //numberOfQuestions = Convert.ToInt32(reader["NumberOfQuestions"]);
                    //passPercentage = Convert.ToDecimal(reader["PassPercentage"]);


                    isFound = true;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                isFound=false;  
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT ID, LicenseClassID, NumberOfQuestions, DurationMinutes, PassPercentage
                            FROM LicenseClassSettings";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                dt.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }

            return dt;
        }





    }
}
