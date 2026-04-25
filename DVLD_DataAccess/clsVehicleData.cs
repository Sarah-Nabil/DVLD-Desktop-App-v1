using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public  class clsVehicleData
    {

        public static bool GetVehicleInfoByID(int VehicleID, ref string vehicleType, ref string VehicleModel, ref string VehicleColor,
            ref string VehiclePlateNumber, ref int PersonID)
        {

            bool IsFound = false;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Select * From Vehicles Where VehicleID=@VehicleID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VehicleID", VehicleID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;

                    vehicleType = (string)reader["VehicleType"];
                    VehicleModel = (string)reader["VehicleModel"];
                    VehicleColor = (string)reader["VehicleColor"];
                    if (reader["VehiclePlateNumber"] != DBNull.Value)
                        VehiclePlateNumber = (string)reader["VehiclePlateNumber"];
                    else
                        VehiclePlateNumber = "";

                    PersonID = (int)reader["PersonID"];
                }
                reader.Close();
            }
            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;

        }


        public static bool GetVehicleInfoByPlateNumber(string VehiclePlateNumber, ref int VehicleID,
            ref string vehicleType, ref string VehicleModel, ref string VehicleColor, ref int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Select * From Vehicles Where VehiclePlateNumber=@VehiclePlateNumber";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VehiclePlateNumber", VehiclePlateNumber);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;

                    VehicleID = (int)reader["VehicleID"];
                    vehicleType = (string)reader["VehicleType"];
                    VehicleModel = (string)reader["VehicleModel"];
                    VehicleColor = (string)reader["VehicleColor"];
                    PersonID = (int)reader["PersonID"];
                }
                reader.Close();
            }
            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;

        }

        public static DataTable GetAllVehicles()
        {
            DataTable dtVehicles=new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Select * From Vehicles";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
             
                
                    dtVehicles.Load(reader);
                
                reader.Close();
            }
            catch
            {
            }
            finally
            {
                connection.Close();
            }
            return dtVehicles;
        }
    
     
        public static int AddNewVehicle(string VehicleType, string VehicleModel, string VehicleColor,
            string VehiclePlateNumber, int PersonID)
        {
            int VehicleID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert Into Vehicles (VehicleType, VehicleModel, VehicleColor, VehiclePlateNumber, PersonID) 
                                         Values (@VehicleType, @VehicleModel, @VehicleColor, @VehiclePlateNumber, @PersonID); 
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@VehicleType", VehicleType);
            command.Parameters.AddWithValue("@VehicleModel", VehicleModel);
            command.Parameters.AddWithValue("@VehicleColor", VehicleColor);

            if (!string.IsNullOrEmpty(VehiclePlateNumber))
                command.Parameters.AddWithValue("@VehiclePlateNumber", VehiclePlateNumber);
            else
                command.Parameters.AddWithValue("@VehiclePlateNumber", DBNull.Value);


            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(),out int InsertedID))
                {
                    VehicleID =InsertedID;

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return VehicleID;
        }



        public static bool UpdateVehicleInfo(int VehicleID, string VehicleType, string VehicleModel, string VehicleColor,
      string VehiclePlateNumber, int PersonID)
        {
           int rowsAffected = 0;    
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query =@"Update Vehicles
                                 Set VehicleType=@VehicleType,
                                     VehicleModel=@VehicleModel, 
                                     VehicleColor=@VehicleColor,
                                     VehiclePlateNumber=@VehiclePlateNumber,
                                     PersonID=@PersonID      
                                   Where VehicleID=@VehicleID";
             
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@VehicleID",   VehicleID);
            command.Parameters.AddWithValue("@VehicleType", VehicleType);
            command.Parameters.AddWithValue("@VehicleModel", VehicleModel);
            command.Parameters.AddWithValue("@VehicleColor", VehicleColor);
            if (!string.IsNullOrEmpty(VehiclePlateNumber))
                command.Parameters.AddWithValue("@VehiclePlateNumber", VehiclePlateNumber);
            else
                command.Parameters.AddWithValue("@VehiclePlateNumber", DBNull.Value);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                 rowsAffected = command.ExecuteNonQuery();
               
            }
            catch
            {
             
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }


        public static bool DeleteVehicle(int VehicleID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Delete From Vehicles Where VehicleID=@VehicleID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@VehicleID", VehicleID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch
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
