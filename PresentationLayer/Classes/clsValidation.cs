using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.Classes
{
    internal static class clsValidation
    {
        public static bool isValidEmail(string email)
        {
            bool hasDot = false;
            bool hasAt = false;
            bool hasSpace = false;

            for (int i = email.Length - 1; i >= 0; i--)
            {
                if (email[i] == '.')
                {
                    hasDot = true;
                    continue;
                }

                if (email[i] == '@')
                {
                    hasAt = true;
                    break;
                }

                if (email[i] == ' ')
                {
                    hasSpace = true;
                    break;
                }
            }

            return hasDot && hasAt && !hasSpace;
        }




    }
}
