using BookCatalogApi.Models;
namespace BookCatalogApi.Repositories
{
    public interface IBookRepository
    {
        List<BookItem> GetAll();
        BookItem GetById(int id);
        Task<BookItem> SaveAsync(BookItem book);
    }
}
