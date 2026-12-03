using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace BikeDrive
{
    public static class Database
    {
        private const string ConnectionString = @"Server=.\SQLEXPRESS;Database=BikeDriveDB;Trusted_Connection=True;Connection Timeout=5;";
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
