using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serverConnection_04_28
{
    public class User
    {
        public int id { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public override string ToString()
        {
            return $"id: {id}   |   userName: {username}    |   password: {password}";
        }
        public User()
        {

        }
        public User(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
    }
}
