using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class clsCountry
    {
        public int ID { get; set; }
        public string Name { get; set; }

        private clsCountry(int id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public static List<clsCountry> GetListCountries()
        {
            List<clsCountry> listCountries = new List<clsCountry>();
            DataTable dt = clsCountryDA.GetAllCountries();

            foreach (DataRow record in dt.Rows)
            {
                listCountries.Add(new clsCountry((int)record["CountryID"], (string)record["CountryName"]));
            }

            return listCountries;
        }

        public static DataTable GetAllCountries()
        {
            return clsCountryDA.GetAllCountries();
        }

        public static clsCountry Find(int id)
        {
            string name = "";

            if (clsCountryDA.GetCountryByID(id, ref name))
            {
                return new clsCountry(id, name);
            }
            else
            {
                return null;
            }
        }

        public static clsCountry Find(string name)
        {
            int id = -1;

            if (clsCountryDA.GetCountryByName(name, ref id))
            {
                return new clsCountry(id, name);
            }
            else
            {
                return null;
            }
        }

    }
}
