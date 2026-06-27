using BusinessLogicLayer.Classes;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class clsUser
    {
        public enum enLoginResult { UserNameError = 1, PasswordError = 2, NotActive = 3, Successful = 4}
        private enum enMode { AddNew = 0, Update = 1};

        private enMode _Mode;
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool isActive { get; set; }
        public clsPerson PersonInfo { get; set; }

        public clsUser() // new user
        {
            _Mode = enMode.AddNew;

            this.ID = -1;
            this.UserName = "";
            this.Password = "";
            this.isActive = false;
            this.PersonInfo = null;
        }

        private clsUser(int id, string userName, string password, bool isActive, int personID)
        {
            _Mode = enMode.Update;

            this.ID = id;
            this.UserName = userName;
            this.Password = password;
            this.isActive = isActive;
            this.PersonInfo = clsPerson.Find(personID);
        }

        static public clsUser Find(int id)
        {
            string userName = "";
            string password = "";
            bool isActive = false;
            int personID = -1;

            if (clsUserDA.GetUserByID(id, ref userName, ref password, ref isActive, ref personID))
            {
                return new clsUser(id, userName, password, isActive, personID);
            }
            else
            {
                return null;
            }
        }

        static public clsUser Find(string userName)
        {
            int id = -1;
            string password = "";
            bool isActive = false;
            int personID = -1;

            if (clsUserDA.GetUserByUserName(userName, ref id, ref password, ref isActive, ref personID))
            {
                return new clsUser(id, userName, password, isActive, personID);
            }
            else
            {
                return null;
            }
        }

        static public clsUser FindByPersonID(int personID)
        {
            int id = -1;
            string userName = "";
            string password = "";
            bool isActive = false;

            if (clsUserDA.GetUserByPersonID(personID, ref id, ref userName, ref password, ref isActive))
            {
                return new clsUser(id, userName, password, isActive, personID);
            }
            else
            {
                return null;
            }
        }

        static public DataTable GetAllUsers()
        {
            return clsUserDA.GetAllUsers();
        }

        private bool _AddNewUser()
        {
            ID = clsUserDA.AddNewUser(ID, UserName, Password, isActive, PersonInfo.ID);

            return (this.ID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserDA.UpdateUser(ID, UserName, Password, isActive, PersonInfo.ID);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdateUser();
                
                default:
                    return false;
            }
        }

        static public bool Delete(int id)
        {
            return clsUserDA.DeleteUser(id);
        }

        static public bool Exists(int userID)
        {
            return clsUserDA.ExistsByID(userID);
        }

        static public bool Exists(string userName)
        {
            return clsUserDA.ExistsByUserName(userName);
        }

        static public enLoginResult Login(string userName, string Password)
        {
            clsUser user = clsUser.Find(userName);

            if (user == null)
                return enLoginResult.UserNameError;

            else if (user.Password != Password)
                return enLoginResult.PasswordError;

            else if (!user.isActive)
                return enLoginResult.NotActive;

            else
            {
                clsGlobal.CurrentUser = user;
                return enLoginResult.Successful;
            }
                
        }

        static public void LogoutCurrentUser()
        {
            clsGlobal.CurrentUser = null;
        }
        public void Logout()
        {
            if (this == clsGlobal.CurrentUser)
                clsGlobal.CurrentUser = null;
            else
                throw new Exception($"this user with {this.ID} ID is not the Current User ! ");
        }
        static public bool IsCurrentUser(clsUser user)
        {
            return clsGlobal.CurrentUser == user;
        }

    }
}
