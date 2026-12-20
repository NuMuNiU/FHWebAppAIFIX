using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Configuration;

namespace HRMApp.Gateway
{
    public class Gateway
    {
        //private string conString = WebConfigurationManager.ConnectionStrings["PPOMCon"].ConnectionString;

        private string server = WebConfigurationManager.AppSettings["svr"];

        private string database = WebConfigurationManager.AppSettings["db"]; //Database Name from config file
        //private string database = (string)HttpContext.Current.Session["dbn"]; //Database Name from database selection

        private string user = WebConfigurationManager.AppSettings["usr"];
        private string password = WebConfigurationManager.AppSettings["pwd"];

        private string conString;

        public SqlConnection Connection { get; set; }
        public SqlCommand Command { get; set; }
        public SqlDataReader Reader { get; set; }
        public string Query { get; set; }

        public Gateway()
        {
            if (password == "a")
            {
                password = "atl@sql";
            }

            conString = "Data Source=" + server + ";Initial Catalog=" + database + ";Persist Security Info=True;User ID=" + user + ";Password=" + password + "";
            Connection = new SqlConnection(conString);
        }

        public void ConnectionOpen()
        {
            try
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
                Connection.Open();
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Open Connection");
            }
        }
        public void ConnectionClose()
        {
            try
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Close Connection");
            }
        }

        public void ReaderClose()
        {
            try
            {
                if (Reader.IsClosed == false)
                {
                    Connection.Close();
                }
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Close Connection");
            }

        }
    }
}