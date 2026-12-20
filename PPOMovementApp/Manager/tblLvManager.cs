using System;
using System.Collections.Generic;
using HRMApp.Gateway;
using HRMApp.Models;
using HRMApp.Models.ViewModels;

namespace HRMApp.Manager
{
    public class tblLvManager
    {
        tblLvGateway tblLvGateway;

        public tblLvManager()
        {
            tblLvGateway = new tblLvGateway();
        }

        public Alert Save(tblLv tblLv)
        {
            try
            {
                int rowAffected = tblLvGateway.Save(tblLv);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Saved");
                }
                return new Alert("warning", "Not Saved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Save Failed");
                throw;
            }
        }

        public Alert Edit(tblLv tblLv)
        {
            try
            {
                int rowAffected = tblLvGateway.Edit(tblLv);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Updated");
                }
                return new Alert("warning", "Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Update Failed");
                throw;
            }
        }

        public Alert Delete(int iD)
        {
            try
            {
                int rowAffected = tblLvGateway.Delete(iD);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Deleted");
                }
                return new Alert("warning", "Not Deleted");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Delete Failed");
                throw;
            }
        }

        public List<tblLv> GetAllLeaveByEmpId(string empId)
        {
            return tblLvGateway.GetAllLeaveByEmpId(empId);
        }

        public tblLv GettblLvById(int iD)
        {
            return tblLvGateway.GettblLvById(iD);
        }

        public Alert ProcLeaveBalance(string empID, DateTime fromDate, DateTime toDate, string description)
        {
            try
            {
                int rowAffected = tblLvGateway.ProcLeaveBalance(empID, fromDate, toDate, description);
                return new Alert("success", "Processed");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Delete Failed");
                throw;
            }
        }

        public LeaveBalance GetLeaveBalanceById(string empID)
        {
            return tblLvGateway.GetLeaveBalanceById(empID);
        }

        public List<VwLv> GetAllLeaveApp(string condition = "")
        {
            return tblLvGateway.GetAllLeaveApp(condition);
        }

        public Alert ApproveLeave(string selected)
        {
            try
            {
                int rowAffected = tblLvGateway.ApproveLeave(selected);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Approved");
                }
                return new Alert("warning", "Not Approved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Approve Failed");
                throw;
            }
        }

        public int GetNewAppCount()
        {
            return tblLvGateway.GetNewAppCount();
        }
    }
}