namespace SMGBackend.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public string ExecutablePath { get; set; } = string.Empty;
        public string InstallPath { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Developer { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public bool IsInstalled { get; set; }
        public long SizeBytes { get; set; }
        public int PublisherUserId { get; set; }

        // Runtime-only properties (not stored in DB)
        public bool IsOwned { get; set; }
    }
}
