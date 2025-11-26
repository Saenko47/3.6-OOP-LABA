using System.IO;
using System.Text.Json;
using System.Windows;

namespace WpfApp3
{
    internal static class SerelializeUser
    {

        public const string filePath = "Users/userData.txt";
        public static void SerializeUserToFile(User newUser)
        {
            string directory = Path.GetDirectoryName(filePath);


            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);

            }
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }
         




            User[] existingUsers = DeserializeUser.DeserializeUserFromFile(filePath);
            bool userExists = DeserializeUser.GetUsersData(existingUsers, newUser.Login);
            if (userExists) 
            {
                throw new ArgumentException("This login is takin");
            }
            User[] users = new User[existingUsers.Length + 1];
            for (int k = 0; k < existingUsers.Length; ++k)
            {
                users[k] = existingUsers[k];
            }
            users[existingUsers.Length] = newUser;
            string json = System.Text.Json.JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);


        }
    }
}
