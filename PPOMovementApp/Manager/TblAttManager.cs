using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HRMApp.Gateway;
using HRMApp.Models.ViewModels;

namespace HRMApp.Manager
{
    public class TblAttManager
    {
        TblAttGateway tblAttGateway = new TblAttGateway();
        public TblAttManager()
        {
            tblAttGateway= new TblAttGateway();
        }
        public List<VwTempJobMin> GetJobCard(string empId, string fromDate, string toDate)
        {
            return tblAttGateway.GetJobCard(empId, fromDate,toDate);
        }

    }
}