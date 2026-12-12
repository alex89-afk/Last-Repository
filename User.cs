using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S_UADYFI_new_Last_design
{
    public class User
    {
        public User(int id, string username)
        {
            Id = id;
            Username = username;
        }

        public int Id { get; set; }
        public string Username { get; set; }
    }
}