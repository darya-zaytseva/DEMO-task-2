using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace BikeDrive
{
    public static class UserRepository
    {
        public static CurrentUser Authenticate(string login, string password)
        {
            const string sql =
                "SELECT u.ID, u.FullName, r.Title AS RoleTitle " +
                "FROM AppUser u " +
                "JOIN Role r ON r.ID = u.RoleID " +
                "WHERE u.Login = @Login " +
                "AND u.Password COLLATE Latin1_General_CS_AS = @Password";
            using (SqlConnection connection = Database.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Login", login);
                command.Parameters.AddWithValue("@Password", password);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }
                    var user = new CurrentUser();
                    user.Id = Convert.ToInt32(reader["ID"]);
                    user.FullName = Convert.ToString(reader["FullName"]);
                    user.Role = ParseRole(Convert.ToString(reader["RoleTitle"]));
                    return user;
                }
            }
        }
        private static UserRole ParseRole(string roleTitle)
        {
            switch (roleTitle)
            {
                case "Администратор":
                    return UserRole.Admin;
                case "Менеджер":
                    return UserRole.Manager;
                default:
                    return UserRole.Client;
            }
        }
    }
}
