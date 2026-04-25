using DVLD_Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Project_V1.Global_Classes
{
    public class clsCheckPermissions
    {
        public static bool CheckPermission(clsUser.enPermissions Permission,clsUser CurrentUser)
        {
            if (!CurrentUser.CheckAccessPermission(Permission))
            {
                return false;
            }
            else
            {
                return true;
            }

        }

    }




}
