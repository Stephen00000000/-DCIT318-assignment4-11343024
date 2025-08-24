using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PharmacyInventorySystem
{
    public static class DBHelper
    {
        private static readonly string connStr = ConfigurationManager.ConnectionStrings["PharmacyDBConnectionString"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }
    }
}
