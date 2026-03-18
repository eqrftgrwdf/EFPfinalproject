namespace Bookstore.Data.Entity
{
    public class Promotion
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double DiscountPercent { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get { return DateTime.Now >= StartDate && DateTime.Now <= EndDate; } }
        public ICollection<Book> Books { get; set; } = new List<Book>();
        public override string ToString()
        {
            return $"{Id} | {Name} | -{DiscountPercent}% | {StartDate:dd.MM.yyyy}–{EndDate:dd.MM.yyyy} | Active: {IsActive}";
        }
    }
}