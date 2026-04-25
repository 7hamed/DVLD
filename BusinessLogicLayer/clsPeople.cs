using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{

    public class clsPeople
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
        public int NationalCountryID { get; set; }
        public string ImagePath { get; set; }
        
        private enMode _Mode;

        public clsPeople()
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
            this.NationalCountryID = -1;
            this.ImagePath = "";

            this._Mode = enMode.AddNew;
        }

        private clsPeople(int id, string nationalNo, string firstName, string secondName, string thirdName, string lastName, 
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
            this.NationalCountryID = nationalCountryID;
            this.ImagePath = imagePath;

            this._Mode = enMode.Update;
        }

        public static clsPeople Find(int id)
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

            if (clsPeopleDataAccess.GetPersonByID(id, ref nationalNo, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref dateOfBirth, ref gender, ref address, ref phone, ref email, ref nationalCountryID, ref imagePath))
            {
                return new clsPeople(id, nationalNo, firstName, secondName, thirdName, lastName, dateOfBirth, gender, address, phone, email, nationalCountryID, imagePath);
            }
            else
            {
                return null;
            }

        }

        public static clsPeople Find(string nationalNo)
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

            if (clsPeopleDataAccess.GetPersonByNationalNo(nationalNo, ref id, ref firstName, ref secondName, ref thirdName, ref lastName,
                ref dateOfBirth, ref gender, ref address, ref phone, ref email, ref nationalCountryID, ref imagePath))
            {
                return new clsPeople(id, nationalNo, firstName, secondName, thirdName, lastName, dateOfBirth, gender, address, phone, email, nationalCountryID, imagePath);
            }
            else
            {
                return null;
            }

        }

        private bool _AddNewPerson()
        {
            ID = clsPeopleDataAccess.AddNewPerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                DateOfBirth, Gender, Address, Phone, Email, NationalCountryID, ImagePath);

            return (ID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPeopleDataAccess.UpdatePerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                DateOfBirth, Gender, Address, Phone, Email, NationalCountryID, ImagePath);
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
            return clsPeopleDataAccess.DeletePerson(id);
        }

        public static DataTable GetAllPeople()
        {
            return clsPeopleDataAccess.GetAllPeople();
        }

    }
}
