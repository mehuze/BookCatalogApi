

namespace BookCatalogApi.Models
{
    public class BookItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime? BorrowedDate { get; set; }
    }
}
