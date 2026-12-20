using System;
using System.Collections.Generic;
using HRMApp.Gateway;
using HRMApp.Models;

namespace HRMApp.Manager
{
    public class CatItemManager
    {
        CatItemGateway catItemGateway;

        public CatItemManager()
        {
            catItemGateway = new CatItemGateway();
        }

        public Alert Save(CatItem catItem)
        {
            try
            {
                int rowAffected = catItemGateway.Save(catItem);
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

        public Alert Edit(CatItem catItem)
        {
            try
            {
                int rowAffected = catItemGateway.Edit(catItem);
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
                int rowAffected = catItemGateway.Delete(iD);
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

        public List<CatItem> GetAllCatItem()
        {
            return catItemGateway.GetAllCatItem();
        }

        public CatItem GetCatItemById(int iD)
        {
            return catItemGateway.GetCatItemById(iD);
        }

        public List<CatItem> GetAllCatItemByCat(string cat)
        {
            return catItemGateway.GetAllCatItemByCat(cat);
        }

    }
}