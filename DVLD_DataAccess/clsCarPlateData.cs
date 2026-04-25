using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsCarPlateData
    {

        public static bool GetCarPlateByID(int PlateID, ref string PlateNumber, ref int VehicleID,
          ref DateTime IssueDate, ref string PlateStatus, ref string Notes)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM CARPLATES_View WHERE PlateID = @PlateID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlateID", PlateID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PlateNumber = (string)reader["PlateNumber"];

                    if (reader["VehicleID"] != DBNull.Value)

                        VehicleID = (int)reader["VehicleID"];
                    else
                        VehicleID = -1;

                    IssueDate = (DateTime)reader["IssueDate"];

                    PlateStatus = reader["PlateStatus"].ToString();

                    if (reader["Notes"] != DBNull.Value)
                        Notes = (string)reader["Notes"];
                    else
                        Notes = "";
                }

                reader.Close();

            }
            catch
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
        public static DataTable GetAllCarPlates()
        {
            DataTable dtCarPlates = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * FROM CARPLATES_View ORDER BY IssueDate";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

             
                    dtCarPlates.Load(reader);
                

                reader.Close();
            }
            catch
            {

            }
            finally
            {
                connection.Close();
            }

            return dtCarPlates;
        }

        public static int AddNewCarPlate(string PlateNumber, int VehicleID,
             string PlateStatus, string Notes)
        {
            //this function will return the new person id if succeeded and -1 if not.
            int PlateID = -1;
            byte PlateStatusNum = 1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO CarPlates
                             VALUES (@PlateNumber, @VehicleID, @IssueDate, @PlateStatus, @Notes);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlateNumber", PlateNumber);

            if (VehicleID != -1)
                command.Parameters.AddWithValue("@VehicleID", VehicleID);
            else
                command.Parameters.AddWithValue("@VehicleID", DBNull.Value);

            command.Parameters.AddWithValue("@IssueDate", DateTime.Now);

            switch (PlateStatus)
            {
                case "Active":
                    PlateStatusNum = 1; break;
                case "Assigned":
                    PlateStatusNum = 2; break;
                case "Reserved":
                    PlateStatusNum = 3; break;
                case "Cancelled":
                    PlateStatusNum = 4; break;
            }

            command.Parameters.AddWithValue("@PlateStatus", PlateStatusNum);

            if (Notes != "" && Notes != null)
                command.Parameters.AddWithValue("@Notes", Notes);
            else
                command.Parameters.AddWithValue("@Notes", DBNull.Value);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    PlateID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }

            finally
            {
                connection.Close();
            }

            return PlateID;

        }

        public static bool UpdateCarPlate(int PlateID, string PlateNumber, int VehicleID,
             string PlateStatus, string Notes)
        {
            int rowsAffected = 0;
            byte PlateStatusNum = 1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update CarPlates  
                            SET PlateNumber = @PlateNumber,
                                VehicleID = @VehicleID,
                                PlateStatus = @PlateStatus,
                                Notes = @Notes
                                WHERE PlateID = @PlateID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlateID", PlateID);

            command.Parameters.AddWithValue("@PlateNumber", PlateNumber);

            if (VehicleID == -1)
                command.Parameters.AddWithValue("@VehicleID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@VehicleID", VehicleID);

           
            switch (PlateStatus)
            {
                case "Active":
                    PlateStatusNum = 1; break;
                case "Assigned":
                    PlateStatusNum = 2; break;
                case "Reserved":
                    PlateStatusNum = 3; break;
                case "Cancelled":
                    PlateStatusNum = 4; break;
            }

            command.Parameters.AddWithValue("@PlateStatus", PlateStatusNum);
            command.Parameters.AddWithValue("@Notes", Notes);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static bool DeleteCarPlate(int PlateID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "DELETE CarPlates WHERE PlateID = @PlateID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PlateID", PlateID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }

            catch (Exception ex)
            {

            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }






    }
}
