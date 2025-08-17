using System;
using System.Windows.Forms;

namespace NAJA_Food.Components
{
    public partial class itemOrder : UserControl
    {
        public itemOrder()
        {
            InitializeComponent();
        }

        public event EventHandler OnRemove;
        public event EventHandler OnQuantityChanged;
        public int ProductId { get; set; }

        public string ProductName
        {
            get => lbname.Text;
            set => lbname.Text = value;
        }

        public decimal Price { get; set; }

        private int quantity = 1;
        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                lbQuantiy.Text = quantity.ToString();
                UpdateAmount();
                OnQuantityChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public string Amount
        {
            get => lbamount.Text;
            private set => lbamount.Text = value;
        }

        public void UpdateAmount()
        {
            Amount = $"${(Price * Quantity):0.00}";
        }

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            Quantity++;
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (Quantity > 1)
            {
                Quantity--;
            }
        }

        private void btnRemove_Click_1(object sender, EventArgs e)
        {
            OnRemove?.Invoke(this, EventArgs.Empty);
        }
    }
}