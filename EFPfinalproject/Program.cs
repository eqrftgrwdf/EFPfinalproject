using Bookstore.Data;
using Bookstore.Data.Entity;

namespace Bookstore
{
    class Program
    {
        static DataContext db = new DataContext();
        static User? currentUser = null;

        static void Main(string[] args)
        {
            SeedData();
            Login();
            Menus.Init(db, currentUser!);
            Menus.MainMenu();
        }
        static void SeedData()
        {
            if (!db.Users.Any())
            {
                db.Users.AddRange(new User { Login = "admin", Password = "123", Role = UserRole.Admin });
                db.SaveChanges();
            }
        }
        static void Login()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n   BookMarket Entry\n");
                Console.Write("   Login: ");
                string login = Console.ReadLine() ?? "";
                Console.Write("   Password: ");
                string password = ReadPassword();
                currentUser = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
                if (currentUser != null) return;
            }
        }
        static string ReadPassword()
        {
            string pass = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return pass;
                }
                else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass[..^1];
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    pass += key.KeyChar;
                    Console.Write("*");
                }
            }
        }
    }
}