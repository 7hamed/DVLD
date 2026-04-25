using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class clsCountries
    {
        public int ID { get; set; }
        public string Name { get; set; }

        private clsCountries(int id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public static List<clsCountries> GetListCountries()
        {
            List<clsCountries> listCountries = new List<clsCountries>();
            DataTable dt = clsCountriesDataAccess.GetAllCountries();

            foreach (DataRow record in dt.Rows)
            {
                listCountries.Add(new clsCountries((int)record["CountryID"], (string)record["CountryName"]));
            }

            return listCountries;
        }

        public static DataTable GetAllCountries()
        {
            return clsCountriesDataAccess.GetAllCountries();
        }

        public static clsCountries Find(int id)
        {
            string name = "";

            if (clsCountriesDataAccess.GetCountryByID(id, ref name))
            {
                return new clsCountries(id, name);
            }
            else
            {
                return null;
            }
        }

        public static clsCountries Find(string name)
        {
            int id = -1;

            if (clsCountriesDataAccess.GetCountryByName(name, ref id))
            {
                return new clsCountries(id, name);
            }
            else
            {
                return null;
            }
        }

    }
}
