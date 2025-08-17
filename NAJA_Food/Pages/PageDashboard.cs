using NAJA_Food.Controllers;
using NAJA_Food.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NAJA_Food.Pages
{
    public partial class PageDashboard : UserControl
    {
        private readonly ProductController _productController;
        public PageDashboard()
        {
            InitializeComponent();
            
        }

        public PageDashboard(ProductController productController) : this()
        {
            _productController = productController;
            DisplayProducts();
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
        private void ConfigureDataGridView()
        {
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;


        }
        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
