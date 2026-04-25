using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD_Business
{
    public class clsDetainedLicense
    {

        public enum enMode { Add = 0, Update = 1 };
        public enMode Mode =enMode.Add;


        public int DetainedID { get; set; }

        public int LicenseID { get; set; }
        public DateTime DetainedDate { get; set; }
        public float FineFees { get; set; }   

        public int CreatedByUserID { get; set; }

        public clsUser CreatedByUserInfo { get; set; }

        public bool IsReleased { get; set; }    

        public DateTime ReleasedDate { get; set; }

        public int ReleasedByUserID { get; set; }

        public clsUser ReleasedByUserInfo { get; set; }
        public int ReleasedByApplicationID { get; set; }




        public clsDetainedLicense()
        {
            this.DetainedID = -1;
            this.LicenseID = -1;
            this.DetainedDate = new DateTime();
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleasedDate = DateTime.MaxValue;
            this.ReleasedByUserID = -1;
            this.ReleasedByApplicationID = -1;
            Mode = enMode.Add;
        }



        public clsDetainedLicense(int DetainID,
            int LicenseID, DateTime DetainDate,
            float FineFees, int CreatedByUserID,
            bool IsReleased, DateTime ReleaseDate,
            int ReleasedByUserID, int ReleaseApplicationID)

        {
            this.DetainedID = DetainID;
             this.LicenseID = LicenseID;
            this.DetainedDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleasedDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleasedByApplicationID = ReleaseApplicationID;
          this.CreatedByUserInfo = clsUser.Find(CreatedByUserID);
          this.ReleasedByUserInfo = clsUser.Find(ReleasedByUserID);
            Mode = enMode.Update;
        }


     private bool _AddNewDetainedLicense()
        {
            this.DetainedID = clsDetainedLicenseData.AddNewDetainedLicense(this.LicenseID, this.DetainedDate,
                this.FineFees, this.CreatedByUserID);
            return (this.DetainedID != -1);
        }
        private bool _UpdateDetainedLicense()
        {
            return clsDetainedLicenseData.UpdateDetainedLicense(this.DetainedID, this.LicenseID, this.DetainedDate,
                this.FineFees, this.CreatedByUserID); 
        }


        public bool Save()
        {
            switch(Mode)
            {
                case enMode.Add:
                    if (_AddNewDetainedLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateDetainedLicense();
              
            }   

            return false;

        }


        public static clsDetainedLicense Find(int DetainedID)
        {
            int LicenseID = -1; DateTime DetainDate = DateTime.Now;
            float FineFees = 0;   int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.Now; 
            int ReleasedByUserID = -1;   int ReleaseApplicationID = -1;

            if(clsDetainedLicenseData.GetDetainedLicenseInfoByID(DetainedID,ref LicenseID,ref DetainDate,ref FineFees,ref CreatedByUserID,ref IsReleased,
                ref ReleaseDate,ref ReleasedByUserID,ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainedID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased,
                    ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            else
            {
                    return null;
            }





        }
        public static clsDetainedLicense FindByLicenseID(int LicenseID)
        {
            int DetainedID = -1; DateTime DetainDate = DateTime.Now;
            float FineFees = 0; int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.Now;
            int ReleasedByUserID = -1; int ReleaseApplicationID = -1;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(LicenseID, ref DetainedID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased,
                ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainedID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased,
                    ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            else
            {
                return null;
            }


        }



        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();

        }


        public static bool IsLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(LicenseID);

        }

        public  bool IsLicenseDetained()
        {
            return clsDetainedLicenseData.IsLicenseDetained(this.LicenseID);

        }

        public  bool ReleaseDetainedLicense( int ReleasedByUserID, int ReleaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainedID, ReleasedByUserID, ReleaseApplicationID);


        }













    }
}
