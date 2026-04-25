using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsUserData
    {
        public static bool GetUserByID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive, ref int Permissions)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Users WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];

                    if (reader["Permissions"] == DBNull.Value)
                        Permissions = 0;
                    else
                        Permissions = (int)reader["Permissions"];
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

        public static bool GetUserInfoByPersonID( int PersonID,ref int UserID, ref string UserName, ref string Password, 
                                          ref bool IsActive, ref int Permissions)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "Select * From Users Where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                    if (reader["Permissions"] == DBNull.Value)
                    {
                        Permissions = 0;
                    }
                    else
                    {
                        Permissions = (int)reader["Permissions"];
                    }
                }
                else
                {
                    IsFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return IsFound;


        }

        public static bool GetUserInfoByUserNameAndPassword(string UserName, string Password,ref int UserID,ref int PersonID,ref bool IsActive,ref int Permissions)
        {

            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "Select * From Users Where UserName=@UserName and Password=@Password";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    IsActive = (bool)reader["IsActive"];
                    if (reader["Permissions"] == DBNull.Value)
                    {
                        Permissions = 0;
                    }
                    else
                    {
                        Permissions = (int)reader["Permissions"];
                    }
                }
                else
                {
                    IsFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return IsFound;

        }
        

        public static int AddNewUser(int PersonID,string UserName,string Password,bool IsActive,int Permissions=0)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"Insert Into Users(PersonID,UserName,Password,IsActive,Permissions)
                        values(@PersonID,@UserName,@Password,@IsActive,@Permissions);
                        SELECT SCOPE_IDENTITY()";
              SqlCommand Command = new SqlCommand(Query, connection);
            Command.Parameters.AddWithValue("PersonID", PersonID);
            Command.Parameters.AddWithValue("UserName", UserName);
            Command.Parameters.AddWithValue("Password", Password);
            Command.Parameters.AddWithValue("IsActive", IsActive);
            Command.Parameters.AddWithValue("Permissions",Permissions);
            try
            {
                connection.Open();
                object Result = Command.ExecuteScalar();


                if(Result!=null&&int.TryParse(Result.ToString(),out int InsertedID))
                {
                    UserID = InsertedID;
                }

            }
            catch (Exception ex)
            {

            }
            finally { connection.Close(); }

            return UserID;


        }


        public static bool UpdateUser(int UserID,int PersonID, string UserName, string Password, bool IsActive, int Permissions = 0)
        {
            int rowsaffected = 0; 
           SqlConnection connection = new SqlConnection(  clsDataAccessSettings.ConnectionString );
            string Query = @"Update Users 
                           
                          Set  PersonID=@PersonID,
                              UserName=@UserName,
                              Password=@Password,
                              IsActive=@IsActive,
                              Permissions=@Permissions
                              Where UserID=@UserID";
 
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@Permissions", Permissions);

            try
            {
                connection.Open ();
               rowsaffected=command.ExecuteNonQuery();    


            }
            catch (Exception ex)
            {
                return false;   
            }
            finally
            { 
                connection.Close();
            }
            return (rowsaffected > 0);


        }


        public static DataTable GetAllUsers()
        {
            DataTable dtUsers = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT  Users.UserID, Users.PersonID,
                            FullName = People.FirstName + ' ' + People.SecondName + ' ' + ISNULL( People.ThirdName,'') +' ' + People.LastName,
                             Users.UserName, Users.IsActive, Users.Permissions
                             FROM  Users INNER JOIN
                                    People ON Users.PersonID = People.PersonID";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dtUsers.Load(reader);
                }

                reader.Close();
            }
            catch
            {

            }
            finally
            {
                connection.Close();
            }

            return dtUsers;
        }


        public static bool DeleteUser(int UserID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete Users Where UserID=@UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID",UserID);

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
        public static bool IsUserExist(int UserID)
        {
            bool IsFound= false;    


            SqlConnection connection = new SqlConnection( clsDataAccessSettings.ConnectionString);
            string query = "Select Found=1 From Users Where UserID=@UserID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);
            try
            { 
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader(); 
                if(reader.HasRows)
                {
                    IsFound = true;
                }
                else
                {
                    IsFound= false;
                }

                reader.Close();


            }
            catch
            {

            }
            finally { connection.Close(); }
            return IsFound;

        }

        public static bool IsUserExist(string UserName)
        {
            bool IsFound = false;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Select Found=1 From Users Where UserName=@UserName";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    IsFound = true;
                }
                else
                {
                    IsFound = false;
                }

                reader.Close();


            }
            catch
            {

            }
            finally { connection.Close(); }
            return IsFound;

        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool IsFound = false;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "Select Found=1 From Users Where PersonID=@PersonID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    IsFound = true;
                }
                else
                {
                    IsFound = false;
                }

                reader.Close();


            }
            catch(Exception ex) 
            {
                return false;

            }
            finally { connection.Close(); }
            return IsFound;


        }

        public static bool ChangePassword(int UserID,string NewPassword)
        {
         int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"Update Users 
                           Set Password=@Password
                            Where UserID=@UserID";
                
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID",UserID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();



            }
            catch(Exception ex) 
            {
                return false;
            }
            finally { connection.Close(); }
            return (rowsAffected > 0);







        }



    }

}
