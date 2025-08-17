using System;

namespace NAJA_Food.Models
{
    public class Product
    {
        public int ID { get; set; }
        public string Procode { get; set; }
        public string Proname { get; set; }
        public string Category { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
        public string Image { get; set; }
        public DateTime DateInsert { get; set; }
        public DateTime? DateUpdate { get; set; }

        public Product() { }

        public Product(int id, string procode, string proname, string category,
                       int stock, decimal price, string status, string image,
                       DateTime dateInsert, DateTime? dateUpdate)
        {
            ID = id;
            Procode = procode;
            Proname = proname;
            Category = category;
            Stock = stock;
            Price = price;
            Status = status;
            Image = image;
            DateInsert = dateInsert;
            DateUpdate = dateUpdate;
        }
    }
}
