using Bookstore.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=(LocalDB)\MSSQLLocalDB;
                  Initial Catalog=BookstoreDB;
                  Integrated Security=True");
        }
    }
}