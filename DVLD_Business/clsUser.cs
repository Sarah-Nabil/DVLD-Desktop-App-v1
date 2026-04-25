using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsUser
     {

        public enum enPermissions
        {
            eAll = -1, pDrivingLicenseServices = 1, pManageApplications = 2,
            pDetainLicense = 4, pManageApplicationTypes = 8, pManageTestTypes = 16,
            pManagePeople = 32, pManageDrivers = 64, pManageUsers = 128,
            pAccountSettings = 256, pVehiclePlates = 512, pManageVehicles = 1024,
            pManagePermissions = 2048, pManageQuestions = 4096

        }



        public enum enMode { Add = 0, Update = 1 };
         public enMode Mode = enMode.Add;

      
        public int UserID { get; set; }
        public int PersonID { get; set; }

        public clsPerson Person { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public int Permissions { get; set; }    


        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
            this.Permissions = 0;
            
            Mode= enMode.Add;

        }

        private clsUser(int UserID,int PersonID,string UserName,string Password,bool IsActive,int Permissions)
        {
            this.UserID =UserID;
            this.PersonID = PersonID;
            this.Person = clsPerson.Find(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Permissions = Permissions;

            Mode = enMode.Update;

        }




        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.PersonID, this.UserName,
                this.Password, this.IsActive,this.Permissions);

            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.UserName,
                this.Password, this.IsActive, this.Permissions);
        }


        public static clsUser Find(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;
            int Permissions = 0;

            bool isFound = clsUserData.GetUserByID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive, ref Permissions);

            if (isFound)
                return new clsUser(UserID, PersonID, UserName, Password, IsActive, Permissions);
            else
                return null;
        }

        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;
            int Permissions = 0;

            bool IsFound = clsUserData.GetUserInfoByPersonID
                                (PersonID, ref UserID, ref UserName, ref Password, ref IsActive, ref Permissions);

            if (IsFound)
                //we return new object of that User with the right data
                return new clsUser(UserID, PersonID, UserName, Password, IsActive, Permissions);
            else
                return null;
        }

        public static clsUser Find(string UserName, string Password)
        {
            int UserID = -1, PersonID = -1;
            bool IsActive = false;
            int Permissions = 0;

            bool isFound = clsUserData.GetUserInfoByUserNameAndPassword(UserName, Password, ref UserID, ref PersonID, ref IsActive, ref Permissions);

            if (isFound)
                return new clsUser(UserID, PersonID, UserName, Password, IsActive, Permissions);
            else
                return null;
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddNewUser())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateUser();

            }

            return false;
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }

        public static bool IsUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }

        public static bool IsUserExistByPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            return clsUserData.ChangePassword(UserID, NewPassword);
        }

        public bool CheckAccessPermission(enPermissions Permission)
        {
            if (this.Permissions == (int)enPermissions.eAll)
                return true;
            if (((int)Permission & this.Permissions) == (int)Permission)
                return true;
            else
                return false;
        }



    }




}
    


















