using NAJA_Food;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using NAJA_Food.Factories;
using NAJA_Food.Services;

namespace NAJA_Food.Views
{
    public partial class FormSignUp : Form
    {

        private readonly string connection = DatabaseConnection.Instance.ConnectionString;
        private readonly IFormFactory formFactory;
        public FormSignUp(IFormFactory formFactory)
        {
            InitializeComponent();
            this.formFactory = formFactory;
        }

        private void cbShowPss_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = cbShowPss.Checked ? '\0' : '*';
            txtConformPss.PasswordChar = cbShowPss.Checked ? '\0' : '*';
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        

        private void NavigateToLogin()
        {
            var loginForm = formFactory.CreateForm("Login");
            loginForm.Show();
            this.Hide();
        }

        

        private void btnLogin_Click(object sender, EventArgs e)
        {
            NavigateToLogin();
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
           

            using(SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                using (SqlCommand checkUser = new SqlCommand("SELECT * FROM tbusers WHERE username = @usern", connect))
                {
                    checkUser.Parameters.AddWithValue("@usern", txtUsername.Text.Trim());
                    SqlDataAdapter adapter = new SqlDataAdapter(checkUser);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        ShowError($"{txtUsername.Text.Trim()} is already taken.");
                    }
                    else if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                             string.IsNullOrWhiteSpace(txtPassword.Text) ||
                             string.IsNullOrWhiteSpace(txtConformPss.Text))
                    {
                        ShowError("All fields are required.");
                    }
                    else if (txtPassword.Text != txtConformPss.Text)
                    {
                        ShowError("Passwords don't match.");
                    }
                    else if (txtPassword.Text.Length < 8)
                    {
                        ShowError("Password must be at least 8 characters.");
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO tbusers (username, password, role, profile, status, date_reg) VALUES(@usern,@pass,@role,@profile,@status,@date)",
                            connect)) {
                            cmd.Parameters.AddWithValue("@usern", txtUsername.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                            cmd.Parameters.AddWithValue("@role", "cashier");
                            cmd.Parameters.AddWithValue("@profile", "");
                            cmd.Parameters.AddWithValue("@status", "Active");
                            cmd.Parameters.AddWithValue("@date", DateTime.Now);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Registered Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            NavigateToLogin();
                        }
                        
                    }
                }
                
                
            }
            
        }
    }
}