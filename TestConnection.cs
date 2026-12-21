using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OracleClient;
using System.Linq;
using System.Web;

namespace Product_Management_ADO
{
    public class TestConnection
    {
        public void TestConnectDB()
        {
            string connString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            using(OracleConnection conn = new OracleConnection(connString))
            {
                conn.Open();

                Console.WriteLine("Oracle Database Connected Successfully!");   
            }
        }
    }
}