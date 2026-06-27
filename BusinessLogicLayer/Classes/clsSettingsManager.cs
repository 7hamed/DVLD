using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Classes
{
    public static class clsSettingsManager
    {
        struct stLoginInfo
        {
            public string UserName;
            public string Password;
            public bool IsActive;
        }

        private static string _Separator = @"/#/";

        public static bool RememberUserNameAndPassword(string userName, string password)
        {
            try
            {
                if (userName == "" && File.Exists(clsAppConfig.RememberMeFilePath))
                {
                    File.Delete(clsAppConfig.RememberMeFilePath);
                    return true;
                }

                string dataToSave = userName + _Separator + password;
                
                using (StreamWriter writer = new StreamWriter(clsAppConfig.RememberMeFilePath))
                {
                    writer.WriteLine(dataToSave);
                    return true;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"An error occured: {ex.Message}");
                return false;
            }
        }


        public static bool GetStoredCredential(ref string userName, ref string password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            try
            {
                if (!File.Exists(clsAppConfig.RememberMeFilePath))
                {
                    return false;
                }

                using (StreamReader reader = new StreamReader(clsAppConfig.RememberMeFilePath))
                {
                    string line = reader.ReadToEnd();
                    string[] data = line.Split(new string[] { _Separator }, StringSplitOptions.None);

                    userName = data[0];
                    password = data[1];

                    return true;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occured: {ex.Message}");
                return false;
            }
        }

    }
}
