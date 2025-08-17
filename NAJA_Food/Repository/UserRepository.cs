using NAJA_Food.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAJA_Food.Repository
{
    public class UserRepository
    {
        private readonly string connectionString = "Server=.;Database=NAJA_STORE;Integrated Security=True;Encrypt=False;";
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM tbUsers";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        User user = new User(
                            (int)reader["id"],
                            reader["username"].ToString(),
                            reader["password"].ToString(),
                            reader["role"].ToString(),
                            reader["profile"].ToString(),
                            reader["status"].ToString(),
                            (DateTime)reader["date_reg"]
                        );
                        users.Add(user);
                    }
                }
            }

            return users;
        }
        public bool AddUser(User user)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO tbUsers (username, password, role, profile, status, date_reg) VALUES (@username, @password, @role, @profile, @status, @date)";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.Parameters.AddWithValue("@profile", user.Profile);
                    cmd.Parameters.AddWithValue("@status", user.Status);
                    cmd.Parameters.AddWithValue("@date", user.DateRegistered);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool UpdateUser(User user)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE tbUsers SET username = @username, password = @password, role = @role, profile = @profile, status = @status WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", user.ID);
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                    cmd.Parameters.AddWithValue("@role", user.Role);
                    cmd.Parameters.AddWithValue("@profile", user.Profile);
                    cmd.Parameters.AddWithValue("@status", user.Status);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool DeleteUser(int userId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM tbUsers WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
