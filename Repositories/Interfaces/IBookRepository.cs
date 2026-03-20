using BookStoreApi.Models;

namespace BookStoreApi.Repositories.Interfaces;

public interface IBookRepository
{
    IEnumerable<Book> GetAll();
    Book? GetById(int id);
    Book Create(Book book);
    Book? Update(Book book);
}
