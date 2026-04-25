using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsVehicle
    {

        public enum enMode { Add=0,Update=1};
         enMode _Mode = enMode.Add;
        public int VehicleID { set; get; }
        public string VehicleType { set; get; }
        public string VehicleModel { set; get; }
        public string VehicleColor { set; get; }
        public string VehiclePlateNumber { set; get; }
        public int PersonID { set; get; }
        public clsVehicle()
        {
            this.VehicleID = -1;
            this.VehicleType = "";
            this.VehicleModel = "";
            this.VehicleColor = "";
            this.VehiclePlateNumber = "";
            this.PersonID = -1;
            _Mode = enMode.Add;
        }


        private clsVehicle(int VehicleID, string VehicleType, string VehicleModel, string VehicleColor, string VehiclePlateNumber, int PersonID)
        {
            this.VehicleID = VehicleID;
            this.VehicleType = VehicleType;
            this.VehicleModel = VehicleModel;
            this.VehicleColor = VehicleColor;
            this.VehiclePlateNumber = VehiclePlateNumber;
            this.PersonID = PersonID;
            _Mode = enMode.Update;
        }

        public static clsVehicle FindByVehicleID(int VehicleID)
        {
            string VehicleType="", VehicleModel="", VehicleColor="", VehiclePlateNumber="";
            int PersonID = -1;

          bool IsFound = clsVehicleData.GetVehicleInfoByID(VehicleID, ref VehicleType, ref VehicleModel, ref VehicleColor, ref VehiclePlateNumber, ref PersonID);
            if (IsFound)
            {
                return new clsVehicle(VehicleID, VehicleType, VehicleModel, VehicleColor, VehiclePlateNumber, PersonID);
            }
            else
            {
                return null;
            }
        }


        public static clsVehicle FindByVehiclePlateNumber(string VehiclePlateNumber)
        {


            int VehicleID = -1, PersonID = -1;
            string VehicleType = "", VehicleModel = "", VehicleColor = "";
            bool IsFound = clsVehicleData.GetVehicleInfoByPlateNumber(VehiclePlateNumber, ref VehicleID, ref VehicleType,
                                                    ref VehicleModel, ref VehicleColor, ref PersonID);
            if (IsFound)
            {
                return new clsVehicle(VehicleID, VehicleType, VehicleModel, VehicleColor, VehiclePlateNumber, PersonID);
            }
            else
            {
                return null;
            }
        }


        private bool _AddNewVehicle()
        {
           this.VehicleID = clsVehicleData.AddNewVehicle(this.VehicleType, this.VehicleModel, this.VehicleColor,
                this.VehiclePlateNumber, this.PersonID);
            return (this.VehicleID != -1);
        }

        private bool _UpdateVehicleInfo()
        {
            return clsVehicleData.UpdateVehicleInfo(this.VehicleID, this.VehicleType, this.VehicleModel, this.VehicleColor,
               this.VehiclePlateNumber, this.PersonID);

        }

        public bool Save()
        {
           switch(_Mode)
            {
                case enMode.Add:
                    
                    if(_AddNewVehicle())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }   


                   case enMode.Update:
                    return _UpdateVehicleInfo();
            }

            return false;
        }


        public static DataTable GetAllVehicles ()
        {
            return clsVehicleData.GetAllVehicles();

        }

        public static bool DeleteVehicles(int VehicleID)
        {
            return clsVehicleData.DeleteVehicle(VehicleID);
        }   




    }
}
