using Bookstore.Data;
using Bookstore.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace Bookstore
{
    static class Menus
    {
        static DataContext db = null!;
        static User currentUser = null!;
        public static void Init(DataContext dataContext, User user)
        {
            db = dataContext;
            currentUser = user;
        }
        public static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"  BOOKSTORE | {currentUser.Login} ({currentUser.Role})");
                Console.WriteLine("1. Manage books");
                Console.WriteLine("2. Search books");
                Console.WriteLine("3. Statistics");
                Console.WriteLine("4. Promotions");
                if (currentUser.Role == UserRole.Admin) Console.WriteLine("5. Manage users");
                Console.WriteLine("0. Exit");
                Console.Write("\n>  ");
                switch (Console.ReadLine())
                {
                    case "1": BookMenu(); break;
                    case "2": SearchMenu(); break;
                    case "3": StatsMenu(); break;
                    case "4": PromotionMenu(); break;
                    case "5" when currentUser.Role == UserRole.Admin: UserMenu(); break;
                    case "0": return;
                }
            }
        }
        static void BookMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("   MANAGE BOOKS");
                Console.WriteLine("1. View all books");
                if (currentUser.Role == UserRole.Admin)
                {
                    Console.WriteLine("2. Add book");
                    Console.WriteLine("3. Edit book");
                    Console.WriteLine("4. Delete book");
                    Console.WriteLine("5. Sell book");
                    Console.WriteLine("6. Write off book");
                    Console.WriteLine("7. Reserve book for customer");
                }
                Console.WriteLine("0. Back");
                Console.Write("\n>  ");
                switch (Console.ReadLine())
                {
                    case "1": ListAllBooks(); break;
                    case "2": if (RequireAdmin()) AddBook(); break;
                    case "3": if (RequireAdmin()) EditBook(); break;
                    case "4": if (RequireAdmin()) DeleteBook(); break;
                    case "5": if (RequireAdmin()) SellBook(); break;
                    case "6": if (RequireAdmin()) WriteOffBook(); break;
                    case "7": if (RequireAdmin()) ReserveBook(); break;
                    case "0": return;
                }
            }
        }
        static void SearchMenu()
        {
            Console.Clear();
            Console.WriteLine("   SEARCH BOOKS");
            Console.WriteLine("1. By title");
            Console.WriteLine("2. By author");
            Console.WriteLine("3. By genre");
            Console.Write("\n>  ");
            string choice = Console.ReadLine() ?? "";
            string query = Prompt("Enter query");
            List<Book> results = choice switch
            {
                "1" => db.Books.Include(b => b.Promotion).Where(b => b.Title.ToLower().Contains(query.ToLower())).ToList(),
                "2" => db.Books.Include(b => b.Promotion).Where(b => b.Author.ToLower().Contains(query.ToLower())).ToList(),
                "3" => db.Books.Include(b => b.Promotion).Where(b => b.Genre.ToLower().Contains(query.ToLower())).ToList(),
                _ => new List<Book>()
            };
            Console.WriteLine($"\nFound: {results.Count}");
            foreach (var b in results) Console.WriteLine("  " + b);
            Next();
        }
        static void PromotionMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("   PROMOTIONS");
                Console.WriteLine("1. View all promotions");
                if (currentUser.Role == UserRole.Admin)
                {
                    Console.WriteLine("2. Create promotion");
                    Console.WriteLine("3. Add book to promotion");
                    Console.WriteLine("4. Remove book from promotion");
                }
                Console.WriteLine("0. Back");
                Console.Write("\n>  ");
                switch (Console.ReadLine())
                {
                    case "1": ListPromotions(); break;
                    case "2": if (RequireAdmin()) CreatePromotion(); break;
                    case "3": if (RequireAdmin()) AddBookToPromotion(); break;
                    case "4": if (RequireAdmin()) RemoveBookFromPromotion(); break;
                    case "0": return;
                }
            }
        }
        static void UserMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("   MANAGE USERS");
                Console.WriteLine("1. View all users");
                Console.WriteLine("2. Add user");
                Console.WriteLine("3. Delete user");
                Console.WriteLine("0. Back");
                Console.Write("\n>  ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Clear();
                        foreach (var u in db.Users.ToList()) Console.WriteLine("  " + u);
                        Next();
                        break;
                    case "2":
                        var newUser = new User
                        {
                            Login = Prompt("Login"),
                            Password = Prompt("Password"),
                            Role = Prompt("Role (admin/staff)").ToLower() == "admin" ? UserRole.Admin : UserRole.Staff
                        };
                        db.Users.Add(newUser);
                        db.SaveChanges();
                        Console.WriteLine("User added");
                        Next();
                        break;
                    case "3":
                        var users = db.Users.ToList();
                        for (int i = 0; i < users.Count; i++) Console.WriteLine($"  {i + 1}. {users[i]}");
                        Console.Write("Select number: ");
                        if (int.TryParse(Console.ReadLine(), out int ui) && ui >= 1 && ui <= users.Count)
                        {
                            if (users[ui - 1].Id == currentUser.Id) Console.WriteLine("Cannot delete yourself");
                            else
                            {
                                db.Users.Remove(users[ui - 1]);
                                db.SaveChanges();
                                Console.WriteLine("User deleted");
                            }
                        }
                        Next();
                        break;
                    case "0": return;
                }
            }
        }
        static void StatsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("   STATISTICS");
                Console.WriteLine("1. New arrivals (this year)");
                Console.WriteLine("2. Most popular books");
                Console.WriteLine("3. Most popular authors");
                Console.WriteLine("4. Most popular genres");
                Console.WriteLine("0. Back");
                Console.Write("\n>  ");
                switch (Console.ReadLine())
                {
                    case "1": ShowNewArrivals(); break;
                    case "2": ShowPopularBooks(); break;
                    case "3": ShowPopularAuthors(); break;
                    case "4": ShowPopularGenres(); break;
                    case "0": return;
                }
            }
        }

        static void ListAllBooks()
        {
            Console.Clear();
            Console.WriteLine("   ALL BOOKS");
            var books = db.Books.Include(b => b.Promotion).ToList();
            if (!books.Any()) Console.WriteLine("No books found");
            else
            {
                foreach (var b in books)
                {
                    string promo = b.Promotion != null && b.Promotion.IsActive ? $" [PROMO: {b.Promotion.Name} -{b.Promotion.DiscountPercent}%]" : "";
                    Console.WriteLine($"  {b}{promo}");
                }
            }
            Next();
        }
        static void AddBook()
        {
            Console.Clear();
            Console.WriteLine("   ADD BOOK");
            var book = new Book();
            book.Title = Prompt("Title");
            book.Author = Prompt("Author");
            book.Publisher = Prompt("Publisher");
            book.Pages = int.Parse(Prompt("Pages"));
            book.Genre = Prompt("Genre");
            book.Year = int.Parse(Prompt("Year"));
            book.CostPrice = double.Parse(Prompt("Cost price"));
            book.SalePrice = double.Parse(Prompt("Sale price"));
            book.IsSequel = Prompt("Is sequel? (y/n)").ToLower() == "y";
            db.Books.Add(book);
            db.SaveChanges();
            Console.WriteLine("Book added");
            Next();
        }
        static void EditBook()
        {
            Console.Clear();
            Console.WriteLine("   EDIT BOOK");
            var book = PickBook();
            if (book == null) return;
            Console.WriteLine($"Editing: {book.Title} (Enter — keep unchanged)");
            string v;
            v = Prompt($"Title [{book.Title}]");
            if (!string.IsNullOrWhiteSpace(v)) book.Title = v;
            v = Prompt($"Author [{book.Author}]");
            if (!string.IsNullOrWhiteSpace(v)) book.Author = v;
            v = Prompt($"Publisher [{book.Publisher}]");
            if (!string.IsNullOrWhiteSpace(v)) book.Publisher = v;
            v = Prompt($"Pages [{book.Pages}]");
            if (!string.IsNullOrWhiteSpace(v)) book.Pages = int.Parse(v);
            v = Prompt($"Genre [{book.Genre}]");
            if (!string.IsNullOrWhiteSpace(v)) book.Genre = v;
            v = Prompt($"Year [{book.Year}]");
            if (!string.IsNullOrWhiteSpace(v)) book.Year = int.Parse(v);
            v = Prompt($"Cost price [{book.CostPrice}]");
            if (!string.IsNullOrWhiteSpace(v)) book.CostPrice = double.Parse(v);
            v = Prompt($"Sale price [{book.SalePrice}]");
            if (!string.IsNullOrWhiteSpace(v)) book.SalePrice = double.Parse(v);
            v = Prompt($"Is sequel? [{(book.IsSequel ? "y" : "n")}] (y/n)");
            if (!string.IsNullOrWhiteSpace(v)) book.IsSequel = v.ToLower() == "y";
            db.SaveChanges();
            Console.WriteLine("Book updated");
            Next();
        }
        static void DeleteBook()
        {
            Console.Clear();
            Console.WriteLine("   DELETE BOOK");
            var book = PickBook();
            if (book == null) return;
            Console.Write($"Delete \"{book.Title}\"? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                db.Books.Remove(book);
                db.SaveChanges();
                Console.WriteLine("Book deleted");
            }
            Next();
        }
        static void SellBook()
        {
            Console.Clear();
            Console.WriteLine("   SELL BOOK");
            var book = PickBook(Book.BookStatus.Available);
            if (book == null) return;
            double price = book.SalePrice;
            if (book.Promotion != null && book.Promotion.IsActive) price = price * (1 - book.Promotion.DiscountPercent / 100.0);
            Console.WriteLine($"Sale price: {price:F2}$");
            Console.Write("Confirm sale? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                book.Status = Book.BookStatus.Sold;
                book.SoldCount++;
                book.LastSoldAt = DateTime.Now;
                book.ReservedForCustomer = null;
                db.SaveChanges();
                Console.WriteLine("Book sold");
            }
            Next();
        }
        static void WriteOffBook()
        {
            Console.Clear();
            Console.WriteLine("   WRITE OFF BOOK");
            var book = PickBook();
            if (book == null) return;
            Console.Write($"Write off \"{book.Title}\"? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                book.Status = Book.BookStatus.WrittenOff;
                db.SaveChanges();
                Console.WriteLine("Book written off");
            }
            Next();
        }
        static void ReserveBook()
        {
            Console.Clear();
            Console.WriteLine("   RESERVE BOOK FOR CUSTOMER");
            var book = PickBook(Book.BookStatus.Available);
            if (book == null) return;
            string customer = Prompt("Customer name");
            book.Status = Book.BookStatus.Reserved;
            book.ReservedForCustomer = customer;
            db.SaveChanges();
            Console.WriteLine($"Book reserved for {customer}");
            Next();
        }
        static DateTime? PickPeriod()
        {
            Console.WriteLine("Period: 1-day  2-week  3-month  4-year  5-all time");
            Console.Write("\n>  ");
            return Console.ReadLine() switch
            {
                "1" => DateTime.Now.AddDays(-1),
                "2" => DateTime.Now.AddDays(-7),
                "3" => DateTime.Now.AddMonths(-1),
                "4" => DateTime.Now.AddYears(-1),
                _ => null
            };
        }

        static void ShowNewArrivals()
        {
            Console.Clear();
            Console.WriteLine("   NEW ARRIVALS");
            int year = DateTime.Now.Year;
            var books = db.Books.Where(b => b.Year == year).ToList();
            if (!books.Any()) Console.WriteLine("No new arrivals");
            else foreach (var b in books) Console.WriteLine("  " + b);
            Next();
        }
        static void ShowPopularBooks()
        {
            Console.Clear();
            Console.WriteLine("   MOST POPULAR BOOKS");
            var from = PickPeriod();
            var query = db.Books.Where(b => b.Status == Book.BookStatus.Sold);
            if (from.HasValue) query = query.Where(b => b.LastSoldAt >= from.Value);
            var books = query.OrderByDescending(b => b.SoldCount).Take(10).ToList();
            if (!books.Any()) Console.WriteLine("No sales found");
            else foreach (var b in books) Console.WriteLine($"  [{b.SoldCount} sold] {b.Title} — {b.Author}");
            Next();
        }
        static void ShowPopularAuthors()
        {
            Console.Clear();
            Console.WriteLine("   MOST POPULAR AUTHORS");
            var from = PickPeriod();
            var query = db.Books.Where(b => b.Status == Book.BookStatus.Sold);
            if (from.HasValue) query = query.Where(b => b.LastSoldAt >= from.Value);
            var authors = query
                .GroupBy(b => b.Author)
                .Select(g => new { Author = g.Key, Total = g.Sum(b => b.SoldCount) })
                .OrderByDescending(x => x.Total)
                .Take(10)
                .ToList();

            if (!authors.Any()) Console.WriteLine("No sales found");
            else foreach (var a in authors) Console.WriteLine($"  [{a.Total} sold] {a.Author}");
            Next();
        }
        static void ShowPopularGenres()
        {
            Console.Clear();
            Console.WriteLine("   MOST POPULAR GENRES");
            var from = PickPeriod();
            var query = db.Books.Where(b => b.Status == Book.BookStatus.Sold);
            if (from.HasValue) query = query.Where(b => b.LastSoldAt >= from.Value);

            var genres = query
                .GroupBy(b => b.Genre)
                .Select(g => new { Genre = g.Key, Total = g.Sum(b => b.SoldCount) })
                .OrderByDescending(x => x.Total)
                .Take(10)
                .ToList();

            if (!genres.Any()) Console.WriteLine("No sales found");
            else foreach (var g in genres) Console.WriteLine($"  [{g.Total} sold] {g.Genre}");
            Next();
        }

        static void ListPromotions()
        {
            Console.Clear();
            Console.WriteLine("   ALL PROMOTIONS");
            var promos = db.Promotions.Include(p => p.Books).ToList();
            if (!promos.Any()) Console.WriteLine("No promotions found");
            else
            {
                foreach (var p in promos)
                {
                    Console.WriteLine($"  {p}");
                    foreach (var b in p.Books) Console.WriteLine($"    -> {b.Title}");
                }
            }
            Next();
        }
        static void CreatePromotion()
        {
            Console.Clear();
            Console.WriteLine("   CREATE PROMOTION");
            var promo = new Promotion();
            promo.Name = Prompt("Promotion name");
            promo.Description = Prompt("Description");
            promo.DiscountPercent = double.Parse(Prompt("Discount (%)"));
            promo.StartDate = DateTime.Parse(Prompt("Start date (yyyy-mm-dd)"));
            promo.EndDate = DateTime.Parse(Prompt("End date (yyyy-mm-dd)"));
            db.Promotions.Add(promo);
            db.SaveChanges();
            Console.WriteLine("Promotion created");
            Next();
        }
        static void AddBookToPromotion()
        {
            Console.Clear();
            Console.WriteLine("   ADD BOOK TO PROMOTION");
            var book = PickBook();
            if (book == null) return;
            var promo = PickPromotion();
            if (promo == null) return;
            book.Promotion = promo;
            db.SaveChanges();
            Console.WriteLine($" \"{book.Title}\" added to promotion \"{promo.Name}\"");
            Next();
        }
        static void RemoveBookFromPromotion()
        {
            Console.Clear();
            Console.WriteLine("   REMOVE BOOK FROM PROMOTION");
            var books = db.Books.Include(b => b.Promotion).Where(b => b.Promotion != null).ToList();
            if (!books.Any()) { Console.WriteLine("No books in any promotion"); Next(); return; }
            for (int i = 0; i < books.Count; i++) Console.WriteLine($"  {i + 1}. {books[i].Title} [{books[i].Promotion!.Name}]");
            Console.Write("Select number: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= books.Count)
            {
                books[idx - 1].Promotion = null;
                books[idx - 1].PromotionId = null;
                db.SaveChanges();
                Console.WriteLine("Book removed from promotion");
            }
            Next();
        }
        static Promotion? PickPromotion()
        {
            var promos = db.Promotions.ToList();
            if (!promos.Any()) { Console.WriteLine("No promotions found"); Next(); return null; }
            for (int i = 0; i < promos.Count; i++) Console.WriteLine($"  {i + 1}. {promos[i]}");
            Console.Write("Select number: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= promos.Count) return promos[idx - 1];
            Console.WriteLine("Invalid selection");
            Next();
            return null;
        }

        static bool RequireAdmin()
        {
            if (currentUser.Role == UserRole.Admin) return true;
            Console.WriteLine("Access denied");
            Next();
            return false;
        }
        static Book? PickBook(Book.BookStatus? filterStatus = null)
        {
            var query = db.Books.Include(b => b.Promotion).AsQueryable();
            if (filterStatus.HasValue) query = query.Where(b => b.Status == filterStatus.Value);
            var books = query.ToList();
            if (!books.Any()) { Console.WriteLine("No books found"); Next(); return null; }
            for (int i = 0; i < books.Count; i++) Console.WriteLine($"  {i + 1}. {books[i]}");
            Console.Write("Select number: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= books.Count) return books[idx - 1];
            Console.WriteLine("Invalid selection");
            Next();
            return null;
        }
        static string Prompt(string label)
        {
            Console.Write($"{label}: ");
            return Console.ReadLine() ?? "";
        }
        static void Next()
        {
            Console.WriteLine("\n");
            Console.ReadKey();
        }
    }
}