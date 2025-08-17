using NAJA_Food.Models;
using NAJA_Food.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAJA_Food.Controllers
{
    public class UserController
    {
        private readonly UserRepository _userRepository;
        public UserController(UserRepository userRepository)    
        {
            _userRepository = userRepository;
        }
        public List<User> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }
        public bool AddUser(string username, string password, string role, string profile, string status)
        {
            User user = new User(0, username, password, role, profile, status, DateTime.Now);
            return _userRepository.AddUser(user);
        }
        public bool UpdateUser(int id, string username, string password, string role, string profile, string status)
        {
            User user = new User(id, username, password, role, profile, status, DateTime.Now);
            return _userRepository.UpdateUser(user);
        }
        public bool DeleteUser(int id)
        {
            return _userRepository.DeleteUser(id);
        }
    }
}
