using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsQuestionData
    {
        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

              //  string query = @"SELECT Questions.QuestionID, LicenseClasses.ClassName,  Questions.QuestionText, QuestionChoices.ChoiceText AS Answer, 
              //      Questions.CreatedAt,   Questions.CreatedByUserID  
              //                    FROM Questions  
              // INNER JOIN LicenseClasses    ON Questions.LicenseClassID = LicenseClasses.LicenseClassID 
              //LEFT JOIN QuestionChoices\r\n    ON Questions.CorrectChoiceID = QuestionChoices.ChoiceID";


                string query = "SELECT * FROM Questions_View";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    dt.Load(reader);
                }
            }

            return dt;
        }

        // ✅ ADD
        public static int AddQuestion(int licenseClassID, string questionText,
                                DateTime createdAt, int createdByUserID)
        {
            int questionID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            INSERT INTO Questions
            (LicenseClassID, QuestionText, CorrectChoiceID, CreatedAt, CreatedByUserID)
            VALUES
            (@LicenseClassID, @QuestionText, @CorrectChoiceID, @CreatedAt, @CreatedByUserID);

            SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
                    command.Parameters.AddWithValue("@QuestionText", questionText);
                    command.Parameters.AddWithValue("@CorrectChoiceID",  DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedAt", createdAt);
                    command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            questionID = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                       // Mess.Show("DB Error: " + ex.Message);
                    }
                }
            }

            return questionID;
        }

        // ✅ UPDATE
        public static bool UpdateQuestion(int questionID, int licenseClassID,
                                    string questionText, int correctChoiceID,
                                    DateTime createdAt, int createdByUserID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
        UPDATE Questions
        SET LicenseClassID = @LicenseClassID,
            QuestionText = @QuestionText,
            CorrectChoiceID = @CorrectChoiceID,
            CreatedAt = @CreatedAt,
            CreatedByUserID = @CreatedByUserID
        WHERE QuestionID = @QuestionID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuestionID", questionID);
                    command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
                    command.Parameters.AddWithValue("@QuestionText", questionText);
                    command.Parameters.AddWithValue("@CorrectChoiceID", correctChoiceID );
                    command.Parameters.AddWithValue("@CreatedAt", createdAt);
                    command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }

            return rowsAffected > 0;
        }

        // ✅ DELETE
        public static bool DeleteQuestion(int questionID)
        {
            int rowsAffected = 0;

            SqlConnection connection =
                  new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"

                   DELETE FROM Questions WHERE QuestionID = @QuestionID;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@QuestionID", questionID);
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

        // ✅ GET BY ID
        public static bool GetByID(int id,
            ref int licenseClassID,
            ref string questionText,
            ref int correctChoiceID,
            ref DateTime createdAt,
            ref int createdByUserID)
        {
            bool isFound = false;

            using (SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT *
                                 FROM Questions
                                 WHERE QuestionID = @ID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        licenseClassID = (int)reader["LicenseClassID"];
                        questionText = (string)reader["QuestionText"];

                        if (reader["CorrectChoiceID"] != DBNull.Value)
                            correctChoiceID = (int)reader["CorrectChoiceID"];
                        else
                            correctChoiceID = 0;

                        createdAt = (DateTime)reader["CreatedAt"];
                        createdByUserID = (int)reader["CreatedByUserID"];

                        isFound = true;
                    }
                }
            }

            return isFound;
        }



        public static DataTable GetRandomQuestions(int licenseClassID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand();

            command.Connection = connection;
            command.CommandText = @"
                                      WITH RandomQuestions AS
                                      (
                                          SELECT TOP (SELECT NumberOfQuestions 
                                                      FROM LicenseClassSettings 
                                                      WHERE LicenseClassID = @LicenseClassID)
                                                 Questions.QuestionID,
                                                 Questions.QuestionText,
                                                 Questions.CorrectChoiceID
                                          FROM Questions
                                          WHERE Questions.LicenseClassID = @LicenseClassID
                                          ORDER BY NEWID()
                                      )

                                      SELECT 
                                          RandomQuestions.QuestionID,
                                          RandomQuestions.QuestionText,
                                      
                                          MAX(CASE WHEN QC.DisplayOrder = 1 THEN QC.ChoiceText END) AS Choice1,
                                          MAX(CASE WHEN QC.DisplayOrder = 2 THEN QC.ChoiceText END) AS Choice2,
                                          MAX(CASE WHEN QC.DisplayOrder = 3 THEN QC.ChoiceText END) AS Choice3,
                                          MAX(CASE WHEN QC.DisplayOrder = 4 THEN QC.ChoiceText END) AS Choice4,
                                      
                                          MAX(CASE WHEN QC.DisplayOrder = 1 THEN QC.ChoiceID END) AS ChoiceID1,
                                          MAX(CASE WHEN QC.DisplayOrder = 2 THEN QC.ChoiceID END) AS ChoiceID2,
                                          MAX(CASE WHEN QC.DisplayOrder = 3 THEN QC.ChoiceID END) AS ChoiceID3,
                                          MAX(CASE WHEN QC.DisplayOrder = 4 THEN QC.ChoiceID END) AS ChoiceID4,
                                      
                                          RandomQuestions.CorrectChoiceID
                                      
                                      FROM RandomQuestions
                                      INNER JOIN QuestionChoices QC
                                        ON RandomQuestions.QuestionID = QC.QuestionID
                                      
                                      GROUP BY RandomQuestions.QuestionID, RandomQuestions.QuestionText, RandomQuestions.CorrectChoiceID;";

            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                dt.Load(reader);
                reader.Close();
            }
            catch (Exception ex)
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