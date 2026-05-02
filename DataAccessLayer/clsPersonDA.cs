using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsPersonDA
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
                    thirdName = (reader["ThirdName"] == DBNull.Value ? "" : (string)reader["ThirdName"]);
                    lastName = (string)reader["LastName"];
                    dateOfBirth = (DateTime)reader["DateOfBirth"];
                    gender = (byte)reader["Gender"];
                    address = (string)reader["Address"];
                    phone = (string)reader["Phone"];
                    email = (reader["Email"] == DBNull.Value ? "" : (string)reader["Email"]);
                    nationalityCountryID = (int)reader["NationalityCountryID"];
                    imagePath = (reader["ImagePath"] == DBNull.Value ? "" : (string)reader["ImagePath"]);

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
                    thirdName = (reader["ThirdName"] == DBNull.Value ? "" : (string)reader["ThirdName"]);
                    lastName = (string)reader["LastName"];
                    dateOfBirth = (DateTime)reader["DateOfBirth"];
                    gender = (byte)reader["Gender"];
                    address = (string)reader["Address"];
                    phone = (string)reader["Phone"];
                    email = (reader["Email"] == DBNull.Value ? "" : (string)reader["Email"]);
                    nationalityCountryID = (int)reader["NationalityCountryID"];
                    imagePath = (reader["ImagePath"] == DBNull.Value ? "" : (string)reader["ImagePath"]);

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

            string query = @"SELECT p.PersonID, p.NationalNo, p.FirstName, p.SecondName, p.ThirdName, p.LastName, p.DateOfBirth, p.Gender,
                            CASE
	                            WHEN p.Gender = 0 THEN 'Male'
	                            ELSE 'Female'
                            END AS GenderCaption, p.Address, p.Phone, p.Email, p.NationalityCountryID, c.CountryName, p.ImagePath
                            FROM People p LEFT JOIN Countries c ON p.NationalityCountryID = c.CountryID";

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

            command.Parameters.AddWithValue("@nationalNo", (string.IsNullOrWhiteSpace(nationalNo) ?(object)DBNull.Value : nationalNo));
            command.Parameters.AddWithValue("@firstName", string.IsNullOrWhiteSpace(firstName) ? (object)DBNull.Value : firstName);
            command.Parameters.AddWithValue("@secondName", string.IsNullOrWhiteSpace(secondName) ? (object)DBNull.Value : secondName);
            command.Parameters.AddWithValue("@thirdName", string.IsNullOrWhiteSpace(thirdName) ? (object)DBNull.Value : thirdName);
            command.Parameters.AddWithValue("@lastName", string.IsNullOrWhiteSpace(lastName) ? (object)DBNull.Value : lastName);
            command.Parameters.AddWithValue("@dateOfBirth", dateOfBirth == DateTime.Now ? (object)DBNull.Value : dateOfBirth);
            command.Parameters.AddWithValue("@gender", gender == 255 ? (object)DBNull.Value : gender);
            command.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address);
            command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
            command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
            command.Parameters.AddWithValue("@nationalityCountryID", nationalityCountryID);
            command.Parameters.AddWithValue("@imagePath", string.IsNullOrWhiteSpace(imagePath) ? (object)DBNull.Value : imagePath);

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

            command.Parameters.AddWithValue("@nationalNo", (string.IsNullOrWhiteSpace(nationalNo) ? (object)DBNull.Value : nationalNo));
            command.Parameters.AddWithValue("@firstName", string.IsNullOrWhiteSpace(firstName) ? (object)DBNull.Value : firstName);
            command.Parameters.AddWithValue("@secondName", string.IsNullOrWhiteSpace(secondName) ? (object)DBNull.Value : secondName);
            command.Parameters.AddWithValue("@thirdName", string.IsNullOrWhiteSpace(thirdName) ? (object)DBNull.Value : thirdName);
            command.Parameters.AddWithValue("@lastName", string.IsNullOrWhiteSpace(lastName) ? (object)DBNull.Value : lastName);
            command.Parameters.AddWithValue("@dateOfBirth", dateOfBirth == DateTime.Now ? (object)DBNull.Value : dateOfBirth);
            command.Parameters.AddWithValue("@gender", gender == 255 ? (object)DBNull.Value : gender);
            command.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address);
            command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone);
            command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
            command.Parameters.AddWithValue("@nationalityCountryID", nationalityCountryID);
            command.Parameters.AddWithValue("@imagePath", string.IsNullOrWhiteSpace(imagePath) ? (object)DBNull.Value : imagePath);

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

        public static bool ExistsByID(int id)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select 1 from People where PersonID = @id";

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

        public static bool ExistsByNationalNo(string nationalNo)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select 1 from People where NationalNo = @nationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@nationalNo", nationalNo);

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

    }
}
