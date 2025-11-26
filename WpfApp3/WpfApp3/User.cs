using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WpfApp3
{
    internal class User
    {
        private static string NameRegex = @"^[A-Za-z]+$";
        private static string EmailRegex = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";

        [JsonPropertyName("fName")]
        public string FName { get;  set; }

        [JsonPropertyName("lName")]
        public string LName { get;  set; }

        [JsonPropertyName("email")]
        public string Email { get;  set; }

        [JsonPropertyName("login")]
        public string Login { get;  set; }

        [JsonPropertyName("password")]
        public string Password { get;  set; }

        public User() { }

        public User(string fName, string lName, string email, string login, string password)
        {
            FName = Regex.IsMatch(fName, NameRegex) ? fName : throw new ArgumentException("Invalid first name");
            LName = Regex.IsMatch(lName, NameRegex) ? lName : throw new ArgumentException("Invalid last name");
            Email = Regex.IsMatch(email, EmailRegex) ? email : throw new ArgumentException("Invalid email");
            Login = string.IsNullOrWhiteSpace(login) ? throw new ArgumentException("Login cannot be empty") : login;
            Password = string.IsNullOrWhiteSpace(password) ? throw new ArgumentException("Password cannot be empty") : password;
        }
    }
}
