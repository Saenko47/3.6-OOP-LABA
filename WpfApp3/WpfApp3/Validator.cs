using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp3
{
    internal static class Validator
    {
        public static void CheckForPasswordAndLogin(User[] users, string login, string password) 
        {
            foreach (var user in users)
            {
                if (user.Login == login && user.Password == password) 
                {
                    MessageBox.Show($"Hi, {user.FName} {user.LName} \n ur email:{user.Email}","user stat");
                    return;
                }
            }
            throw new ArgumentException("Theres no such account!!!");
           
        }
    }
}
