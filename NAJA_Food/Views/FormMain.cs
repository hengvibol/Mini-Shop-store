using NAJA_Food.Controllers;
using NAJA_Food.Factories;
using NAJA_Food.Models;
using NAJA_Food.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NAJA_Food.Views
{
    public partial class FormMain : Form
    {
        private readonly UserController _userController;
        private readonly ProductController _productController;
        private readonly CategoryController _categoryController;
        private readonly IFormFactory _formFactory;
        public FormMain(UserController userController, CategoryController categoryController,ProductController productController, IFormFactory formFactory)
        {
            InitializeComponent();

            _userController = userController ?? throw new ArgumentNullException(nameof(userController));
            _categoryController = categoryController ?? throw new ArgumentNullException(nameof(categoryController));
            _productController = productController ?? throw new ArgumentNullException(nameof(productController));
            _formFactory = formFactory ?? throw new ArgumentNullException(nameof(formFactory));

            var pageUser = new PageUser(userController);
            pageUser.Dock = DockStyle.Fill;
            Users.Controls.Add(pageUser);

            var pageCategory = new PageCategories(categoryController);
            pageCategory.Dock = DockStyle.Fill;
            Categories.Controls.Add(pageCategory);

            var pageProduct = new PageProducts(productController);
            pageProduct.Dock = DockStyle.Fill;
            Products.Controls.Add(pageProduct);


            var pageShopping = new PageShoping();
            pageShopping.Dock = DockStyle.Fill;
            Orders.Controls.Add(pageShopping);


            var pageDashboard = new PageDashboard(productController);
            pageDashboard.Dock = DockStyle.Fill;
            Dashboard.Controls.Add(pageDashboard);



            

            
        }
        private void SetActiveButton(Button activeButton)
        {
            var buttons = new List<Button> { btnDashbord, btnOrder, btnProduct, btnUser, btnCategory, btnLogout };


            foreach (var button in buttons)
            {
                button.BackColor = Color.Transparent;
                button.ForeColor = SystemColors.ControlText;
            }


            activeButton.BackColor = Color.FromArgb(0, 192, 0);
            activeButton.ForeColor = Color.White;
        }
        private void SwitchToTabPage(string pageName)
        {
            if (string.IsNullOrEmpty(pageName))
                return;

            if (tabControl == null)
            {
                MessageBox.Show("TabControl not found.");
                return;
            }

            foreach (TabPage tabPage in tabControl.TabPages)
            {
                if (tabPage.Name == pageName)
                {
                    tabControl.SelectedTab = tabPage;
                    return;
                }
            }

            MessageBox.Show($"Tab page '{pageName}' not found.");
        }
        
       

        private void btnDashbord_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDashbord); SwitchToTabPage("Dashboard");
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnCategory); SwitchToTabPage("Categories");
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnProduct); SwitchToTabPage("Products");
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnUser); SwitchToTabPage("Users");
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnOrder); SwitchToTabPage("Orders");
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            SetActiveButton(btnLogout);

            var result = MessageBox.Show("Are you sure you want to exit?", "Exit Application",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                FormLogin formLogin = (FormLogin)_formFactory.CreateForm("Login");
                formLogin.Show();

                this.Hide();
            }
        }
    }
}
