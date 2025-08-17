using NAJA_Food.Controllers;
using NAJA_Food.Models;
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
    public partial class PageProducts : UserControl
    {
        private readonly string connection = "Server=.;Database=NAJA_STORE;Integrated Security=True;Encrypt=False;";
        private readonly ProductController _productController;
        private string _imagePath = string.Empty;
        private int _selectedUserId = 0;
        public PageProducts()
        {
            InitializeComponent();
            
        }
        public PageProducts(ProductController productController): this()
        {
            _productController = productController ?? throw new ArgumentNullException(nameof(productController));
            DisplayProducts();
            InitializeComboBoxes();
            ConfigureDataGridView();
        }

        private void DisplayProducts()
        {
            try
            {
                var prodcucts = _productController.GetAllProducts();
                dataGridView.DataSource = prodcucts;
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Failed to load products: {ex.Message}");
            }
        }
        private void InitializeComboBoxes()
        {
            cmbCategory.Items.Clear();
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                string selectCat = "SELECT category FROM tbCategories WHERE status = 'Active'";

                using (SqlCommand cmd = new SqlCommand(selectCat, connect))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbCategory.Items.Add(reader["category"].ToString());
                        }
                    }
                }
            }
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList; 
            cmbStatus.Items.AddRange(new[] { "Active", "Inactive" });
            cmbStatus.SelectedIndex = 0;
        }

        private void ConfigureDataGridView()
        {
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;

            
        }
        void ClearForm()
        {
            txtCode.Clear();
            txtname.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            pictureBox.Image = null;
            _imagePath = string.Empty;
            _selectedUserId = 0;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
        }
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                ShowErrorMessage("Code cannot be empty");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtname.Text))
            {
                ShowErrorMessage("Name cannot be empty");
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                ShowErrorMessage("Please enter a valid price (must be positive number)");
                return false;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                ShowErrorMessage("Please enter a valid stock quantity (must be non-negative integer)");
                return false;
            }

            if (cmbStatus.SelectedIndex == -1 || cmbCategory.SelectedIndex == -1)
            {
                ShowErrorMessage("Please select both role and status");
                return false;
            }

            return true;
        }
        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                bool isAdded = _productController.AddProduct(
                    txtCode.Text,
                    txtname.Text,
                    cmbCategory.Text,
                    txtStock.Text.Trim(),
                    txtPrice.Text.Trim(),
                    cmbStatus.Text,
                    _imagePath
                   );

                if (isAdded)
                {
                    ShowSuccessMessage("Product added successfully!");
                    DisplayProducts();
                    ClearForm();
                }
                else
                {
                    ShowErrorMessage("Failed to add Product");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding Product: {ex.Message}");
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files (*.jpg, *.png)|*.jpg;*.png";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _imagePath = openFileDialog.FileName;
                    pictureBox.ImageLocation = _imagePath;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error uploading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
         
        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView.Rows.Count) return;
            DataGridViewRow row = dataGridView.Rows[e.RowIndex];
            _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);
            txtCode.Text = row.Cells["ProCode"].Value.ToString();
            txtname.Text = row.Cells["ProName"].Value.ToString();
            cmbCategory.Text = row.Cells["category"].Value.ToString();
            txtPrice.Text = row.Cells["price"].Value.ToString();
            txtStock.Text = row.Cells["stock"].Value.ToString();
            cmbStatus.Text = row.Cells["status"].Value.ToString();
            string imagePath = row.Cells["image"].Value.ToString();
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                pictureBox.Image = Image.FromFile(imagePath);
                _imagePath = imagePath;
            }
            else
            {
                pictureBox.Image = null;
                _imagePath = string.Empty;
            }

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }
       

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0)
            {
                ShowErrorMessage("Please select a Product to update");
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                bool isUpdated = _productController.UpdateProduct(
                    _selectedUserId,
                    txtCode.Text,
                    txtname.Text,
                    cmbCategory.Text,
                    txtStock.Text.Trim(),
                    txtPrice.Text.Trim(),
                    cmbStatus.Text,
                    _imagePath);

                if (isUpdated)
                {
                    ShowSuccessMessage("Product updated successfully!");
                    DisplayProducts();
                    ClearForm();
                }
                else
                {
                    ShowErrorMessage("Failed to update Product");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error updating Product: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0)
            {
                ShowErrorMessage("Please select a Product to delete");
                return;
            }

            var confirmResult = MessageBox.Show(
                "Are you sure you want to delete this Product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmResult != DialogResult.Yes) return;

            try
            {
                bool isDeleted = _productController.DeleteProduct(_selectedUserId);
                if (isDeleted)
                {
                    ShowSuccessMessage("Product deleted successfully!");
                    DisplayProducts();
                    ClearForm();
                }
                else
                {
                    ShowErrorMessage("Failed to delete Product");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error deleting Product: {ex.Message}");
            }
        }
    }
}
