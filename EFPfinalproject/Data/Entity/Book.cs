namespace Bookstore.Data.Entity
{
    public class Book
    {
        public enum BookStatus
        {
            Available,
            Reserved,
            Sold,
            WrittenOff
        }
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public int Pages { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public double CostPrice { get; set; }
        public double SalePrice { get; set; }
        public bool IsSequel { get; set; }
        public BookStatus Status { get; set; } = BookStatus.Available;
        public int SoldCount { get; set; } = 0;
        public DateTime? LastSoldAt { get; set; }
        public string? ReservedForCustomer { get; set; }
        public int? PromotionId { get; set; }
        public Promotion? Promotion { get; set; }
        public override string ToString()
        {
            var promoInfo = Promotion != null ? $"\nPromotion: {Promotion.Name} (-{Promotion.DiscountPercent}%)" : string.Empty;
            return $"{Id} | {Title} | {Author} | {Genre} | {Year} | {SalePrice}$ | {Status}";
        }
    }
}