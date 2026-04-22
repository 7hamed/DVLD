using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {



            int idToDelete = 1030; // ⚠️ change to a real ID

            bool result = clsPeopleDataAccess.DeletePerson(idToDelete);

            Console.WriteLine(result ? "Delete SUCCESS" : "Delete FAILED");




            DataTable dt = clsPeopleDataAccess.GetAllPeople();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Console.WriteLine(
                        $"ID: {row["PersonID"]}, Name: {row["FirstName"]} {row["LastName"]}"
                    );
                }
            }
            else
            {
                Console.WriteLine("No data found or error occurred.");
            }
        }
    }
}
