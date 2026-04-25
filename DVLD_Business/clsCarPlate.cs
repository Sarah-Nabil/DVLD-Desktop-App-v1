using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsCarPlate
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public enum enPlateStatus { Active = 1, Assigned = 2, Reserved = 3, Cancelled = 4 };
        
        public int PlateID { get; set; }
        public string PlateNumber { get; set; }
        public int VehicleID { get; set; }
        public clsVehicle VehicleInfo { get; }
        public DateTime IssueDate { get; set; }
        public string PlateStatus { get; set; }
        public string Notes { get; set; }

        //public string PlateStatusText
        //{
        //    get
        //    {
        //        return _GetPlateStatusText(this.PlateStatus);
        //    }
        //}
        public clsCarPlate()
        {
            this.PlateID = -1;
            this.PlateNumber = "";
            this.VehicleID = -1;
            this.IssueDate = DateTime.Now;
            this.PlateStatus = enPlateStatus.Active.ToString(); 
            this.Notes = "";
            Mode = enMode.AddNew;
        }

        private clsCarPlate(int PlateID, string PlateNumber, int VehicleID,
            DateTime IssueDate, string PlateStatus, string Notes)
        {
            this.PlateID = PlateID;
            this.PlateNumber = PlateNumber;
            this.VehicleID = VehicleID;
            this.VehicleInfo = clsVehicle.FindByVehicleID(this.VehicleID);
            this.IssueDate = IssueDate;
            this.PlateStatus = PlateStatus;
            this.Notes = Notes;
            Mode = enMode.Update;
        }

        public static clsCarPlate Find(int PlateID)
        {
            int VehicleID = -1;
            string PlateNumber = "", PlateStatus = "", Notes = "";
            DateTime IssueDate = DateTime.Now;

            bool IsFound = clsCarPlateData.GetCarPlateByID(PlateID, ref PlateNumber, ref VehicleID,
                ref IssueDate, ref PlateStatus, ref Notes);

            if(IsFound)
            {
                return new clsCarPlate(PlateID, PlateNumber, VehicleID, IssueDate, PlateStatus, Notes); 
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllPlates()
        {
            return clsCarPlateData.GetAllCarPlates();
        }


        private bool _AddPlate()
        {

            this.PlateID=clsCarPlateData.AddNewCarPlate(this.PlateNumber,this.VehicleID,this.PlateStatus,this.Notes);

            return (this.PlateID != -1);


        }


        private bool _UpdatePLate()
        {

            return clsCarPlateData.UpdateCarPlate(this.PlateID,this.PlateNumber,this.VehicleID,this.PlateStatus,this.Notes);

        }

        public bool Save()
        {

            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddPlate())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;   
                    }

                case enMode.Update:
                    return _UpdatePLate();


            }
            return false;   

        }


        public static bool DeleteCarPlate(int PlateID)
        {
            return clsCarPlateData.DeleteCarPlate(PlateID);
        }

    }
}
