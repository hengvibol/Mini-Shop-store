using NAJA_Food.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Xml.Linq;
using NAJA_Food.Controllers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NAJA_Food.Pages
{
    public partial class PageCategories : UserControl
    {
        private readonly CategoryController _categoryController;
        private int _selectedCategoryId = 0;
        public PageCategories()
        {
            InitializeComponent();
            
        }

        public PageCategories(CategoryController categoryController):this()
        {
            _categoryController = categoryController ?? throw new ArgumentNullException(nameof(categoryController));
            DisplayCategories();
            InitializeComponentSettings();
        }
        private void InitializeComponentSettings()
        {

            // Initialize ComboBox
            cmbstatus.Items.Clear();
            cmbstatus.Items.AddRange(new[] { "Active", "Inactive" });
            cmbstatus.SelectedIndex = 0;

            // Configure DataGridView
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;

            // Set initial button states
            UpdateButtonStates();
        }
        private void UpdateButtonStates()
        {
            btnAdd.Enabled = true;
            btnUpdate.Enabled = _selectedCategoryId > 0;
            btnDelete.Enabled = _selectedCategoryId > 0;
        }
        private void DisplayCategories()
        {
            try
            {
                var categories = _categoryController.GetCategories();
                dataGridView.DataSource = categories;
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Failed to load categories: {ex.Message}");
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }
        private void ClearForm()
        {
            txtCategory.Clear();
            cmbstatus.SelectedIndex = 0;
            _selectedCategoryId = 0;
            UpdateButtonStates();
        }
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                ShowErrorMessage("Category name cannot be empty");
                return false;
            }

            if (cmbstatus.SelectedIndex == -1)
            {
                ShowErrorMessage("Please select a status");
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

        private bool ConfirmAction(string message)
        {
            return MessageBox.Show(message, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_categoryController == null)
            {
                ShowErrorMessage("Category controller is not initialized");
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                bool isAdded = _categoryController.AddCategory(
                    txtCategory.Text.Trim(),
                    cmbstatus.Text.Trim()
                );

                if (isAdded)
                {
                    ShowSuccessMessage("Category added successfully!");
                    ClearForm();
                    DisplayCategories();
                }
                else
                {
                    ShowErrorMessage("Failed to add category");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding category: {ex.Message}");
            }

        }

        
        private void btnClear_Click(object sender, EventArgs e) => ClearForm();


      
        
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0 || e.RowIndex >= dataGridView.Rows.Count) return;

            DataGridViewRow row = dataGridView.Rows[e.RowIndex];
            _selectedCategoryId = Convert.ToInt32(row.Cells["Id"].Value);

            txtCategory.Text = row.Cells["CategoryName"].Value.ToString();
            cmbstatus.Text = row.Cells["Status"].Value.ToString();

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCategoryId == 0)
            {
                ShowErrorMessage("Please select a category to update");
                return;
            }

            if (!ValidateInputs()) return;

            if (!ConfirmAction($"Are you sure you want to update category ID: {_selectedCategoryId}?"))
                return;

            try
            {
                
                bool isUpdated = _categoryController.UpdateCategory(
                        _selectedCategoryId,
                        txtCategory.Text.Trim(),
                        cmbstatus.SelectedItem.ToString()
                    );

                if (isUpdated)
                {
                    ShowSuccessMessage("Category updated successfully!");
                    ClearForm();
                    DisplayCategories();
                }
                else
                {
                    ShowErrorMessage("Failed to update category");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error updating category: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCategoryId == 0)
            {
                ShowErrorMessage("Please select a category to delete");
                return;
            }

            if (!ConfirmAction($"Are you sure you want to delete category ID: {_selectedCategoryId}?"))
                return;

            try
            {
                bool isDeleted = _categoryController.DeleteCategory(_selectedCategoryId);

                if (isDeleted)
                {
                    ShowSuccessMessage("Category deleted successfully!");
                    ClearForm();
                    DisplayCategories();
                }
                else
                {
                    ShowErrorMessage("Failed to delete category");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error deleting category: {ex.Message}");
            }
        }
    }
    
}
