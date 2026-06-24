using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;



namespace DataAccessLayer
{
    public static class clsUserDA
    {
        static public bool GetUserByID(int id, ref string userName, ref string password, ref bool isActive, ref int personID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select * from Users where UserID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    userName = (reader["UserName"] == DBNull.Value ? null : (string)reader["UserName"]);
                    password = (reader["Password"] == DBNull.Value ? null : (string)reader["Password"]);
                    isActive = (reader["IsActive"] == DBNull.Value ? false : (bool)reader["IsActive"]);
                    personID = (reader["PersonID"] == DBNull.Value ? -1 : (int)reader["PersonID"]);

                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        static public bool GetUserByUserName(string userName, ref int id, ref string password, ref bool isActive, ref int personID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select * from Users where UserName = @userName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@userName", userName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    id = (reader["UserID"] == DBNull.Value ? -1 : (int)reader["UserID"]);
                    password = (reader["Password"] == DBNull.Value ? null : (string)reader["Password"]);
                    isActive = (reader["IsActive"] == DBNull.Value ? false : (bool)reader["IsActive"]);
                    personID = (reader["PersonID"] == DBNull.Value ? -1 : (int)reader["PersonID"]);

                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
        
        static public bool GetUserByPersonID(int personID, ref int id, ref string userName, ref string password, ref bool isActive)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select * from Users where PersonID = @personID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@personID", personID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    id = (reader["UserID"] == DBNull.Value ? -1 : (int)reader["UserID"]);
                    userName = (reader["UserName"] == DBNull.Value ? null : (string)reader["UserName"]);
                    password = (reader["Password"] == DBNull.Value ? null : (string)reader["Password"]);
                    isActive = (reader["IsActive"] == DBNull.Value ? false : (bool)reader["IsActive"]);

                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        static public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select u.UserID, u.PersonID, p.FirstName + ' ' + p.SecondName + ' ' + ISNULL(p.ThirdName + ' ', '') + p.LastName as FullName, u.UserName, u.IsActive, u.Password
                            from Users u inner join People p on u.PersonID = p.PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                else
                {
                    dt = null;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        static public int AddNewUser(int id, string userName, string password, bool isActive, int personID)
        {
            int userID = -1;
            
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into Users(UserName, Password, IsActive, PersonID) values
(@userName, @password, @isActive, @personID);
select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@userName", string.IsNullOrWhiteSpace(userName) ? (object)DBNull.Value : userName);
            command.Parameters.AddWithValue("@password", string.IsNullOrWhiteSpace(password) ? (object)DBNull.Value : password);
            command.Parameters.AddWithValue("@isActive", isActive);
            command.Parameters.AddWithValue("@personID", personID == -1 ? (object)DBNull.Value : personID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    userID = insertedID;
                }
                else
                {
                    userID = -1;
                }
            }
            catch (Exception ex)
            {
                userID = -1;
            }
            finally
            {
                connection.Close();
            }

            return userID;
        }

        static public bool UpdateUser(int id, string userName, string password, bool isActive, int personID)
        {
            int affectedRows = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"update Users
set UserName = @userName,
    Password = @password,
    IsActive = @isActive
where PersonID = @personID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@userName", userName);
            command.Parameters.AddWithValue("@password", password);
            command.Parameters.AddWithValue("@isActive", isActive);
            command.Parameters.AddWithValue("@personID", personID);

            try
            {
                connection.Open();

                affectedRows = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                affectedRows = 0;
            }
            finally
            {
                connection.Close();
            }

            return (affectedRows > 0);
        }

        static public bool DeleteUser(int id)
        {
            int affectedRows = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"delete from Users where UserID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                affectedRows = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                affectedRows = 0;
            }
            finally
            {
                connection.Close();
            }

            return (affectedRows > 0);
        }

        static public bool ExistsByID(int id)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select result = 1 Users where UserID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                isFound = (command.ExecuteScalar() != null);
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        static public bool ExistsByUserName(string userName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select result = 1 from Users where UserName = @userName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@userName", userName);

            try
            {
                connection.Open();

                isFound = (command.ExecuteScalar() != null);
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        static public bool ExistsByPersonID(int personID)
        {
            bool isFound = false;
            
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select found = 1 from Users where PersonID = @personID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@personID", personID);

            try
            {
                connection.Open();

                isFound = (command.ExecuteScalar() != null);
            }
            catch (Exception ex)
            {
                isFound = false;
                // write error log
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

    }
}

/* CRUD 
 * 
 * get user by X 
 * delete X
 * update X
 * add X
 * get all X
 * exist X
 * 
 * return the password
 */
