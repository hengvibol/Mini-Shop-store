using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAJA_Food.Models
{
    public class User
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Profile { get; set; }
        public string Status { get; set; }
        public DateTime DateRegistered { get; set; }
        public User(int id, string username, string password, string role, string profile, string status, DateTime dateRegistered)
        {
            ID = id;
            Username = username;
            Password = password;
            Role = role;
            Profile = profile;
            Status = status;
            DateRegistered = dateRegistered;
        }
        public User() { }
    }

}
