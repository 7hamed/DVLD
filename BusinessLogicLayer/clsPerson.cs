using BusinessLogicLayer.Classes;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{

    public class clsPerson
    {
        private enum enMode { AddNew = 1, Update = 2 };

        public int ID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; } 
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }
        
        private enMode _Mode;
        private string _ImagePathGUID;

        public clsPerson()
        {
            this.ID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gender = 255;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            this._Mode = enMode.AddNew;
            this._ImagePathGUID = "";
        }

        private clsPerson(int id, string nationalNo, string firstName, string secondName, string thirdName, string lastName, 
            DateTime dateOfBirth, byte gender, string address, string phone, string email, int nationalCountryID, string imagePath)
        {
            this.ID = id;
            this.NationalNo = nationalNo;
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.LastName = lastName;
            this.DateOfBirth = dateOfBirth;
            this.Gender = gender;
            this.Address = address;
            this.Phone = phone;
            this.Email = email;
            this.NationalityCountryID = nationalCountryID;
            this.ImagePath = imagePath;

            this._Mode = enMode.Update;
            this._ImagePathGUID = this.ImagePath;
        }

        public static clsPerson Find(int id)
        {
            string nationalNo = "";
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            DateTime dateOfBirth = DateTime.Now;
            byte gender = 255;
            string address = "";
            string phone = "";
            string email = "";
            int nationalCountryID = -1;
            string imagePath = "";

            if (clsPersonDA.GetPersonByID(id, ref nationalNo, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref dateOfBirth, ref gender, ref address, ref phone, ref email, ref nationalCountryID, ref imagePath))
            {
                return new clsPerson(id, nationalNo, firstName, secondName, thirdName, lastName, dateOfBirth, gender, address, phone, email, nationalCountryID, imagePath);
            }
            else
            {
                return null;
            }

        }

        public static clsPerson Find(string nationalNo)
        {
            if (string.IsNullOrWhiteSpace(nationalNo))
                return null;
            
            int id = -1;
            string firstName = "";
            string secondName = "";
            string thirdName = "";
            string lastName = "";
            DateTime dateOfBirth = DateTime.Now;
            byte gender = 255;
            string address = "";
            string phone = "";
            string email = "";
            int nationalCountryID = -1;
            string imagePath = "";

            if (clsPersonDA.GetPersonByNationalNo(nationalNo, ref id, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref dateOfBirth, ref gender, ref address, ref phone, ref email, ref nationalCountryID, ref imagePath))
            {
                return new clsPerson(id, nationalNo, firstName, secondName, thirdName, lastName, dateOfBirth, gender, address, phone, email, nationalCountryID, imagePath);
            }
            else
            {
                return null;
            }

        }

        private string _SaveImageGUID()
        {
            string imageNewPath = null;

            if (ImagePath == _ImagePathGUID) // dont do anything
                return ImagePath;

            if (File.Exists(ImagePath)) // should we do a copy: YES we have new image, NO its empty
            {
                if (!Directory.Exists(clsAppConfig.PersonImagesFolderPath)) Directory.CreateDirectory(clsAppConfig.PersonImagesFolderPath);

                imageNewPath = Path.Combine(clsAppConfig.PersonImagesFolderPath, Guid.NewGuid().ToString() + Path.GetExtension(ImagePath));
                File.Copy(ImagePath, imageNewPath, true);
            }

            if (File.Exists(_ImagePathGUID)) // if the old one exist delete it
                try
                {
                    File.Delete(_ImagePathGUID);
                }
                catch (IOException ex)
                {
                    // log it later
                }

            return imageNewPath;
        }

        private bool _AddNewPerson()
        {
            ImagePath = _SaveImageGUID();

            ID = clsPersonDA.AddNewPerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);

            return (ID != -1);
        }

        private bool _UpdatePerson()
        {
            ImagePath = _SaveImageGUID();

            return clsPersonDA.UpdatePerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    if (_UpdatePerson())
                        return true;
                    else
                        return false;

                default:
                    return false;
            }
        }

        public static bool Delete(int id)
        {
            string imagePath = Find(id).ImagePath;

            if (clsPersonDA.DeletePerson(id))
            {
                if(File.Exists(imagePath)) File.Delete(imagePath);
                return true;
            }

            return false;
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonDA.GetAllPeople();
        }

        public static bool Exists(int id)
        {
            return clsPersonDA.ExistsByID(id);
        }

        public static bool Exists(string nationalNo)
        {
            return clsPersonDA.ExistsByNationalNo(nationalNo);
        }

        public string FullName()
        {
            return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
        }

        static public bool HasUser(int personID)
        {
            return clsUserDA.ExistsByPersonID(personID);
        }
    }
}
