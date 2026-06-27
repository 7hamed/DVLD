using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Classes
{
    public static class clsAppConfig
    {
        public static string PersonImagesFolderPath
        {
            get
            {
                string CurrentPath = System.IO.Directory.GetCurrentDirectory();
                return CurrentPath + @"\DVLD_Person_Images";
            }
        }

        public static string RememberMeFilePath
        {
            get
            {
                string CurrentPath = System.IO.Directory.GetCurrentDirectory();
                return CurrentPath + @"\Data.txt";
            }
        }
    }
}
