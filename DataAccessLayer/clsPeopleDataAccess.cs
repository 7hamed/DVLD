using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

/*
 * 
 * CRUD : Create[X], Read[X], Update[], Delete[]
 * 
 * 
 */

namespace DataAccessLayer
{
    public class clsPeopleDataAccess
    {
        public static bool GetPersonByID(int id, ref string nationalNo, ref string firstName, ref string secondName, ref string thirdName, ref string lastName,
            ref DateTime dateOfBirth, ref byte gender, ref string address, ref string phone, ref string email, ref int nationalityCountryID, ref string imagePath)
        {
            bool isFound = false;

            nationalNo = "";
            firstName = "";
            secondName = "";
            thirdName = "";
            lastName = "";
            dateOfBirth = DateTime.Now;
            gender = 255;
            address = "";
            phone = "";
            email = "";
            nationalityCountryID = -1;
            imagePath = "";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from People where PersonID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    nationalNo = (string)reader["NationalNo"];
                    firstName = (string)reader["FirstName"];
                    secondName = (string)reader["SecondName"];
                    thirdName = (string)reader["ThirdName"];
                    lastName = (string)reader["LastName"];
                    dateOfBirth = (DateTime)reader["DateOfBirth"];
                    gender = (byte)reader["Gender"];
                    address = (string)reader["Address"];
                    phone = (string)reader["Phone"];
                    email = (string)reader["Email"];
                    nationalityCountryID = (int)reader["NationalityCountryID"];

                    if (reader["ImagePath"] == DBNull.Value)
                        imagePath = "";
                    else
                        imagePath = (string)reader["ImagePath"];
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                // log : write all errors
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetPersonByNationalNo(string nationalNo, ref int id, ref string firstName, ref string secondName, ref string thirdName, ref string lastName,
            ref DateTime dateOfBirth, ref byte gender, ref string address, ref string phone, ref string email, ref int nationalityCountryID, ref string imagePath)
        {
            bool isFound = false;

            id = -1;
            firstName = "";
            secondName = "";
            thirdName = "";
            lastName = "";
            dateOfBirth = DateTime.Now;
            gender = 255;
            address = "";
            phone = "";
            email = "";
            nationalityCountryID = -1;
            imagePath = "";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from People where NationalNo = @nationalNo";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@nationalNo", nationalNo);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    id = (int)reader["PersonID"];
                    firstName = (string)reader["FirstName"];
                    secondName = (string)reader["SecondName"];
                    thirdName = (string)reader["ThirdName"];
                    lastName = (string)reader["LastName"];
                    dateOfBirth = (DateTime)reader["DateOfBirth"];
                    gender = (byte)reader["Gender"];
                    address = (string)reader["Address"];
                    phone = (string)reader["Phone"];
                    email = (string)reader["Email"];
                    nationalityCountryID = (int)reader["NationalityCountryID"];

                    if (reader["ImagePath"] == DBNull.Value)
                        imagePath = "";
                    else
                        imagePath = (string)reader["ImagePath"];
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                // log : write all errors
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from People";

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
                // log : write the errors
                dt = null;
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewPerson(int id, string nationalNo, string firstName, string secondName, string thirdName, string lastName,
            DateTime dateOfBirth, byte gender, string address, string phone, string email, int nationalityCountryID, string imagePath)
        {
            int personID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into People(NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath) values
                            (@nationalNo, @firstName, @secondName, @thirdName, @lastName, @dateOfBirth, @gender, @address, @phone, @email, @nationalityCountryID, @imagePath);
                            select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@nationalNo", nationalNo);
            command.Parameters.AddWithValue("@firstName", firstName);
            command.Parameters.AddWithValue("@secondName", secondName);
            command.Parameters.AddWithValue("@thirdName", thirdName);
            command.Parameters.AddWithValue("@lastName", lastName);
            command.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);
            command.Parameters.AddWithValue("@gender", gender);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@nationalityCountryID", nationalityCountryID);
            
            if(string.IsNullOrEmpty(imagePath))
                command.Parameters.AddWithValue("@imagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@imagePath", imagePath);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    personID = insertedID;
                }
                else
                {
                    personID = -1;
                }

            }
            catch (Exception ex)
            {
                personID = -1;
            }
            finally
            {
                connection.Close();
            }

            return personID;
        }

        public static bool UpdatePerson(int id, string nationalNo, string firstName, string secondName, string thirdName, string lastName,
            DateTime dateOfBirth, byte gender, string address, string phone, string email, int nationalityCountryID, string imagePath)
        {
            int affectedRows = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE People
                            SET 
                                NationalNo = @nationalNo,
                                FirstName = @firstName,
                                SecondName = @secondName,
                                ThirdName = @thirdName,
                                LastName = @lastName,
                                DateOfBirth = @dateOfBirth,
                                Gender = @gender,
                                Address = @address,
                                Phone = @phone,
                                Email = @email,
                                NationalityCountryID = @nationalityCountryID,
                                ImagePath = @imagePath
                             WHERE PersonID = @id;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@nationalNo", nationalNo);
            command.Parameters.AddWithValue("@firstName", firstName);
            command.Parameters.AddWithValue("@secondName", secondName);
            command.Parameters.AddWithValue("@thirdName", thirdName);
            command.Parameters.AddWithValue("@lastName", lastName);
            command.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);
            command.Parameters.AddWithValue("@gender", gender);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@nationalityCountryID", nationalityCountryID);
            if (string.IsNullOrEmpty(imagePath))
                command.Parameters.AddWithValue("@imagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@imagePath", imagePath);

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

        public static bool DeletePerson(int id)
        {
            int affectedRows = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"delete from People where PersonID = @id";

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

    }
}
