using NAJA_Food.Controllers;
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
    public partial class PageUsers : UserControl
    {
        private readonly UserController _userController;
        public PageUsers(UserController userController)
        {
            InitializeComponent();
            _userController = userController;
        }
    }
}
