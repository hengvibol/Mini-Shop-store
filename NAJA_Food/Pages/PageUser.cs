using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using NAJA_Food.Controllers;


namespace NAJA_Food.Pages
{
    public partial class PageUser : UserControl
    {
        private readonly UserController _userController;
        private string _imagePath = string.Empty;
        private int _selectedUserId = 0;

        public PageUser()
        {
            InitializeComponent();
        }


        public PageUser(UserController userController) : this()
        {
            _userController = userController ?? throw new ArgumentNullException(nameof(userController));
            DisplayUsers();
            ConfigureDataGridView();
            InitializeComboBoxes();
        }
        private void DisplayUsers()
        {
            try
            {
                var users = _userController.GetAllUsers();
                dataGridView.DataSource = users;
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Failed to load users: {ex.Message}");
            }
        }
        private void InitializeComboBoxes()
        {
            cmbRole.Items.AddRange(new[] { "Admin", "Staff", "Cashier" });
            cmbStatus.Items.AddRange(new[] { "Active", "Inactive" });
            cmbRole.SelectedIndex = 0;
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
            txtPassword.Clear();
            txtUsername.Clear();
            cmbRole.SelectedIndex = 0;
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
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowErrorMessage("Username cannot be empty");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowErrorMessage("Password cannot be empty");
                return false;
            }

            if (cmbRole.SelectedIndex == -1 || cmbStatus.SelectedIndex == -1)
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

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                bool isAdded = _userController.AddUser(
                    txtUsername.Text.Trim(),
                    txtPassword.Text.Trim(),
                    cmbRole.Text,
                    _imagePath,
                    cmbStatus.Text);

                if (isAdded)
                {
                    ShowSuccessMessage("User added successfully!");
                    DisplayUsers();
                    ClearForm();
                }
                else
                {
                    ShowErrorMessage("Failed to add user");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error adding user: {ex.Message}");
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                openFileDialog.Title = "Select User Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _imagePath = openFileDialog.FileName;
                        pictureBox.Image = Image.FromFile(_imagePath);
                    }
                    catch (Exception ex)
                    {
                        ShowErrorMessage($"Error loading image: {ex.Message}");
                    }
                }
            }
        }

        private void dataGridView_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView.Rows.Count) return;

            DataGridViewRow row = dataGridView.Rows[e.RowIndex];
            _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);

            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPassword.Text = row.Cells["Password"].Value.ToString();
            cmbRole.Text = row.Cells["Role"].Value.ToString();
            cmbStatus.Text = row.Cells["Status"].Value.ToString();

            string imagePath = row.Cells["Profile"].Value.ToString();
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
                ShowErrorMessage("Please select a user to update");
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                bool isUpdated = _userController.UpdateUser(
                    _selectedUserId,
                    txtUsername.Text.Trim(),
                    txtPassword.Text.Trim(),
                    cmbRole.Text,
                    _imagePath,
                    cmbStatus.Text);

                if (isUpdated)
                {
                    ShowSuccessMessage("User updated successfully!");
                    DisplayUsers();
                    ClearForm();
                }
                else
                {
                    ShowErrorMessage("Failed to update user");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error updating user: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0)
            {
                ShowErrorMessage("Please select a user to delete");
                return;
            }

            var confirmResult = MessageBox.Show(
                "Are you sure you want to delete this user?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmResult != DialogResult.Yes) return;

            try
            {
                bool isDeleted = _userController.DeleteUser(_selectedUserId);
                if (isDeleted)
                {
                    ShowSuccessMessage("User deleted successfully!");
                    DisplayUsers();
                    ClearForm();
                }
                else
                {
                    ShowErrorMessage("Failed to delete user");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error deleting user: {ex.Message}");
            }
        }
    }
    
}
