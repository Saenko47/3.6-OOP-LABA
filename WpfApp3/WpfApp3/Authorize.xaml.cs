using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp3
{
   
    public partial class Authorize : Window
    {
        public Authorize()
        {
            InitializeComponent();
        }
        private void ASubmitButton(object sender, RoutedEventArgs e)
        {
            try
            {
                User[] users = DeserializeUser.DeserializeUserFromFile();
                string login = ALogin.Text;
                if (String.IsNullOrEmpty(login)) throw new ArgumentException("Login Error");
                string password = APassword.Text;
                if (String.IsNullOrEmpty(password)) throw new ArgumentException("Password Error");
                Validator.CheckForPasswordAndLogin(users, login, password);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}
