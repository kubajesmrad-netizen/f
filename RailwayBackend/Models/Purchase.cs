namespace SMGBackend.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int GameId { get; set; }
        public decimal PricePaid { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string TransactionId { get; set; } = string.Empty;
    }
}
