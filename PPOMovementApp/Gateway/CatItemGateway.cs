using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMApp.Models;

namespace HRMApp.Gateway
{
    public class CatItemGateway:Gateway
    {
        public int Save(CatItem catItem)
        {
            Query = "INSERT INTO CatItem VALUES(@cat,@item)";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@cat", catItem.Cat);
            Command.Parameters.AddWithValue("@item", catItem.Item);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }
        public int Edit(CatItem catItem)
        {
            Query = "UPDATE CatItem SET Cat=@cat, Item=@item WHERE ID=@iD";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@iD", catItem.ID);
            Command.Parameters.AddWithValue("@cat", catItem.Cat);
            Command.Parameters.AddWithValue("@item", catItem.Item);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public int Delete(int iD)
        {
            Query = "DELETE CatItem WHERE ID=@iD";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@iD", iD);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public List<CatItem> GetAllCatItem()
        {
            try
            {
                Query = "SELECT * FROM CatItem ORDER BY Cat,Item";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                List<CatItem> catItemList = new List<CatItem>();

                while (Reader.Read())
                {
                    CatItem catItem = new CatItem();

                    catItem.ID = (int)Reader["ID"];
                    catItem.Cat = Reader["Cat"].ToString();
                    catItem.Item = Reader["Item"].ToString();

                    catItemList.Add(catItem);
                }
                Reader.Close();
                Connection.Close();
                return catItemList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get CatItem List");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }

        public List<CatItem> GetAllCatItemByCat(string cat)
        {
            try
            {
                Query = "SELECT * FROM CatItem WHERE Cat=@cat";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@cat", cat);

                Connection.Open();
                Reader = Command.ExecuteReader();

                List<CatItem> catItemList = new List<CatItem>();

                while (Reader.Read())
                {
                    CatItem catItem = new CatItem();

                    catItem.ID = (int)Reader["ID"];
                    catItem.Cat = Reader["Cat"].ToString();
                    catItem.Item = Reader["Item"].ToString();

                    catItemList.Add(catItem);
                }
                Reader.Close();
                Connection.Close();
                return catItemList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get CatItem List");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }

        public CatItem GetCatItemById(int iD)
        {
            try
            {
                Query = "SELECT * FROM CatItem WHERE ID=@iD";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                CatItem catItem = new CatItem();

                while (Reader.Read())
                {
                    catItem.ID = (int)Reader["ID"];
                    catItem.Cat = Reader["Cat"].ToString();
                    catItem.Item = Reader["Item"].ToString();
                }

                Reader.Close();
                Connection.Close();
                return catItem;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get CatItem");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }


    }
}