using NAJA_Food.Models;
using NAJA_Food.Repository;
using System;
using System.Collections.Generic;

namespace NAJA_Food.Controllers
{
    public class ProductController
    {
        private readonly ProductRepository _productRepository;

        public ProductController(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAllProducts();
        }

        public bool AddProduct(string procode, string proname, string category, string stock, string price, string status, string image)
        {
            int parsedStock = int.TryParse(stock, out int s) ? s : 0;
            decimal parsedPrice = decimal.TryParse(price, out decimal p) ? p : 0;

            Product product = new Product(0, procode, proname, category, parsedStock, parsedPrice, status, image, DateTime.Now, null);
            return _productRepository.AddProduct(product);
        }

        public bool UpdateProduct(int id, string procode, string proname, string category, string stock, string price, string status, string image)
        {

            int parsedStock = int.TryParse(stock, out int s) ? s : 0;
            decimal parsedPrice = decimal.TryParse(price, out decimal p) ? p : 0;

            Product product = new Product(id, procode, proname, category, parsedStock, parsedPrice, status, image, DateTime.Now, DateTime.Now);
            return _productRepository.UpdateProduct(product);
        }

        public bool DeleteProduct(int id)
        {
            return _productRepository.DeleteProduct(id);
        }
    }
}
