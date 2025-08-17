using NAJA_Food.Models;
using NAJA_Food.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NAJA_Food.Controllers
{
    public class CategoryController
    {

        private readonly CategoryRepository _categoryRepository;

        public CategoryController(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public List<Category> GetCategories()
        {
           return _categoryRepository.GetCategories();
        }
        

        public bool AddCategory(string categoryName,string stutus)
        {
            Category cate = new Category(0, categoryName, stutus, DateTime.Now);
            return _categoryRepository.AddCategory(cate);
        }
        public bool UpdateCategory(int id, string categoryName,string stutus)
        {
            Category cate = new Category(id,categoryName, stutus, DateTime.Now);
            return (_categoryRepository.UpdateCategory(cate));
        }

        public bool DeleteCategory(int id)
        {
            return _categoryRepository.DeleteCategory(id);
        }

    }
}