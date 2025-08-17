
using NAJA_Food.Controllers;
using NAJA_Food.Factories;
using NAJA_Food.Models;
using NAJA_Food.Pages;
using NAJA_Food.Repository;
using NAJA_Food.Views;
using System;
using System.Windows.Forms;

namespace NAJA_Food
{
    internal static class Program
    {


        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            UserRepository userRepository = new UserRepository();
            UserController userController = new UserController(userRepository);

            CategoryRepository categoryRepository = new CategoryRepository();
            CategoryController categoryController = new CategoryController(categoryRepository);

            ProductRepository productRepository = new ProductRepository();
            ProductController productController = new ProductController(productRepository);

            var formFactory = new FormFactory(userController, categoryController,productController);

            FormLogin formLogin = (FormLogin)formFactory.CreateForm("Login");

            Application.Run(formLogin);

            if (formLogin.DialogResult == DialogResult.OK)
            {
                FormMain formMain = new FormMain(userController, categoryController,productController, formFactory);
                formMain.Show();
            }
        }
    }
}