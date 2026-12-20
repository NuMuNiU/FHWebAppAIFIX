using System.Collections.Generic;
using HRMApp.Gateway;
using HRMApp.Models;

namespace HRMApp.Manager
{
    public class tblEmpManager
    {
        tblEmpGateway tblEmpGateway;

        public tblEmpManager()
        {
            tblEmpGateway = new tblEmpGateway();
        }

        public Alert EmpToUser(string selected)
        {
            int rowAffected = tblEmpGateway.EmpToUser(selected);

            if (rowAffected > 0)
            {
                return new Alert("success", "Saved");
            }
            return new Alert("warning", "Not Saved");
        }

        public tblEmp GettblEmpById(string empID)
        {
            return tblEmpGateway.GettblEmpById(empID);
        }

        public List<tblEmp> GetAlltblEmp(string condition = "")
        {
            return tblEmpGateway.GetAlltblEmp(condition);
        }
    }
}