using BookCatalogApi.Exceptions;
using BookCatalogApi.Models;
using BookCatalogApi.Repositories;

namespace BookCatalogApi.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository repository;

        public BookService(IBookRepository repository)
        {
            this.repository = repository;
        }

        public BookItem BorrowBook(int id)
        {
            var book = repository.GetById(id);
            if (book == null)
            {
                throw new BookNotFoundException(id);
            }
            if (!book.IsAvailable)
            {
                throw new InvalidOperationException($"Book with ID {id} is already borrowed.");
            }

            book.IsAvailable = false;
            book.BorrowedDate = DateTime.UtcNow;
            return book;
        }
    }
}