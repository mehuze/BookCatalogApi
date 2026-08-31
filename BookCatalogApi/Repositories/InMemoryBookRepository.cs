using BookCatalogApi.Models;
using System.Threading.Tasks;

namespace BookCatalogApi.Repositories
{
    public class InMemoryBookRepository : IBookRepository
    {
        private List<BookItem> _books = new List<BookItem>();
        public List<BookItem> GetAll()
        {
            return _books;
        }
        public BookItem GetById(int id)
        {
            return _books.FirstOrDefault(t => t.Id == id);
        }
        public Task<BookItem> SaveAsync(BookItem task)
        {
            _books.Add(task);
            return Task.FromResult(task);
        }
    }
   
 }