using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAJA_Food.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Status { get; set; }
        public DateTime DateCreated { get; set; }

        
       

        public Category(int id, string categoryname, string status, DateTime dateCreated)
        {
            Id = id;
            CategoryName = categoryname;
            Status = status;
            DateCreated = dateCreated;
        }
    }
}
