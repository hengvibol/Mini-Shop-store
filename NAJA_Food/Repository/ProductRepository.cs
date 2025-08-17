using NAJA_Food.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace NAJA_Food.Repository
{
    public class ProductRepository
    {
        private readonly string connectionString = "Server=.;Database=NAJA_STORE;Integrated Security=True;Encrypt=False;";

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM tbProducts";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        int id = (int)reader["id"];
                        string proCode = reader["pro_code"].ToString();
                        string proName = reader["pro_name"].ToString();
                        string category = reader["category"].ToString();
                        int stock = Convert.ToInt32(reader["stock"]);
                        decimal price = Convert.ToDecimal(reader["price"]);
                        string status = reader["status"].ToString();
                        string image = reader["image"].ToString();
                        DateTime dateCreated = Convert.ToDateTime(reader["date_insert"]);

                        
                        DateTime? dateUpdated = reader.IsDBNull(reader.GetOrdinal("date_update"))
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["date_update"]);

                        Product product = new Product(
                            id, proCode, proName, category, stock, price, status, image, dateCreated, dateUpdated
                        );

                        products.Add(product);
                    }
                }
            }

            return products;
        }


        public bool AddProduct(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO tbProducts 
                                 (pro_code, pro_name, category, stock, price, status, image, date_insert, date_update)
                                 VALUES (@procode, @proname, @category, @stock, @price, @status, @image, @date_insert, @date_update)";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    
                    cmd.Parameters.AddWithValue("@procode", product.Procode);
                    cmd.Parameters.AddWithValue("@proname", product.Proname);
                    cmd.Parameters.AddWithValue("@category", product.Category);
                    cmd.Parameters.AddWithValue("@stock", product.Stock);
                    cmd.Parameters.AddWithValue("@price", product.Price);
                    cmd.Parameters.AddWithValue("@status", product.Status);
                    cmd.Parameters.AddWithValue("@image", product.Image);
                    cmd.Parameters.AddWithValue("@date_insert", product.DateInsert);
                    cmd.Parameters.AddWithValue("@date_update",
                    product.DateUpdate.HasValue ? (object)product.DateUpdate.Value : DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateProduct(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"UPDATE tbProducts SET 
                                 pro_code = @procode, pro_name = @proname, category = @category, 
                                 stock = @stock, price = @price, status = @status, image = @image, 
                                 date_update = @date_update 
                                 WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                   
                    cmd.Parameters.AddWithValue("@id", product.ID);
                    cmd.Parameters.AddWithValue("@procode", product.Procode);
                    cmd.Parameters.AddWithValue("@proname", product.Proname);
                    cmd.Parameters.AddWithValue("@category", product.Category);
                    cmd.Parameters.AddWithValue("@stock", product.Stock);
                    cmd.Parameters.AddWithValue("@price", product.Price);
                    cmd.Parameters.AddWithValue("@status", product.Status);
                    cmd.Parameters.AddWithValue("@image", product.Image);
                    cmd.Parameters.AddWithValue("@date_update",
                    product.DateUpdate.HasValue ? (object)product.DateUpdate.Value : DBNull.Value);


                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteProduct(int productId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM tbProducts WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", productId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
