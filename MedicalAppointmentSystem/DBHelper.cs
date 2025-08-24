using System;
using System.Configuration;
using System.Data.SqlClient;

namespace MedicalAppointmentSystem
{
    public static class DBHelper
    {
        private static readonly string connStr = ConfigurationManager.ConnectionStrings["MedicalDBConnectionString"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }
    }
}
