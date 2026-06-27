using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Classes
{
    public static class clsValidation
    {
        static public bool IsValidEmail(string mail)
        {
            if (string.IsNullOrWhiteSpace(mail))
                return false;

            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            return Regex.IsMatch(mail, pattern);
        }
    }
}
