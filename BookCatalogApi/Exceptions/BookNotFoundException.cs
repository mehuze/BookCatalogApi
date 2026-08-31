namespace BookCatalogApi.Exceptions
{
    public class BookNotFoundException : Exception
    {
        public int BookId { get; }

        public BookNotFoundException() : base() { }
        public BookNotFoundException(string message) : base(message) { }
        public BookNotFoundException(string message, Exception innerException) : base(message, innerException) { }
        public BookNotFoundException(int bookId) : base($"Book with ID {bookId} was not found.")
        {
            this.BookId = bookId;
        }
    }
}