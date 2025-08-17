using NAJA_Food.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAJA_Food.Repository
{
    public class CategoryRepository
    {
        private readonly string connectionString = "Server=.;Database=NAJA_STORE;Integrated Security=True;Encrypt=False;";
        public List<Category> GetCategories()
        {
            List<Category> categories = new List<Category>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM tbCategories";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Category category = new Category(
                            (int)reader["id"],
                            reader["category"].ToString(),
                            reader["status"].ToString(),
                            (DateTime)reader["date_create"]
                        );
                        categories.Add(category);
                    }
                }
            }

            return categories;
        }
        public bool AddCategory(Category category)
        {


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO tbCategories (category, status, date_create) " +
                               "VALUES (@category, @status, @date); SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@category", category.CategoryName);
                    cmd.Parameters.AddWithValue("@status", category.Status);
                    cmd.Parameters.AddWithValue("@date", category.DateCreated);

                    var result = cmd.ExecuteScalar();
                    return result != null && Convert.ToInt32(result) > 0;
                }
            }
        }
        public bool UpdateCategory(Category category)
        {


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE tbCategories SET category = @category, status = @status " +
                              "WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@category", category.CategoryName);
                    cmd.Parameters.AddWithValue("@status", category.Status);
                    cmd.Parameters.AddWithValue("@id", category.Id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        public bool DeleteCategory(int categoryId)
        {


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM tbCategories WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", categoryId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
