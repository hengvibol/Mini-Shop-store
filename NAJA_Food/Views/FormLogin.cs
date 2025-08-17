using NAJA_Food;
using NAJA_Food.Factories;
using NAJA_Food.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NAJA_Food.Views
{
    public partial class FormLogin : Form
    {

        private readonly string connection = DatabaseConnection.Instance.ConnectionString;
        private readonly IFormFactory formFactory;
        public FormLogin(IFormFactory formFactory)
        {
            InitializeComponent();
            this.formFactory = formFactory;
        }

        private void cbShowPss_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = cbShowPss.Checked ? '\0' : '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            

            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM tbusers WHERE username = @usern AND password = @pass", connect);
                cmd.Parameters.AddWithValue("@usern", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    Form mainForm = formFactory.CreateForm("Main");
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            Form signupForm = formFactory.CreateForm("Signup");
            signupForm.Show();
            this.Hide();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Exit Application",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}