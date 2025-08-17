using NAJA_Food.Controllers;
using NAJA_Food.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NAJA_Food.Factories
{
    internal class FormFactory : IFormFactory
    {
        private readonly UserController _userController;
        private readonly CategoryController _categoryController;
        private readonly ProductController _productController;
        
        public FormFactory(UserController userController, CategoryController categoryController,ProductController productController)
        {
            _userController = userController;
            _categoryController = categoryController;
            _productController = productController;
        }
        public Form CreateForm(string formType)
        {
            switch (formType)
            {
                case "Login":
                    return new FormLogin(this);
                case "Signup":
                    return new FormSignUp(this);
                case "Main":
                    return new FormMain(_userController, _categoryController,_productController, this);
                default:
                    throw new ArgumentException("Unknown form type");
            }
        }
    }
}
