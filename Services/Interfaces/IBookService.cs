using BookStoreApi.DTOs;

namespace BookStoreApi.Services.Interfaces;

public interface IBookService
{
    IEnumerable<BookResponse> GetAll();
    BookResponse? GetById(int id);
    BookResponse Create(CreateBookRequest request);
    BookResponse? Update(int id, UpdateBookRequest request);
}
