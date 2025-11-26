using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WpfApp3
{
    internal static class DeserializeUser
    {
     
        public static User[] DeserializeUserFromFile(string filePath = SerelializeUser.filePath)
        {
          
            string json = File.ReadAllText(filePath);
            User[] users = JsonSerializer.Deserialize<User[]>(json);
            return users;
        }
        public static bool GetUsersData(User[] users, string login)
        {
            bool result = users.Any(n => n.Login == login);
            return result;
        }
    }
}
