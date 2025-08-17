using NAJA_Food.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NAJA_Food.Pages
{
    public partial class PageShoping : UserControl
    {
        string ConnectionString = "Server=.;Database=NAJA_STORE;Integrated Security=True;Encrypt=False;";
        private decimal subtotal = 0;
        private Dictionary<int, itemOrder> orderItems = new Dictionary<int, itemOrder>();
        public PageShoping()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connect = new SqlConnection(ConnectionString))
                {
                    connect.Open();
                    string selectData = "SELECT * FROM tbProducts WHERE status = 'Active'";

                    using (SqlCommand command = new SqlCommand(selectData, connect))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        flowLayoutPanel1.Controls.Clear();
                        ProductFactory productFactory = new ProductFactory();

                        foreach (DataRow row in dataTable.Rows)
                        {
                            int id = row["id"] != DBNull.Value ? (int)row["id"] : 0;
                            string name = row["pro_name"] != DBNull.Value ? row["pro_name"].ToString() : "N/A";
                            string price = row["price"] != DBNull.Value ? $"${row["price"].ToString()}" : "0.00";
                            Image image = LoadProductImage(row["image"].ToString());

                            var card = productFactory.CreateProductCard(id, name, price, image);
                            card.onAction += (sender, e) =>
                            {
                                var clickedCard = (cardProduct)sender;
                                AddToOrder(clickedCard.id, clickedCard.proName, clickedCard.Price);
                            };

                            flowLayoutPanel1.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex}", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private Image LoadProductImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                return null;

            try
            {
                return Image.FromFile(imagePath);
            }
            catch (Exception)
            {
                return null;
            }
        }
        private void AddToOrder(int productId, string productName, string priceText)
        {
            decimal price = ParsePrice(priceText);

            if (orderItems.TryGetValue(productId, out var existingItem))
            {
                existingItem.Quantity++;
                existingItem.UpdateAmount();
            }
            else
            {
                var newItem = new itemOrder
                {
                    ProductId = productId,
                    ProductName = productName,
                    Price = price,
                    Quantity = 1
                };

                newItem.OnRemove += (sender, e) => RemoveFromOrder((itemOrder)sender);
                newItem.OnQuantityChanged += (sender, e) => UpdateOrderTotals();
                flowLayoutPanel2.Controls.Add(newItem);
                orderItems.Add(productId, newItem);
            }

            UpdateOrderTotals();
        }
        private decimal ParsePrice(string priceText)
        {
            if (priceText.StartsWith("$"))
                priceText = priceText.Substring(1);

            decimal.TryParse(priceText, out decimal price);
            return price;
        }
        private void RemoveFromOrder(itemOrder item)
        {
            flowLayoutPanel2.Controls.Remove(item);
            orderItems.Remove(item.ProductId);
            UpdateOrderTotals();
        }
        private void SetActiveButton(Button clickedButton)
        {
            var buttons = new List<Button> { BtnAll, BtnBreakfast, BtnLunch, BtnDinner, BtnDrink };
            foreach (var button in buttons)
            {
                button.BackColor = Color.Transparent;
                button.ForeColor = Color.White;
            }

            clickedButton.BackColor = Color.FromArgb(0, 192, 0);
            clickedButton.ForeColor = Color.White;
        }

        private void UpdateOrderTotals()
        {
            subtotal = orderItems.Values.Sum(item => item.Price * item.Quantity);
            lbSubtotal.Text = $"${subtotal:0.00}";
            lbTotal.Text = $"${subtotal:0.00}";
        }
        

        private void BtnClear_Click(object sender, EventArgs e)
        {

        }

        private void BtnDrink_Click(object sender, EventArgs e) => SetActiveButton(BtnDrink);


        private void BtnDinner_Click(object sender, EventArgs e) => SetActiveButton(BtnDinner);


        private void BtnLunch_Click(object sender, EventArgs e) => SetActiveButton(BtnLunch);


        private void BtnBreakfast_Click(object sender, EventArgs e) => SetActiveButton(BtnBreakfast);


        private void BtnAll_Click(object sender, EventArgs e) => SetActiveButton(BtnAll);


        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (orderItems.Count == 0)
            {
                MessageBox.Show("No items in the order!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveOrderToDatabase();
                orderItems.Clear();
                flowLayoutPanel2.Controls.Clear();
                UpdateOrderTotals();
                MessageBox.Show("Payment successfully submitted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving Payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SaveOrderToDatabase()
        {
            List<string> productIds = orderItems.Values.Select(item => item.ProductId.ToString()).ToList();
            List<string> quantities = orderItems.Values.Select(item => item.Quantity.ToString()).ToList();
            List<string> prices = orderItems.Values.Select(item => item.Price.ToString("0.00")).ToList();

            using (SqlConnection connect = new SqlConnection(ConnectionString))
            {
                connect.Open();
                string insertOrder = @"INSERT INTO tbPayment 
                            (products_list, quantities_list, prices_list, subtotal, total, order_date) 
                            VALUES (@Products, @Quantities, @Prices, @Subtotal, @Total, @OrderDate)";

                using (SqlCommand command = new SqlCommand(insertOrder, connect))
                {
                    command.Parameters.AddWithValue("@Products", string.Join(",", productIds));
                    command.Parameters.AddWithValue("@Quantities", string.Join(",", quantities));
                    command.Parameters.AddWithValue("@Prices", string.Join(",", prices));
                    command.Parameters.AddWithValue("@Subtotal", subtotal);
                    command.Parameters.AddWithValue("@Total", subtotal);
                    command.Parameters.AddWithValue("@OrderDate", DateTime.Now);

                    command.ExecuteNonQuery();
                }
            }
        }
        public class ProductFactory
        {
            public cardProduct CreateProductCard(int id, string name, string price, Image image)
            {
                return new cardProduct
                {
                    id = id,
                    proName = name,
                    Price = price,
                    Picture = image
                };
            }
        }
    }
}

