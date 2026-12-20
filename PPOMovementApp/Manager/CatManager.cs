using System;
using System.Collections.Generic;
using HRMApp.Gateway;
using HRMApp.Models;

namespace HRMApp.Manager
{
    public class CatManager
    {
        CatGateway catGateway;

        public CatManager()
        {
            catGateway = new CatGateway();
        }

        public Alert Save(Cat cat)
        {
            try
            {
                int rowAffected = catGateway.Save(cat);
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

        public Alert Edit(Cat cat)
        {
            try
            {
                int rowAffected = catGateway.Edit(cat);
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
                int rowAffected = catGateway.Delete(iD);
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

        public List<Cat> GetAllCat()
        {
            return catGateway.GetAllCat();
        }

        public Cat GetCatById(int iD)
        {
            return catGateway.GetCatById(iD);
        }

    }
}