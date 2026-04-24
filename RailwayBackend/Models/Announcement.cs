namespace SMGBackend.Models
{
    public class Announcement
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // UI property
        public string AuthorName { get; set; } = string.Empty;
    }
}
