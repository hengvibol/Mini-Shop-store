using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NAJA_Food.Components
{
    public partial class cardProduct : UserControl
    {
        public cardProduct()
        {
            InitializeComponent();
        }
        public int id { set; get; }

        public Image Picture { get => pictureBox.Image; set => pictureBox.Image = value; }
       
        public string proName
        {
            get => txtname.Text;
            set => txtname.Text = value;
        }
       
        public string Price
        {
            get => txtPrice.Text;
            set => txtPrice.Text = value;
        }

        public event EventHandler onAction;

        private void OnAction_Click(object sender, EventArgs e)
        {
            onAction?.Invoke(this, EventArgs.Empty);
        }

        private void pictureBox_BackgroundImageChanged(object sender, EventArgs e)
        {
            pictureBox.Visible = (pictureBox.BackgroundImage != null);
        }
    }
}
