using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMApp.Models;

namespace HRMApp.Gateway
{
    public class TblLvAppGateway:Gateway
    {

        public int Save(Cat cat)
        {
            Query = "INSERT INTO Cat VALUES(@catName)";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@catName", cat.CatName);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public int Edit(Cat cat)
        {
            Query = "UPDATE Cat SET CatName=@catName WHERE ID=@iD";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@iD", cat.ID);
            Command.Parameters.AddWithValue("@catName", cat.CatName);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public int Delete(int iD)
        {
            Query = "DELETE Cat WHERE ID=@iD";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@iD", iD);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public Cat GetCatById(int iD)
        {
            try
            {
                Query = "SELECT * FROM Cat WHERE ID=@iD";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                Cat cat = new Cat();

                while (Reader.Read())
                {
                    cat.ID = (int)Reader["ID"];
                    cat.CatName = Reader["CatName"].ToString();
                }

                Reader.Close();
                Connection.Close();
                return cat;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get Cat");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }
        public List<Cat> GetAllCat()
        {
            try
            {
                Query = "SELECT * FROM Cat ORDER BY CatName";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                List<Cat> catList = new List<Cat>();

                while (Reader.Read())
                {
                    Cat cat = new Cat();

                    cat.ID = (int)Reader["ID"];
                    cat.CatName = Reader["CatName"].ToString();

                    catList.Add(cat);
                }
                Reader.Close();
                Connection.Close();
                return catList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get Cat List");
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