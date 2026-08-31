using BookCatalogApi.Models;

namespace BookCatalogApi.Services
{
    public interface IBookService
    {
        BookItem BorrowBook(int id);
    }
}