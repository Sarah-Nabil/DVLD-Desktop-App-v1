using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsQuestionChoiceData
    {
        public static DataTable GetAllByQuestionID(int QuestionID)
        {

            DataTable dt=new DataTable();
            SqlConnection connection =new SqlConnection( clsDataAccessSettings.ConnectionString);
            string Query = @"SELECT * FROM QuestionChoices WHERE QuestionID=@QuestionID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@QuestionID", QuestionID);

            try
            {
                connection.Open();  
                SqlDataReader reader = command.ExecuteReader();

                    dt.Load(reader);
             

                reader.Close();

            }catch (Exception ex)
            {

            }
            finally
            {
                connection.Close(); 


            }
            return dt;

        }

       public static bool GetByChoiceID(int ChoiceID,ref int QuestionID,ref string ChoiceText, ref int DisplayOrder, ref DateTime createdAt, ref int createdByUserID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"SELECT * FROM QuestionChoices WHERE ChoiceID=@ChoiceID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ChoiceID", ChoiceID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    QuestionID = (int)reader["QuestionID"];
                    ChoiceText=(string)reader["ChoiceText"];
                    DisplayOrder = (int)reader["DisplayOrder"];
                    createdAt = (DateTime)reader["CreatedAt"];
                    createdByUserID = (int)reader["CreatedByUserID"];

                    IsFound = true;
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

        public static int AddNewChoice(int QuestionID,string ChoiceText,int DisplayOrder,DateTime CreatedAt,int CreatedByUserID)
        {
            int ChoiceID = -1;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"Insert Into  QuestionChoices (QuestionID,ChoiceText,DisplayOrder,CreatedAt,CreatedByUserID) 
                               VALUES (@QuestionID,@ChoiceText,@DisplayOrder,@CreatedAt,@CreatedByUserID);
                                  SELECT SCOPE_IDENTITY()";
          

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@QuestionID", QuestionID);
            command.Parameters.AddWithValue("@ChoiceText", ChoiceText);
            command.Parameters.AddWithValue("@DisplayOrder", DisplayOrder);
            command.Parameters.AddWithValue("@CreatedAt", CreatedAt);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result!=null)
                {
                    ChoiceID = Convert.ToInt32(result);
                }

               

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();


            }
            return ChoiceID ;


        }

        public static bool UpdateChoice(int ChoiceID, string ChoiceText, int DisplayOrder)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"Update QuestionChoices
                            SET ChoiceText=@ChoiceText,DisplayOrder=@DisplayOrder
                               WHERE ChoiceID=@ChoiceID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ChoiceID", ChoiceID);
            command.Parameters.AddWithValue("@ChoiceText", ChoiceText);
            command.Parameters.AddWithValue("@DisplayOrder", DisplayOrder);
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



        public static bool DeleteChoiceByChoiceID(int ChoiceID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"Delete From QuestionChoices
                               WHERE ChoiceID=@ChoiceID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ChoiceID", ChoiceID);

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


        public static bool DeleteChoicesByQuestionID(int QuestionID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"Update Questions
                            set CorrectChoiceID = @CorrectChoiceID  
                           where QuestionID = @QuestionID

                           Delete From QuestionChoices
                            WHERE QuestionID = @QuestionID";


            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CorrectChoiceID", DBNull.Value);
            command.Parameters.AddWithValue("@QuestionID", QuestionID);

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
