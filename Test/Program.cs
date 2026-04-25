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


            DataTable dt = clsCountriesDataAccess.GetAllCountries();

            if (dt != null && dt.Rows.Count > 0)
            {
                Console.WriteLine("Countries List:\n");

                // Print column names
                foreach (DataColumn column in dt.Columns)
                {
                    Console.Write(column.ColumnName + "\t");
                }

                Console.WriteLine("\n----------------------------------");

                // Print rows
                foreach (DataRow row in dt.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        Console.Write(item.ToString() + "\t");
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("No data found or an error occurred.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();


        }
    }
}
